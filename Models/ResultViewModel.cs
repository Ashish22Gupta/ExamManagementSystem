namespace ExamManagementSystem.Models;
public class ResultViewModel{
    public string StudentName{get;set;} = string.Empty;
    public int TotalQuestions{get;set;}
    public int Answered{get;set;}
    public int Correct{get;set;}
    public int ObtainedMarks{get;set;}
    public int TotalMarks{get;set;}
    public DateTime SubmittedAt{get;set;}
    public int Wrong => Answered - Correct;
    public int Unanswered => TotalQuestions - Answered;
    public double Percentage => TotalMarks > 0 ? ObtainedMarks * 100.0 / TotalMarks : 0;
}