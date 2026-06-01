using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SmartCity.API.Hubs;
using SmartCity.API.Models;
using SmartCity.API.Services;
using System.Diagnostics;

namespace SmartCity.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CityDashboardController : ControllerBase
{
    private readonly ICityDataService _dataService;
    private readonly IHubContext<CityHub> _hubContext;

    public CityDashboardController(ICityDataService dataService, IHubContext<CityHub> hubContext)
    {
        _dataService = dataService;
        _hubContext = hubContext;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetCitySummary(CancellationToken ct)
    {
        var stopwatch = Stopwatch.StartNew();
        var trafficTask = _dataService.GetTrafficRoutesAsync(ct);
        var alarmTask = _dataService.GetActiveAlarmsCountAsync(ct);
        var containerFillTask = _dataService.GetContainerMetricsAsync(ct);
        var containerDetailTask = _dataService.GetContainerDetailAsync(ct);
        var homeTask = _dataService.GetSmartHomesFromDbAsync();

        await Task.WhenAll(trafficTask, alarmTask, containerFillTask, containerDetailTask, homeTask);
        stopwatch.Stop();

        return Ok(new CityDashboardSummary
        {
            CriticalRoutes = await trafficTask,
            TotalActiveAlarms = await alarmTask,
            AverageContainerFillLevel = await containerFillTask,
            ContainerDetail = await containerDetailTask,
            SmartHomes = await homeTask,
            ProcessedTimeMs = stopwatch.ElapsedMilliseconds
        });
    }

    [HttpPost("simulate-tamper")]
    public async Task<IActionResult> SimulateTamper([FromQuery] bool isTampered)
    {
        _dataService.SimulateContainerTampering(isTampered, 41.0450, 29.0330);
        await _hubContext.Clients.All.SendAsync("TriggerUIRefresh", "tamper");
        return Ok();
    }

    [HttpPost("trigger-emergency-alarm")]
    public async Task<IActionResult> TriggerEmergencyAlarm()
    {
        _dataService.TriggerFireAlarm(true);
        await _hubContext.Clients.All.SendAsync("TriggerUIRefresh", "fire");
        return Ok();
    }

    [HttpGet("book-parking")]
    public async Task<IActionResult> BookParking([FromQuery] int routeId)
    {
        var isSuccess = await _dataService.BookParkingSpaceAsync(routeId);
        if (isSuccess)
        {
            return Ok(new { success = true, message = $"Araç #{routeId} otoparkı kaptı!" });
        }
        return BadRequest(new { success = false, message = $"Araç #{routeId} otoparkı kaçırdı!" });
    }

    [HttpPost("reset-parking")]
    public IActionResult ResetParking()
    {
        _dataService.ResetParkingSpace();
        return Ok();
    }
}