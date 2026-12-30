using System.Data;
using Microsoft.Data.SqlClient;
using ExamManagementSystem.Models;
namespace ExamManagementSystem.Data;

public class ExamRepository{
    private readonly string _connectionString;
    public ExamRepository(IConfiguration config){
        _connectionString = config.GetConnectionString("DefaultConnection")!;
    }

    public ExamAttempt? GetAttempt(int studentId){
        const string sql = @"Select Top 1 AttemptId, StudentId, Status, StartedAt
                             from ExamAttempts where StudentId=@StudentId
                             Order By AttemptId Desc";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
        conn.Open();
        using var reader = cmd.ExecuteReader();
        if(!reader.Read()){
            return null;
        }
        return new ExamAttempt{
            AttemptId = reader.GetInt32(reader.GetOrdinal("AttemptId")),
            StudentId = reader.GetInt32(reader.GetOrdinal("StudentId")),
            Status = reader.GetInt32(reader.GetOrdinal("Status")),
            StartedAt = reader.GetDateTime(reader.GetOrdinal("StartedAt"))
        };
    }

    public int StartAttempt(int studentId){
        const string sql = @"Insert Into ExamAttempts(StudentId)
                             Output Inserted.AttemptId
                             Values(@StudentId)";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;
        conn.Open();
        return (int)cmd.ExecuteScalar();
    }

    public void SaveAnswer(int attemptId, int questionId, char option){
        const string sql = @"
            Update StudentAnswers Set SelectedOption=@Opt
            Where AttemptId=@AttemptId And QuestionId=@QuestionId;

            If @@ROWCOUNT = 0
                Insert Into StudentAnswers(AttemptId, QuestionId, SelectedOption)
                Values(@AttemptId, @QuestionId, @Opt);";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@AttemptId", SqlDbType.Int).Value = attemptId;
        cmd.Parameters.Add("@QuestionId", SqlDbType.Int).Value = questionId;
        cmd.Parameters.Add("@Opt", SqlDbType.Char, 1).Value = option.ToString();
        conn.Open();
        try{
            cmd.ExecuteNonQuery();
        }
        catch(SqlException ex) when (ex.Number == 2627 || ex.Number == 2601){
        }
    }

    public string? GetAnswer(int attemptId, int questionId){
        const string sql = @"Select SelectedOption from StudentAnswers
                             where AttemptId=@AttemptId and QuestionId=@QuestionId";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@AttemptId", SqlDbType.Int).Value = attemptId;
        cmd.Parameters.Add("@QuestionId", SqlDbType.Int).Value = questionId;
        conn.Open();
        return (string?)cmd.ExecuteScalar();
    }

    public int? GetFirstUnansweredNumber(int attemptId){
        const string sql = @"
            With numbered As (
                Select QuestionId, Row_Number() Over (Order By QuestionId) As rn
                From Questions
            )
            Select Cast(Min(n.rn) As Int)
            From numbered n
            Left Join StudentAnswers a
                   On a.QuestionId = n.QuestionId And a.AttemptId = @AttemptId
            Where a.AnswerId Is Null";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@AttemptId", SqlDbType.Int).Value = attemptId;
        conn.Open();
        var result = cmd.ExecuteScalar();
        if(result == null || result == DBNull.Value){
            return null;
        }
        return Convert.ToInt32(result);
    }

    public int GetAnsweredCount(int attemptId){
        const string sql = "Select Count(1) from StudentAnswers where AttemptId=@AttemptId";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@AttemptId", SqlDbType.Int).Value = attemptId;
        conn.Open();
        return (int)cmd.ExecuteScalar();
    }

    public bool SubmitAttempt(int attemptId){
        const string sql = @"
            Update ExamAttempts
            Set Status = 1,
                SubmittedAt = SYSDATETIME(),
                TotalMarks = (Select Sum(Marks) From Questions),
                ObtainedMarks = (Select Coalesce(Sum(q.Marks), 0)
                                 From StudentAnswers a
                                 Join Questions q On q.QuestionId = a.QuestionId
                                 Where a.AttemptId = @AttemptId
                                   And a.SelectedOption = q.CorrectOption)
            Where AttemptId = @AttemptId And Status = 0";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@AttemptId", SqlDbType.Int).Value = attemptId;
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public ResultViewModel? GetResult(int attemptId){
        const string sql = @"
            Select t.TotalQuestions, t.Answered, t.Correct,
                   e.ObtainedMarks, e.TotalMarks, e.SubmittedAt
            From ExamAttempts e
            Cross Join (
                Select Count(*) As TotalQuestions,
                       Count(a.AnswerId) As Answered,
                       Coalesce(Sum(Case When a.SelectedOption = q.CorrectOption
                                         Then 1 Else 0 End), 0) As Correct
                From Questions q
                Left Join StudentAnswers a
                       On a.QuestionId = q.QuestionId And a.AttemptId = @AttemptId
            ) t
            Where e.AttemptId = @AttemptId And e.Status = 1";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@AttemptId", SqlDbType.Int).Value = attemptId;
        conn.Open();
        using var reader = cmd.ExecuteReader();
        if(!reader.Read()){
            return null;
        }
        return new ResultViewModel{
            TotalQuestions = reader.GetInt32(reader.GetOrdinal("TotalQuestions")),
            Answered = reader.GetInt32(reader.GetOrdinal("Answered")),
            Correct = reader.GetInt32(reader.GetOrdinal("Correct")),
            ObtainedMarks = reader.GetInt32(reader.GetOrdinal("ObtainedMarks")),
            TotalMarks = reader.GetInt32(reader.GetOrdinal("TotalMarks")),
            SubmittedAt = reader.GetDateTime(reader.GetOrdinal("SubmittedAt"))
        };
    }
}