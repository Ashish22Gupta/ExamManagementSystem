namespace ExamManagementSystem.Models;
public class QuestionPageViewModel{
    public Question Question{get;set;} = new Question();
    public int Number{get;set;}
    public int Total{get;set;}
    public string? SelectedOption{get;set;} 
}