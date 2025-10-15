using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SalariesController : ControllerBase
{
    private readonly ISalaryService _salaryService;
    private readonly ILogger<SalariesController> _logger;

    public SalariesController(ISalaryService salaryService, ILogger<SalariesController> logger)
    {
        _salaryService = salaryService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SalaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var salaries = await _salaryService.GetAllSalariesAsync();
            return Ok(salaries);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all salaries");
            return StatusCode(500, new { message = "An error occurred while retrieving salaries" });
        }
    }
}

