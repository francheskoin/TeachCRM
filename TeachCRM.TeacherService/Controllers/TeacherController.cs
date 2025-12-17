using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeachCRM.TeacherService.DTOs;
using TeachCRM.TeacherService.Services;

namespace TeachCRM.TeacherService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherService _service;

        public TeacherController(ITeacherService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IEnumerable<TeacherDto>> GetAllTeachers() => await _service.GetAllTeachers();

        [HttpGet("{id}")]
        public async Task<ActionResult<TeacherDto>> GetTeacherById(int id)
        {
            var teacher = await _service.GetTeacherById(id);
            if (teacher == null) return NotFound();
            return Ok(teacher);
        }

        [HttpGet("{id}/lessons")]
        public async Task<IEnumerable<LessonDto>> GetLessonsByTeacher(int id) => await _service.GetLessonsByTeacher(id);

        [HttpGet("lessons/{lessonId}/students")]
        public async Task<IEnumerable<StudentDto>> GetStudentsByLesson(int lessonId) => await _service.GetStudentsByLesson(lessonId);
    }
}
