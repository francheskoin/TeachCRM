using TeachCRM.TeacherService.DTOs;

namespace TeachCRM.TeacherService.Services
{
    public interface ITeacherService
    {
        Task<IEnumerable<TeacherDto>> GetAllTeachers();
        Task<TeacherDto> GetTeacherById(int id);
        Task<IEnumerable<LessonDto>> GetLessonsByTeacher(int teacherId);
        Task<IEnumerable<StudentDto>> GetStudentsByLesson(int lessonId);
    }
}
