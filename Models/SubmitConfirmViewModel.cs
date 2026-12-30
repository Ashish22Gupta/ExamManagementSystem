namespace ExamManagementSystem.Models;
public class SubmitConfirmViewModel{
    public int Total{get;set;}
    public int Answered{get;set;}
    public int Unanswered => Total - Answered;
}