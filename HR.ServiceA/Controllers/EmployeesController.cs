
using Microsoft.AspNetCore.Mvc;
using HR.ServiceA.Models;
using HR.ServiceA.Services;

namespace HR.ServiceA.Controllers;

/// <summary>
/// Контроллер для управления данными сотрудников
/// и прогнозирования риска текучести кадров.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    // Временное хранилище (в реальности — БД)
    private static List<Employee> _employees = new()
    {
        new Employee
        {
            Id = 1,
            FullName = "Иванов Иван",
            Position = "бухгалтер",
            Region = "Москва",
            ExperienceMonths = 5,
            Salary = 70000,
            HasPromotionLast18Months = false,
            OvertimePercent = 25,
            ManagerRating = 2,
            MonthsWithoutVacation = 14
        }
    };

    private readonly RiskService _riskService;

    /// <summary>
    /// Создаёт контроллер сотрудников.
    /// </summary>
    /// <param name="riskService">Сервис расчёта риска увольнения.</param>
    public EmployeesController(RiskService riskService)
    {
        _riskService = riskService;
    }

    /// <summary>
    /// Получает полный список сотрудников.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<Employee>), StatusCodes.Status200OK)]
    public ActionResult<List<Employee>> GetAll()
    {
        return Ok(_employees);
    }

    /// <summary>
    /// Добавляет нового сотрудника в систему.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Employee), StatusCodes.Status200OK)]
    public ActionResult<Employee> Add([FromBody] Employee employee)
    {
        employee.Id = _employees.Count + 1;
        _employees.Add(employee);
        return Ok(employee);
    }

    /// <summary>
    /// Рассчитывает риск увольнения сотрудника
    /// с учётом рыночной зарплаты по должности и региону.
    /// </summary>
    [HttpPost("forecast")]
    [ProducesResponseType(typeof(RiskForecastResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<RiskForecastResponse>> Forecast(
        [FromBody] Employee employee,
        CancellationToken cancellationToken)
    {
        var result = await _riskService.CalculateRiskAsync(
            employee,
            cancellationToken);

        return Ok(result);
    }
}
