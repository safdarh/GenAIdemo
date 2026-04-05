using HealthGenAIDemo.Models;

namespace HealthGenAIDemo.Services;

public class FeatureEngineeringService
{
    public List<ActivityFeatures> BuildActivityFeatures(List<ActivityRecord> activities)
    {
        return activities
            .GroupBy(a => a.PatientNumber)
            .Select(g =>
            {
                var values = g
                    .Where(x => x.PhysicalActivity.HasValue)
                    .Select(x => x.PhysicalActivity!.Value)
                    .ToList();

                var ordered = g.OrderBy(x => x.DayNumber).ToList();

                return new ActivityFeatures
                {
                    PatientNumber = g.Key,
                    AvgActivity10d = values.Any() ? values.Average() : null,
                    MinActivity10d = values.Any() ? values.Min() : null,
                    MaxActivity10d = values.Any() ? values.Max() : null,
                    StdActivity10d = StdDev(values),
                    LowActivityDays = values.Count(v => v < 30),
                    HighActivityDays = values.Count(v => v >= 70),
                    ActiveDaysCount = values.Count,
                    ActivityTrend = CalculateSlope(ordered)
                };
            })
            .ToList();
    }

    private static double StdDev(List<double> values)
    {
        if (values.Count <= 1) return 0;
        var avg = values.Average();
        var variance = values.Sum(v => Math.Pow(v - avg, 2)) / values.Count;
        return Math.Sqrt(variance);
    }

    private static double CalculateSlope(List<ActivityRecord> ordered)
    {
        var points = ordered
            .Where(x => x.PhysicalActivity.HasValue)
            .Select(x => new { X = (double)x.DayNumber, Y = x.PhysicalActivity!.Value })
            .ToList();

        if (points.Count < 2) return 0;

        var xAvg = points.Average(p => p.X);
        var yAvg = points.Average(p => p.Y);

        var numerator = points.Sum(p => (p.X - xAvg) * (p.Y - yAvg));
        var denominator = points.Sum(p => Math.Pow(p.X - xAvg, 2));

        return denominator == 0 ? 0 : numerator / denominator;
    }

    public List<PatientView> BuildPatientViews(
        List<PatientProfile> patients,
        List<ActivityFeatures> features,
        RiskScoringService riskScoringService)
    {
        var featureMap = features.ToDictionary(x => x.PatientNumber, x => x);

        var views = new List<PatientView>();

        foreach (var patient in patients)
        {
            featureMap.TryGetValue(patient.PatientNumber, out var activity);

            var (score, reasons) = riskScoringService.CalculateRisk(patient, activity);

            views.Add(new PatientView
            {
                Profile = patient,
                Activity = activity,
                RiskScore = score,
                RiskBand = riskScoringService.GetRiskBand(score),
                Reasons = reasons
            });
        }

        return views;
    }
}