using Microsoft.EntityFrameworkCore;
using TeachCRM.TeacherService.Data;
using TeachCRM.TeacherService.DTOs;
using TeachCRM.TeacherService.Models;

namespace TeachCRM.TeacherService.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly TeacherDbContext _context;

        public TeacherService(TeacherDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TeacherDto>> GetAllTeachers()
        {
            return await _context.Teachers
                .Select(t => new TeacherDto { Id = t.Id, FullName = t.FullName, Email = t.Email })
                .ToListAsync();
        }

        public async Task<TeacherDto> GetTeacherById(int id)
        {
            var t = await _context.Teachers.FindAsync(id);
            if (t == null) return null;
            return new TeacherDto { Id = t.Id, FullName = t.FullName, Email = t.Email };
        }

        public async Task<IEnumerable<LessonDto>> GetLessonsByTeacher(int teacherId)
        {
            return await _context.Lessons
                .Where(l => l.TeacherId == teacherId)
                .Select(l => new LessonDto { Id = l.Id, Subject = l.Subject, StartTime = l.StartTime, EndTime = l.EndTime })
                .ToListAsync();
        }

        public async Task<IEnumerable<StudentDto>> GetStudentsByLesson(int lessonId)
        {
            return await _context.Students
                .Where(s => s.LessonId == lessonId)
                .Select(s => new StudentDto { Id = s.Id, FullName = s.FullName, Email = s.Email })
                .ToListAsync();
        }
    }
}
