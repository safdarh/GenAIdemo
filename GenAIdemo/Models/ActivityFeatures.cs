namespace HealthGenAIDemo.Models
{
    public class ActivityFeatures
    {
        public int PatientNumber { get; set; }
        public double? AvgActivity10d { get; set; }
        public double? MinActivity10d { get; set; }
        public double? MaxActivity10d { get; set; }
        public double StdActivity10d { get; set; }
        public int LowActivityDays { get; set; }
        public int HighActivityDays { get; set; }
        public int ActiveDaysCount { get; set; }
        public double ActivityTrend { get; set; }
    }
}
