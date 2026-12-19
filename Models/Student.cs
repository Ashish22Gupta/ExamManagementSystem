using System.ComponentModel.DataAnnotations;
namespace ExamManagementSystem.Models;
public class Student{
    public int StudentId{get;set;}

    [Required(ErrorMessage="Enter the Name!")]
    [StringLength(100)]
    public string Name{get;set;} = string.Empty;

    [Required(ErrorMessage="Enter the Email!")]
    [EmailAddress(ErrorMessage="Enter the Valid Email!")]
    [StringLength(150)]
    public string Email{get;set;} = string.Empty;

    [Required(ErrorMessage="Enter the Date of Birth!")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString="{0:yyyy-MM-dd}",ApplyFormatInEditMode=true)]
    [Display(Name="Date of Birth")]
    public DateTime DOB{get;set;}
}