namespace HealthGenAIDemo.Services;

public class SafetyService
{
    private static readonly string[] BlockedPhrases =
    [
        "you have",
        "you are diagnosed",
        "take this medicine",
        "stop your medication",
        "confirmed disease"
    ];

    public bool IsUnsafe(string text)
    {
        var lower = text.ToLowerInvariant();
        return BlockedPhrases.Any(p => lower.Contains(p));
    }

    public string SafeFallback()
    {
        return "This system provides informational, lifestyle-oriented insights based on structured health data only. It does not provide diagnosis or treatment advice. Please consult a qualified healthcare professional. This is not medical advice.";
    }
}