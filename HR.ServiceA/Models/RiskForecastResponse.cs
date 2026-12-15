
namespace HR.ServiceA.Models;

/// <summary>
/// Модель результата прогнозирования риска увольнения сотрудника.
/// Содержит оценку риска, уровень риска, рыночную зарплату
/// и процент отклонения зарплаты сотрудника от рынка.
/// </summary>
public class RiskForecastResponse
{
    /// <summary>
    /// Идентификатор сотрудника, для которого выполнен прогноз.
    /// </summary>
    public int EmployeeId { get; set; }

    /// <summary>
    /// Числовая оценка риска увольнения сотрудника.
    /// </summary>
    public double RiskScore { get; set; }

    /// <summary>
    /// Уровень риска увольнения сотрудника.
    /// </summary>
    public string RiskLevel { get; set; } = string.Empty;

    /// <summary>
    /// Рекомендация по снижению риска увольнения сотрудника.
    /// </summary>
    public string Recommendation { get; set; } = string.Empty;

    /// <summary>
    /// Медианная рыночная зарплата по должности и региону.
    /// Если данные не найдены, значение равно null.
    /// </summary>
    public decimal? MarketSalary { get; set; }

    /// <summary>
    /// Процент, на который зарплата сотрудника ниже рыночной.
    /// Если зарплата не ниже рынка или данные отсутствуют,
    /// значение равно нулю или null соответственно.
    /// </summary>
    public decimal? SalaryBelowMarketPercent { get; set; }
}
