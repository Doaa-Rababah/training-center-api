namespace Traning_Center.API.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public int EnrollmentId { get; set; }
        public Enrollment? Enrollment { get; set; }
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
    }
}