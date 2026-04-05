namespace HealthGenAIDemo.Models
{
    public class PatientView
    {
        public PatientProfile Profile { get; set; } = new();
        public ActivityFeatures? Activity { get; set; }
        public int RiskScore { get; set; }
        public string RiskBand { get; set; } = "Low";
        public List<string> Reasons { get; set; } = new();
    }
}
