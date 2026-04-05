using HealthGenAIDemo.Models;
using HealthGenAIDemo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.Configure<LlmSettings>(
    builder.Configuration.GetSection("FoundryLocal"));

builder.Services.AddSingleton<ExcelDataService>();
builder.Services.AddSingleton<FeatureEngineeringService>();
builder.Services.AddSingleton<RiskScoringService>();
builder.Services.AddSingleton<PromptBuilderService>();
builder.Services.AddSingleton<FoundryLocalService>();
builder.Services.AddSingleton<SafetyService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();
app.Run();