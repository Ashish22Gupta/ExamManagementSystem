using Microsoft.AspNetCore.Mvc;
using ExamManagementSystem.Data;
using ExamManagementSystem.Models;
namespace ExamManagementSystem.Controllers;

public class ExamController:Controller{
    private readonly ExamRepository _exam;
    private readonly QuestionRepository _questions;

    public ExamController(ExamRepository exam, QuestionRepository questions){
        _exam = exam;
        _questions = questions;
    }

    private int? CurrentStudentId() => HttpContext.Session.GetInt32("StudentId");

    [HttpGet]
    public IActionResult Start(){
        int? studentId = CurrentStudentId();
        if(studentId == null){
            return RedirectToAction("Login", "Student");
        }

        int total = _questions.Count();
        if(total == 0){
            return Content("There are no questions in the database yet.");
        }

        var attempt = _exam.GetAttempt(studentId.Value);

        if(attempt == null){
            _exam.StartAttempt(studentId.Value);
            return RedirectToAction(nameof(Show), new{id = 1});
        }

        int goTo = _exam.GetFirstUnansweredNumber(attempt.AttemptId) ?? total;
        return RedirectToAction(nameof(Show), new{id = goTo});
    }

    [HttpGet]
    public IActionResult Show(int id){
        int? studentId = CurrentStudentId();
        if(studentId == null){
            return RedirectToAction("Login", "Student");
        }

        var attempt = _exam.GetAttempt(studentId.Value);
        if(attempt == null || attempt.IsSubmitted){
            return RedirectToAction(nameof(Start));
        }

        int total = _questions.Count();
        if(id < 1 || id > total){
            return NotFound();
        }

        var q = _questions.GetByNumber(id);
        if(q == null){
            return NotFound();
        }

        var model = new QuestionPageViewModel{
            Question = q,
            Number = id,
            Total = total,
            SelectedOption = _exam.GetAnswer(attempt.AttemptId, q.QuestionId)
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SaveAnswer(int id, string? selectedOption, string? direction){
        int? studentId = CurrentStudentId();
        if(studentId == null){
            return RedirectToAction("Login", "Student");
        }

        var attempt = _exam.GetAttempt(studentId.Value);
        if(attempt == null || attempt.IsSubmitted){
            return RedirectToAction(nameof(Start));
        }

        int total = _questions.Count();
        if(id < 1 || id > total){
            return NotFound();
        }

        var q = _questions.GetByNumber(id);
        if(q == null){
            return NotFound();
        }

        if(!string.IsNullOrEmpty(selectedOption)){
            if(selectedOption is not ("A" or "B" or "C" or "D")){
                return BadRequest();
            }
            _exam.SaveAnswer(attempt.AttemptId, q.QuestionId, selectedOption[0]);
        }

        if(direction == "finish"){
            return RedirectToAction(nameof(ConfirmSubmit));
        }

        int target = direction == "prev" ? id - 1
                   : direction == "next" ? id + 1
                   : id;
        target = Math.Clamp(target, 1, total);

        if(direction == "save"){
            TempData["Saved"] = "Answer saved.";
        }
        return RedirectToAction(nameof(Show), new{id = target});
    }

    [HttpGet]
    public IActionResult Finished(){
        return Content("You have already submitted the exam. The result page comes in the next step.");
    }

    [HttpGet]
    public IActionResult ConfirmSubmit(){
        int? studentId = CurrentStudentId();
        if(studentId == null){
            return RedirectToAction("Login", "Student");
        }
        var attempt = _exam.GetAttempt(studentId.Value);
        if(attempt == null || attempt.IsSubmitted){
            return RedirectToAction(nameof(Start));
        }

        var model = new SubmitConfirmViewModel{
            Total = _questions.Count(),
            Answered = _exam.GetAnsweredCount(attempt.AttemptId)
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Submit(){
        int? studentId = CurrentStudentId();
        if(studentId == null){
            return RedirectToAction("Login", "Student");
        }
        var attempt = _exam.GetAttempt(studentId.Value);
        if(attempt == null){
            return RedirectToAction(nameof(Start));
        }

        _exam.SubmitAttempt(attempt.AttemptId);
        return RedirectToAction(nameof(Result));
    }

    [HttpGet]
    public IActionResult Result(){
        int? studentId = CurrentStudentId();
        if(studentId == null){
            return RedirectToAction("Login", "Student");
        }
        var attempt = _exam.GetAttempt(studentId.Value);
        if(attempt == null || !attempt.IsSubmitted){
            return RedirectToAction(nameof(Start));
        }

        var result = _exam.GetResult(attempt.AttemptId);
        if(result == null){
            return NotFound();
        }
        result.StudentName = HttpContext.Session.GetString("StudentName") ?? "";
        return View(result);
    }
}