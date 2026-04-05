using HealthGenAIDemo.Models;

namespace HealthGenAIDemo.Services;

public class PromptBuilderService
{
    public string BuildPatientPrompt(PatientView view)
    {
        var p = view.Profile;
        var a = view.Activity;

        return $"""
You are a health-data analysis assistant.

Use only the facts provided below.
Do not diagnose disease.
Do not prescribe medicine.
Do not invent facts.
Provide:
1. A short explanation of key risk factors
2. 3 wellness-oriented recommendations
3. A closing disclaimer: This is not medical advice.

Facts:
Patient Number: {p.PatientNumber}
Age: {p.Age}
BMI: {p.BMI}
Sex: {LabelSex(p.Sex)}
Smoking: {LabelYesNo(p.Smoking)}
Pregnancy: {LabelYesNo(p.Pregnancy)}
Stress Level: {LabelStress(p.LevelOfStress)}
Blood Pressure Abnormality: {LabelYesNo(p.BloodPressureAbnormality)}
Kidney Disease: {LabelYesNo(p.ChronicKidneyDisease)}
Adrenal/Thyroid Disorder: {LabelYesNo(p.AdrenalAndThyroidDisorders)}
Salt Intake Risk Flag: {LabelYesNo(p.SaltContentInDiet)}
Alcohol Consumption Flag: {LabelYesNo(p.AlcoholConsumptionPerDay)}
Average Activity (10d): {a?.AvgActivity10d}
Minimum Activity (10d): {a?.MinActivity10d}
Maximum Activity (10d): {a?.MaxActivity10d}
Low Activity Days: {a?.LowActivityDays}
High Activity Days: {a?.HighActivityDays}
Activity Trend: {a?.ActivityTrend}
Risk Score: {view.RiskScore}
Risk Band: {view.RiskBand}
Risk Drivers: {string.Join(", ", view.Reasons)}
""";
    }

    private static string LabelYesNo(int? value) =>
        value.HasValue ? (value.Value == 1 ? "Yes" : "No") : "Unknown";

    private static string LabelStress(int? value) =>
        value switch { 1 => "Low", 2 => "Normal", 3 => "High", _ => "Unknown" };

    private static string LabelSex(int? value) =>
        value switch { 0 => "Male", 1 => "Female", _ => "Unknown" };
}