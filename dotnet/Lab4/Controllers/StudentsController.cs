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

    [HttpPost]
    public ActionResult<Student> AddStudent(Student student){
        Student existStudent = StudentData.Students.Find(s=> s.StudentId == student.StudentId);
        if(existStudent != null){
            return BadRequest("student with this ID already exist.");
        }
        StudentData.Students.Add(student);
        return Ok(student);
    }

    [HttpPut("{id}")]
    public ActionResult<Student> UpdateStudent(int id, Student student){
        var existStudent = StudentData.Students.Find(s=> s.StudentId == id);
        if(existStudent == null){
            NotFound("student not found with this ID");
        }
        existStudent.FullName = student.FullName;
        return Ok(existStudent);
    }
    
    [HttpDelete("{id}")]
    public ActionResult<Student> DeleteStudent(int id){
        var existStudent = StudentData.Students.Find(s=> s.StudentId == id);
        if(existStudent == null){
            NotFound("student not found with this ID");
        }
        return Ok("student deleted successfully.");
    }

    [HttpPost("{id}/Subjects")]
    public ActionResult<List<Subject>> AddSubject(int id, Subject subject)
    {
        var student = StudentData.Students.FirstOrDefault(s => s.StudentId == id);

        if (student == null)
        {
            return NotFound("Student not found");
        }

        var existingSubject = student.Subjects
            .FirstOrDefault(s => s.SubjectId == subject.SubjectId);

        if (existingSubject != null)
        {
            return BadRequest("Subject with this ID already exists for this student");
        }

        student.Subjects.Add(subject);

        return Ok(student.Subjects);
    }

    [HttpPut("{id}/subjects/{subjectId}")]
    public ActionResult<Subject> UpdateSubject(int id, int subjectId, Subject updatedSubject)
    {
        var student = StudentData.Students.FirstOrDefault(s => s.StudentId == id);

        if (student == null)
        {
            return NotFound("Student not found");
        }

        var subject = student.Subjects
            .FirstOrDefault(s => s.SubjectId == subjectId);

        if (subject == null)
        {
            return NotFound("Subject not found");
        }

        subject.SubjectName = updatedSubject.SubjectName;
        subject.Marks = updatedSubject.Marks;

        return Ok(subject);
    }

}
