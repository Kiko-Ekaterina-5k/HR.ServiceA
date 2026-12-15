
using HR.ServiceA.Models;
using HR.ServiceA.Services.Employees;

namespace HR.ServiceA.Services;

public class RiskService
{
    private readonly SalaryMarketService _salaryMarketService;

    public RiskService(SalaryMarketService salaryMarketService)
    {
        _salaryMarketService = salaryMarketService;
    }

    public async Task<RiskForecastResponse> CalculateRiskAsync(
        Employee employee,
        CancellationToken cancellationToken = default)
    {
        // Веса факторов прогноза
        double w1 = 0.20; // Стаж менее 6 месяцев
        double w2 = 0.25; // Зарплата ниже рынка
        double w3 = 0.25; // Нет повышения более 18 месяцев
        double w4 = 0.15; // Переработки более 20%
        double w5 = 0.10; // Оценка руководителя ниже 3
        double w6 = 0.05; // Нет отпуска более 12 месяцев

        double score = 0;

        if (employee.ExperienceMonths < 6)
            score += w1;

        if (!employee.HasPromotionLast18Months)
            score += w3;

        if (employee.OvertimePercent > 20)
            score += w4;

        if (employee.ManagerRating < 3)
            score += w5;

        if (employee.MonthsWithoutVacation > 12)
            score += w6;

        // Получаем рыночную зарплату по должности и региону
        decimal? marketSalary =
            await _salaryMarketService.GetMarketSalaryAsync(
                employee.Position,
                employee.Region,
                cancellationToken);

        decimal? salaryBelowMarketPercent = null;

        // Рассчитываем процент отставания от рынка
        if (marketSalary.HasValue && marketSalary.Value > 0)
        {
            if (employee.Salary < marketSalary.Value)
            {
                salaryBelowMarketPercent =
                    (marketSalary.Value - employee.Salary)
                    / marketSalary.Value * 100;

                // Чем больше отставание, тем выше фактор риска.
                // Максимальный вклад фактора составляет 0.25.
                double salaryRisk = Math.Clamp(
                    (double)(salaryBelowMarketPercent.Value / 100),
                    0,
                    1);

                score += w2 * salaryRisk;
            }
            else
            {
                salaryBelowMarketPercent = 0;
            }
        }

        string level;
        string recommendation;

        if (score > 0.6)
        {
            level = "high";
            recommendation = "Пересмотреть оклад и условия труда";
        }
        else if (score > 0.3)
        {
            level = "medium";
            recommendation = "Обратить внимание, провести беседу";
        }
        else
        {
            level = "low";
            recommendation = "Риск минимален";
        }

        return new RiskForecastResponse
        {
            EmployeeId = employee.Id,
            RiskScore = Math.Round(score, 2),
            RiskLevel = level,
            Recommendation = recommendation,
            MarketSalary = marketSalary,
            SalaryBelowMarketPercent = marketSalary.HasValue
                ? Math.Round(salaryBelowMarketPercent ?? 0, 2)
                : null
        };
    }
}
