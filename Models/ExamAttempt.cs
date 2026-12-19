namespace ExamManagementSystem.Models;
public class ExamAttempt{
    public int AttemptId{get;set;}
    public int StudentId{get;set;}
    public int Status{get;set;}
    public DateTime StartedAt{get;set;}
    public bool IsSubmitted => Status == 1;
}