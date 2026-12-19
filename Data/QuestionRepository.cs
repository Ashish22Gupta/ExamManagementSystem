using System.Data;
using Microsoft.Data.SqlClient;
using ExamManagementSystem.Models;
namespace ExamManagementSystem.Data;
public class QuestionRepository{
    private readonly string _connectionString;
    public QuestionRepository(IConfiguration config){
        _connectionString = config.GetConnectionString("DefaultConnection")!;
    }
    public int Count(){
        const string sql = "Select Count(1) from Questions";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql,conn);
        conn.Open();
        return (int)cmd.ExecuteScalar();
    }
    public Question? GetByNumber(int number){
        const string sql = @"Select QuestionId, QuestionText, OptionA, OptionB, OptionC, OptionD, Marks from Questions Order By QuestionId Offset @Skip Rows Fetch Next 1 Rows Only";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@Skip", SqlDbType.Int).Value = number - 1;
        conn.Open();
        using var reader = cmd.ExecuteReader();
        if(!reader.Read()){
            return null;
        }
        return new Question{
            QuestionId = reader.GetInt32(reader.GetOrdinal("QuestionId")),
            QuestionText = reader.GetString(reader.GetOrdinal("QuestionText")),
            OptionA = reader.GetString(reader.GetOrdinal("OptionA")),
            OptionB = reader.GetString(reader.GetOrdinal("OptionB")),
            OptionC = reader.GetString(reader.GetOrdinal("OptionC")),
            OptionD = reader.GetString(reader.GetOrdinal("OptionD")),
            Marks = reader.GetInt32(reader.GetOrdinal("Marks"))
        };
    }
}