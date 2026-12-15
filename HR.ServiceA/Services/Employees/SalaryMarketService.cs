
using System.Net.Http.Json;
using System.Text.Json;
using HR.ServiceA.Models;

namespace HR.ServiceA.Services.Employees;

/// <summary>
/// Получает сведения о рыночных зарплатах
/// из открытого API Работа России.
/// </summary>
public class SalaryMarketService
{
    private readonly HttpClient _httpClient;

    private const string ApiUrl =
        "https://opendata.trudvsem.ru/api/v1/vacancies";

    private const int PageSize = 100;

    public SalaryMarketService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Получает медианную рыночную зарплату
    /// по должности и региону.
    /// </summary>
    public async Task<decimal?> GetMarketSalaryAsync(
        string position,
        string region,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(position) ||
            string.IsNullOrWhiteSpace(region))
        {
            return null;
        }

        if (!RegionCodes.TryGetCode(
            region,
            out string regionCode))
        {
            return null;
        }

        string searchText =
            Uri.EscapeDataString(position.Trim());

        string url =
            $"{ApiUrl}?text={searchText}" +
            $"&limit={PageSize}&offset=0";

        try
        {
            var response =
                await _httpClient.GetFromJsonAsync<VacancyApiResponse>(
                    url,
                    cancellationToken);

            var vacancies = response?.Results?.Vacancies;

            if (vacancies == null || vacancies.Count == 0)
                return null;

            var salaries = new List<decimal>();

            foreach (var item in vacancies)
            {
                var vacancy = item.Vacancy;

                if (vacancy == null)
                    continue;

                // Проверяем регион вакансии.
                if (!string.Equals(
                    vacancy.Region?.RegionCode?.Trim(),
                    regionCode,
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                // Убираем лишние пробелы в названиях должностей.
                string jobName =
                    vacancy.JobName?.Trim() ?? string.Empty;

                string typicalPosition =
                    vacancy.TypicalPosition?.Trim() ?? string.Empty;

                // Проверяем соответствие должности.
                bool positionMatches =
                    jobName.Contains(
                        position.Trim(),
                        StringComparison.OrdinalIgnoreCase) ||
                    typicalPosition.Contains(
                        position.Trim(),
                        StringComparison.OrdinalIgnoreCase);

                if (!positionMatches)
                    continue;

                decimal salary;

                if (vacancy.SalaryMin.HasValue &&
                    vacancy.SalaryMin.Value > 0 &&
                    vacancy.SalaryMax.HasValue &&
                    vacancy.SalaryMax.Value > 0)
                {
                    salary =
                        (vacancy.SalaryMin.Value +
                         vacancy.SalaryMax.Value) / 2;
                }
                else if (vacancy.SalaryMin.HasValue &&
                         vacancy.SalaryMin.Value > 0)
                {
                    salary = vacancy.SalaryMin.Value;
                }
                else if (vacancy.SalaryMax.HasValue &&
                         vacancy.SalaryMax.Value > 0)
                {
                    salary = vacancy.SalaryMax.Value;
                }
                else
                {
                    continue;
                }

                salaries.Add(salary);
            }

            if (salaries.Count == 0)
                return null;

            // Сортируем зарплаты для вычисления медианы.
            salaries.Sort();

            int middle = salaries.Count / 2;

            if (salaries.Count % 2 == 0)
            {
                return (
                    salaries[middle - 1] +
                    salaries[middle]
                ) / 2;
            }

            return salaries[middle];
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
