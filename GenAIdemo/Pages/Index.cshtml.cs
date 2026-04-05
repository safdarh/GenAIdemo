using HealthGenAIDemo.Models;
using HealthGenAIDemo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HealthGenAIDemo.Pages;

public class IndexModel : PageModel
{
    private readonly ExcelDataService _excelDataService;
    private readonly FeatureEngineeringService _featureEngineeringService;
    private readonly RiskScoringService _riskScoringService;
    private readonly PromptBuilderService _promptBuilderService;
    private readonly FoundryLocalService _foundryLocalService;
    private readonly SafetyService _safetyService;

    public IndexModel(
        ExcelDataService excelDataService,
        FeatureEngineeringService featureEngineeringService,
        RiskScoringService riskScoringService,
        PromptBuilderService promptBuilderService,
        FoundryLocalService foundryLocalService,
        SafetyService safetyService)
    {
        _excelDataService = excelDataService;
        _featureEngineeringService = featureEngineeringService;
        _riskScoringService = riskScoringService;
        _promptBuilderService = promptBuilderService;
        _foundryLocalService = foundryLocalService;
        _safetyService = safetyService;
    }

    [BindProperty]
    public int SelectedPatientNumber { get; set; }

    public List<int> PatientNumbers { get; set; } = [];
    public PatientView? SelectedPatientView { get; set; }
    public string GeneratedAnswer { get; set; } = "";
    public string PromptUsed { get; set; } = "";

    public void OnGet()
    {
        LoadPatients();
    }

    public async Task OnPostAsync()
    {
        var views = LoadPatients();

        SelectedPatientView = views.FirstOrDefault(x => x.Profile.PatientNumber == SelectedPatientNumber);

        if (SelectedPatientView is null)
        {
            GeneratedAnswer = "Patient not found.";
            return;
        }

        PromptUsed = _promptBuilderService.BuildPatientPrompt(SelectedPatientView);

        var answer = await _foundryLocalService.GenerateAsync(PromptUsed);

        GeneratedAnswer = _safetyService.IsUnsafe(answer)
            ? _safetyService.SafeFallback()
            : answer;
    }

    private List<PatientView> LoadPatients()
    {
        var (patients, activities) = _excelDataService.LoadData();
        var features = _featureEngineeringService.BuildActivityFeatures(activities);
        var views = _featureEngineeringService.BuildPatientViews(patients, features, _riskScoringService);

        PatientNumbers = views.Select(x => x.Profile.PatientNumber).OrderBy(x => x).ToList();
        SelectedPatientView ??= views.FirstOrDefault();

        return views;
    }
}