using Lab4.Models;
using Lab4.Data;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<Student>> GetAll()
    {
        return Ok(StudentData.Students);
    }

    [HttpGet("{id}")]
    public ActionResult<Student>  GetById(int id)
    {
        Student s = StudentData.Students.Find(s=> s.StudentId == id);
        if(s==null){
            return NotFound($"Student with id:{id} not found.");
        }
        return Ok(s);
    }
    [HttpGet("{id}/Subjects")]
    public ActionResult<List<Subject>> GetSubjectsById(int id){
        var student = StudentData.Students.Find(s=>s.StudentId==id);
        if(student==null){
            return NotFound($"Student with id:{id} not found.");
        }
        return Ok(student.Subjects);
    }
}
