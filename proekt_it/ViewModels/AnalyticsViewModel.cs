namespace proekt_it.ViewModels
{
    public class AnalyticsViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalInstructors { get; set; }
        public int TotalCourses { get; set; }
        public int TotalEnrollments { get; set; }

        public string ChartLabelsJson { get; set; }
        public string ChartDataJson { get; set; }
    }
}