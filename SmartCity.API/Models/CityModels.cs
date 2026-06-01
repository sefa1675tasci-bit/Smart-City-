namespace SmartCity.API.Models;

public class TrafficRouteData
{
    public int RouteId { get; set; }
    public string RouteName { get; set; } = string.Empty;
    public int CongestionLevel { get; set; }
    public bool HasAccident { get; set; }
    public string OptimizationStatus { get; set; } = "Rutin Kontrol Noktaları";
}

public class ContainerDetailData
{
    public double FillLevel { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public bool IsStolenOrTampered { get; set; }
}

public class SmartHomeData
{
    public int HomeId { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public double EnergyConsumption { get; set; }
    public double WaterConsumption { get; set; }
}

public class CityDashboardSummary
{
    public List<TrafficRouteData> CriticalRoutes { get; set; } = new();
    public int TotalActiveAlarms { get; set; }
    public double AverageContainerFillLevel { get; set; }
    public ContainerDetailData ContainerDetail { get; set; } = new();
    public List<SmartHomeData> SmartHomes { get; set; } = new();
    public long ProcessedTimeMs { get; set; }
}