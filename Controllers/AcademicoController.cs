using Laboratorio14.Data;
using Laboratorio14.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Laboratorio14.Controllers;

[ApiController, Route("api")]
public class AcademicoController : ControllerBase
{
    private readonly AppDbContext _db;
    public AcademicoController(AppDbContext db) => _db = db;

    // ---------- Listados ----------
    [HttpGet("cursos")] public async Task<IActionResult> Cursos() => Ok(await _db.Courses.ToListAsync());
    [HttpGet("grados")] public async Task<IActionResult> Grados() => Ok(await _db.Grades.ToListAsync());
    [HttpGet("estudiantes")]
    public async Task<IActionResult> Estudiantes() => Ok(await _db.Students
        .Select(s => new { s.IdStudent, s.FirstName, s.LastName, s.Phone, s.Email, s.GradeIdGrade, Grade = s.Grade!.Name }).ToListAsync());
    [HttpGet("matriculas")]
    public async Task<IActionResult> Matriculas() => Ok(await _db.Enrollments.OrderByDescending(e => e.Date)
        .Select(e => new { e.IdEnrollment, Student = e.Student!.FirstName + " " + e.Student.LastName, Course = e.Course!.Name, e.Date }).ToListAsync());

    // 1. Insertar Curso
    [HttpPost("cursos")]
    public async Task<IActionResult> InsertarCurso(CourseRequest r)
    {
        var c = new Course { Name = r.Name, Credit = r.Credit };
        _db.Courses.Add(c); await _db.SaveChangesAsync(); return Ok(c);
    }

    // 2. Eliminar Curso
    [HttpDelete("cursos/{id:int}")]
    public Task<IActionResult> EliminarCurso(int id) => Borrar(async () =>
    {
        var c = await _db.Courses.FindAsync(id); if (c == null) return false;
        if (await _db.Enrollments.AnyAsync(e => e.CourseIdCourse == id)) throw new DbUpdateException();
        _db.Courses.Remove(c); return true;
    });

    // 3. Insertar Grado
    [HttpPost("grados")]
    public async Task<IActionResult> InsertarGrado(GradeRequest r)
    {
        var g = new Grade { Name = r.Name, Description = r.Description };
        _db.Grades.Add(g); await _db.SaveChangesAsync(); return Ok(g);
    }

    // 4. Eliminar Grado
    [HttpDelete("grados/{id:int}")]
    public Task<IActionResult> EliminarGrado(int id) => Borrar(async () =>
    {
        var g = await _db.Grades.FindAsync(id); if (g == null) return false;
        if (await _db.Students.AnyAsync(s => s.GradeIdGrade == id)) throw new DbUpdateException();
        _db.Grades.Remove(g); return true;
    });

    // 5. Insertar Estudiante
    [HttpPost("estudiantes")]
    public async Task<IActionResult> InsertarEstudiante(StudentRequest r)
    {
        if (!await _db.Grades.AnyAsync(g => g.IdGrade == r.Grade)) return BadRequest("El grado no existe.");
        var s = Map(r, r.Grade);
        _db.Students.Add(s); await _db.SaveChangesAsync(); return Ok(new { s.IdStudent });
    }

    // 6. Actualizar Datos de Contacto
    [HttpPut("estudiantes/contacto")]
    public async Task<IActionResult> ActualizarContacto(ContactRequest r)
    {
        var s = await _db.Students.FindAsync(r.Id); if (s == null) return NotFound("Estudiante no encontrado.");
        s.Phone = r.Phone; s.Email = r.Email; await _db.SaveChangesAsync(); return Ok();
    }

    // 7. Actualizar Datos Personales
    [HttpPut("estudiantes/personales")]
    public async Task<IActionResult> ActualizarPersonales(PersonalRequest r)
    {
        var s = await _db.Students.FindAsync(r.Id); if (s == null) return NotFound("Estudiante no encontrado.");
        s.FirstName = r.FirstName; s.LastName = r.LastName; await _db.SaveChangesAsync(); return Ok();
    }

    // 8. Insertar Lista de Estudiantes por grado
    [HttpPost("grados/estudiantes")]
    public async Task<IActionResult> InsertarLista(StudentListRequest r)
    {
        if (!await _db.Grades.AnyAsync(g => g.IdGrade == r.IdGrade)) return BadRequest("El grado no existe.");
        _db.Students.AddRange(r.Students.Select(s => Map(s, r.IdGrade)));
        await _db.SaveChangesAsync(); return Ok(new { insertados = r.Students.Count });
    }

    // 9. Eliminar Lista de Cursos
    [HttpPost("cursos/eliminar-lista")]
    public Task<IActionResult> EliminarListaCursos(CourseListRequest r) => Borrar(async () =>
    {
        if (await _db.Enrollments.AnyAsync(e => r.Courses.Contains(e.CourseIdCourse))) throw new DbUpdateException();
        var cursos = await _db.Courses.Where(c => r.Courses.Contains(c.IdCourse)).ToListAsync();
        _db.Courses.RemoveRange(cursos); return cursos.Count > 0;
    });

    // 10. Matricular
    [HttpPost("matriculas")]
    public async Task<IActionResult> Matricular(EnrollRequest r)
    {
        if (!await _db.Students.AnyAsync(s => s.IdStudent == r.IdStudent)) return BadRequest("El estudiante no existe.");
        var ids = await _db.Courses.Where(c => r.Courses.Contains(c.IdCourse)).Select(c => c.IdCourse).ToListAsync();
        var ya = await _db.Enrollments.Where(e => e.StudentIdStudent == r.IdStudent).Select(e => e.CourseIdCourse).ToListAsync();
        var nuevos = ids.Except(ya).ToList();
        _db.Enrollments.AddRange(nuevos.Select(c => new Enrollment { StudentIdStudent = r.IdStudent, CourseIdCourse = c, Date = DateTime.Now }));
        await _db.SaveChangesAsync(); return Ok(new { matriculados = nuevos.Count });
    }

    private static Student Map(StudentRequest r, int grade) => new()
    { GradeIdGrade = grade, FirstName = r.FirstName, LastName = r.LastName, Phone = r.Phone, Email = r.Email };

    private async Task<IActionResult> Borrar(Func<Task<bool>> accion)
    {
        try
        {
            if (!await accion()) return NotFound("No se encontró el registro.");
            await _db.SaveChangesAsync(); return Ok();
        }
        catch (DbUpdateException) { return Conflict("No se puede eliminar: tiene registros relacionados (estudiantes o matrículas)."); }
    }
}
