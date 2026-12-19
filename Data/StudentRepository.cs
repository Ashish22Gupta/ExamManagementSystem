using System.Data;
using ExamManagementSystem.Models;
using Microsoft.Data.SqlClient;
namespace ExamManagementSystem.Data;
public class StudentRepository{
    private readonly string _connectionString;
    public StudentRepository(IConfiguration Config){
        _connectionString = Config.GetConnectionString("DefaultConnection")!;
    }
    public bool EmailExists(string email){
        const string sql = "Select Count(1) from Student where Email=@Email";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql,conn);
        cmd.Parameters.Add("@Email",SqlDbType.NVarChar,150).Value=email;
        conn.Open();
        return (int)cmd.ExecuteScalar() > 0;
    }
    public int Add(Student student){
        const string sql = @"Insert into Student(Name, Email,DOB) Output Inserted.StudentId Values(@Name,@Email,@DOB)";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql,conn);
        cmd.Parameters.Add("@Name",SqlDbType.NVarChar,100).Value=student.Name;
        cmd.Parameters.Add("@Email",SqlDbType.NVarChar,150).Value=student.Email;
        cmd.Parameters.Add("@DOB",SqlDbType.Date).Value=student.DOB;
        conn.Open();
        return (int)cmd.ExecuteScalar();
    }
    public Student? GetByEmailAndName(string name, string email){
        const string sql = @"select StudentId, Name, Email,DOB from Student where Name=@Name And Email=@Email";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql,conn);
        cmd.Parameters.Add("@Name",SqlDbType.NVarChar,100).Value=name;
        cmd.Parameters.Add("@Email",SqlDbType.NVarChar,150).Value=email;
        conn.Open();
        using var reader = cmd.ExecuteReader();
        if(!reader.Read()){
            return null;
        }
        return new Student{
            StudentId = reader.GetInt32(reader.GetOrdinal("StudentId")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            Email = reader.GetString(reader.GetOrdinal("Email")),
            DOB = reader.GetDateTime(reader.GetOrdinal("DOB"))
        };
    }
}