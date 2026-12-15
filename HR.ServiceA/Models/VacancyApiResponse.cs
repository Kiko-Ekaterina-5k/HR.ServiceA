
using System.Text.Json.Serialization;

namespace HR.ServiceA.Models;

/// <summary>
/// Ответ внешнего API «Работа России».
/// </summary>
public class VacancyApiResponse
{
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("meta")]
    public VacancyApiMeta? Meta { get; set; }

    [JsonPropertyName("results")]
    public VacancyApiResults? Results { get; set; }
}

public class VacancyApiMeta
{
    [JsonPropertyName("total")]
    public int Total { get; set; }

    [JsonPropertyName("limit")]
    public int Limit { get; set; }
}

public class VacancyApiResults
{
    [JsonPropertyName("vacancies")]
    public List<VacancyData> Vacancies { get; set; } = new();
}

public class VacancyData
{
    [JsonPropertyName("vacancy")]
    public Vacancy? Vacancy { get; set; }
}

public class Vacancy
{
    [JsonPropertyName("region")]
    public VacancyRegion? Region { get; set; }

    [JsonPropertyName("salary_min")]
    public decimal? SalaryMin { get; set; }

    [JsonPropertyName("salary_max")]
    public decimal? SalaryMax { get; set; }

    [JsonPropertyName("job-name")]
    public string JobName { get; set; } = string.Empty;

    [JsonPropertyName("typicalPosition")]
    public string TypicalPosition { get; set; } = string.Empty;

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;
}

public class VacancyRegion
{
    [JsonPropertyName("region_code")]
    public string RegionCode { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}
