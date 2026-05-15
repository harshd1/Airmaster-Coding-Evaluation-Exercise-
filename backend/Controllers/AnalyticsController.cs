using Airmaster.OrderManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Airmaster.OrderManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analyticsService;

    public AnalyticsController(IAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    [HttpGet]
    public IActionResult GetEvents() => Ok(_analyticsService.GetEvents());
}
