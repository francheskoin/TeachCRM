namespace TeachCRM.TeacherService.DTOs
{
    public class LessonDto
    {
        public int Id { get; set; }
        public string Subject { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
