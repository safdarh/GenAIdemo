using HealthGenAIDemo.Models;

namespace HealthGenAIDemo.Services;

public class RiskScoringService
{
    public (int Score, List<string> Reasons) CalculateRisk(PatientProfile p, ActivityFeatures? a)
    {
        int score = 0;
        var reasons = new List<string>();

        if (p.BMI >= 30) { score += 2; reasons.Add("high BMI"); }
        else if (p.BMI >= 25) { score += 1; reasons.Add("above-normal BMI"); }

        if (p.Smoking == 1) { score += 2; reasons.Add("smoking"); }

        if (p.LevelOfStress == 3) { score += 2; reasons.Add("high stress"); }
        else if (p.LevelOfStress == 2) { score += 1; reasons.Add("moderate stress"); }

        if (p.SaltContentInDiet == 1) { score += 1; reasons.Add("high salt intake"); }
        if (p.AlcoholConsumptionPerDay == 1) { score += 1; reasons.Add("daily alcohol consumption"); }
        if (p.ChronicKidneyDisease == 1) { score += 2; reasons.Add("chronic kidney disease"); }
        if (p.AdrenalAndThyroidDisorders == 1) { score += 1; reasons.Add("adrenal or thyroid disorder"); }

        if (a?.AvgActivity10d < 30) { score += 2; reasons.Add("low physical activity"); }
        else if (a?.AvgActivity10d < 50) { score += 1; reasons.Add("limited physical activity"); }

        return (score, reasons);
    }

    public string GetRiskBand(int score)
    {
        if (score >= 8) return "High";
        if (score >= 4) return "Moderate";
        return "Low";
    }
}