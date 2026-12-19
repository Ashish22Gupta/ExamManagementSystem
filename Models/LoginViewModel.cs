using System.ComponentModel.DataAnnotations;
namespace ExamManagementSystem.Models;
public class LoginViewModel{
    [Required(ErrorMessage="Enter Your Name!")]
    [StringLength(100)]
    public string Name{get;set;}=string.Empty;

    [Required(ErrorMessage="Enter Your Email!")]
    [EmailAddress(ErrorMessage="Enter the Valid Email!")]
    [StringLength(150)]
    public string Email{get;set;}=string.Empty;
}