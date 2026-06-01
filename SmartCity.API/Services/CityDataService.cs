using Dapper;
using Microsoft.Data.Sqlite;
using SmartCity.API.Models;
using System.Data;

namespace SmartCity.API.Services;

public interface ICityDataService
{
    Task<List<TrafficRouteData>> GetTrafficRoutesAsync(CancellationToken ct);
    Task<int> GetActiveAlarmsCountAsync(CancellationToken ct);
    Task<double> GetContainerMetricsAsync(CancellationToken ct);
    Task<ContainerDetailData> GetContainerDetailAsync(CancellationToken ct);
    Task<List<SmartHomeData>> GetSmartHomesFromDbAsync();
    Task<bool> BookParkingSpaceAsync(int routeId);
    void ResetParkingSpace();
    void SimulateContainerTampering(bool isTampered, double newLat, double newLng);
    void TriggerFireAlarm(bool isActive);
}

public class CityDataService : ICityDataService
{
    private static readonly SemaphoreSlim _parkingSemaphore = new SemaphoreSlim(1, 1);
    private static int _availableSpaces = 1;

    private static double _containerLat = 41.0100;
    private static double _containerLng = 28.9520;
    private static bool _isContainerTampered = false;
    private static bool _isFireAlarmActive = false;
    private static double _fillLevel = 88.0;

    private readonly string _connectionString = "Data Source=smart_city.db";

    public CityDataService()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        connection.Execute(@"
            CREATE TABLE IF NOT EXISTS SmartHomes (
                HomeId INTEGER PRIMARY KEY AUTOINCREMENT,
                OwnerName TEXT NOT NULL,
                EnergyConsumption REAL NOT NULL,
                WaterConsumption REAL NOT NULL
            );");

        var homeCount = connection.ExecuteScalar<int>("SELECT COUNT(1) FROM SmartHomes");
        if (homeCount == 0)
        {
            connection.Execute("INSERT INTO SmartHomes (OwnerName, EnergyConsumption, WaterConsumption) VALUES ('Ahmet Yilmaz', 4.2, 12.5);");
        }
    }

    public async Task<List<SmartHomeData>> GetSmartHomesFromDbAsync()
    {
        using IDbConnection db = new SqliteConnection(_connectionString);
        return (await db.QueryAsync<SmartHomeData>("SELECT * FROM SmartHomes")).ToList();
    }

    public async Task<List<TrafficRouteData>> GetTrafficRoutesAsync(CancellationToken ct)
    {
        await Task.Delay(50, ct).ConfigureAwait(false);
        string status = "Rutin Devriye Modu";
        if (_isContainerTampered) status = "🚨 HIRSIZLIK TAKİP MODU";
        else if (_isFireAlarmActive) status = "🔥 ACİL GEÇİŞ KORİDORU";

        return new List<TrafficRouteData> {
            new TrafficRouteData { RouteId = 1, RouteName = "İstanbul Protokol Hattı", CongestionLevel = 30, HasAccident = _isFireAlarmActive, OptimizationStatus = status }
        };
    }

    public async Task<int> GetActiveAlarmsCountAsync(CancellationToken ct)
    {
        return _isFireAlarmActive ? 1 : 0;
    }

    public async Task<double> GetContainerMetricsAsync(CancellationToken ct)
    {
        return _fillLevel;
    }

    public async Task<ContainerDetailData> GetContainerDetailAsync(CancellationToken ct)
    {
        return new ContainerDetailData
        {
            FillLevel = _fillLevel,
            Latitude = _containerLat,
            Longitude = _containerLng,
            IsStolenOrTampered = _isContainerTampered
        };
    }

    public void SimulateContainerTampering(bool isTampered, double newLat, double newLng)
    {
        _isContainerTampered = isTampered;
        _containerLat = newLat;
        _containerLng = newLng;
    }

    public void TriggerFireAlarm(bool isActive)
    {
        _isFireAlarmActive = isActive;
    }

    public async Task<bool> BookParkingSpaceAsync(int routeId)
    {
        
        await Task.Delay(new Random().Next(10, 50));

        await _parkingSemaphore.WaitAsync();
        try
        {
            if (_availableSpaces > 0)
            {
                _availableSpaces--;
                return true; 
            }
            return false; 
        }
        finally
        {
            _parkingSemaphore.Release();
        }
    }

    public void ResetParkingSpace()
    {
        _availableSpaces = 1; 
    }
}