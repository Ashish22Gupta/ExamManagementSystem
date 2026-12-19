using ExamManagementSystem.Models;
using ExamManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
namespace ExamManagementSystem.Controllers;
public class StudentController:Controller{
    private readonly StudentRepository _repo;
    public StudentController(StudentRepository repo){
        _repo = repo; 
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(Student student){
        student.Name = student.Name.Trim();
        student.Email = student.Email.Trim();

        if(student.DOB > DateTime.Today){
            ModelState.AddModelError(nameof(student.DOB),"Date of Birth cannot be of future!");
        }

        if(ModelState.IsValid && _repo.EmailExists(student.Email)){
            ModelState.AddModelError(nameof(student.Email),"Email Already Exists for other user!");
        }

        if(!ModelState.IsValid){
            return View(student);
        }

        int newId = _repo.Add(student);
        HttpContext.Session.SetInt32("StudentId",newId);
        HttpContext.Session.SetString("StudentName",student.Name);
        TempData["Success"] = "Student Register Successfully";
        return RedirectToAction(nameof(Welcome));
    }

    [HttpGet]
    public IActionResult Welcome(){
        int? StudentId = HttpContext.Session.GetInt32("StudentId");
        if(StudentId==null){
            return RedirectToAction(nameof(Register));
        }
        ViewData["Name"] = HttpContext.Session.GetString("StudentName");
        ViewData["ID"] = StudentId;
        return View();
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model){
        if(!ModelState.IsValid){
            return View(model);
        }

        var student = _repo.GetByEmailAndName(model.Name.Trim(),model.Email.Trim());
        if(student==null){
            ModelState.AddModelError(string.Empty,"Name and Email do not match any Student.");
            return View(model);
        }
        HttpContext.Session.Clear();
        HttpContext.Session.SetInt32("StudentId",student.StudentId);
        HttpContext.Session.SetString("StudentName",student.Name);
        TempData["Success"] = "Login Successfull";
        return RedirectToAction("Start", "Exam");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout(){
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }
}