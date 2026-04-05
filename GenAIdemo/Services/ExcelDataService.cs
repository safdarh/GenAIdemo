
using ClosedXML.Excel;
using HealthGenAIDemo.Models;

namespace HealthGenAIDemo.Services;

public class ExcelDataService
{
    private readonly IWebHostEnvironment _env;

    public ExcelDataService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public (List<PatientProfile> Patients, List<ActivityRecord> Activities) LoadData()
    {
        var dataFolder = Path.Combine(_env.ContentRootPath, "Data");
        var file1 = Path.Combine(dataFolder, "Healthdata1.xlsm");
        var file2 = Path.Combine(dataFolder, "Healthdata2.xlsx");

        if (!File.Exists(file1) || !File.Exists(file2))
            throw new FileNotFoundException("Dataset files not found in Data folder.");

        var patients = LoadPatients(file1);
        var activities = LoadActivities(file2);

        return (patients, activities);
    }

    private List<PatientProfile> LoadPatients(string path)
    {
        using var wb = new XLWorkbook(path);
        var ws = wb.Worksheet(1);

        var rows = ws.RangeUsed().RowsUsed().Skip(1);
        var list = new List<PatientProfile>();

        foreach (var row in rows)
        {
            var patient = new PatientProfile
            {
                PatientNumber = row.Cell(1).GetValue<int>(),
                BloodPressureAbnormality = GetNullableInt(row.Cell(2)),
                LevelOfHemoglobin = GetNullableDouble(row.Cell(3)),
                GeneticPedigreeCoefficient = GetNullableDouble(row.Cell(4)),
                Age = GetNullableInt(row.Cell(5)),
                BMI = GetNullableDouble(row.Cell(6)),
                Sex = GetNullableInt(row.Cell(7)),
                Pregnancy = GetNullableInt(row.Cell(8)),
                Smoking = GetNullableInt(row.Cell(9)),
                SaltContentInDiet = GetNullableInt(row.Cell(10)),
                AlcoholConsumptionPerDay = GetNullableInt(row.Cell(11)),
                LevelOfStress = GetNullableInt(row.Cell(12)),
                ChronicKidneyDisease = GetNullableInt(row.Cell(13)),
                AdrenalAndThyroidDisorders = GetNullableInt(row.Cell(14))
            };

            list.Add(patient);
        }

        return list
            .GroupBy(x => x.PatientNumber)
            .Select(g => g.First())
            .ToList();
    }

    private List<ActivityRecord> LoadActivities(string path)
    {
        using var wb = new XLWorkbook(path);
        var ws = wb.Worksheet(1);

        var rows = ws.RangeUsed().RowsUsed().Skip(1);
        var list = new List<ActivityRecord>();

        foreach (var row in rows)
        {
            var patientNumber = GetNullableInt(row.Cell(1));
            var dayNumber = GetNullableInt(row.Cell(2));

            if (!patientNumber.HasValue || !dayNumber.HasValue)
                continue;

            list.Add(new ActivityRecord
            {
                PatientNumber = patientNumber.Value,
                DayNumber = dayNumber.Value,
                PhysicalActivity = GetNullableDouble(row.Cell(3))
            });
        }

        return list
            .OrderBy(x => x.PatientNumber)
            .ThenBy(x => x.DayNumber)
            .ToList();
    }

    private static int? GetNullableInt(IXLCell cell)
    {
        if (cell.IsEmpty()) return null;
        return int.TryParse(cell.GetString(), out var v) ? v : null;
    }

    private static double? GetNullableDouble(IXLCell cell)
    {
        if (cell.IsEmpty()) return null;
        return double.TryParse(cell.GetString(), out var v) ? v : null;
    }
}

