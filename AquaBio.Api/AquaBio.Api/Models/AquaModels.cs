namespace AquaBio.Api.Models;

public class FishSpeciesDto
{
    public int SpeciesId { get; set; }
    public string CommonName { get; set; } = string.Empty;
    public decimal LitersPerFish { get; set; }
    public int AggressionLevel { get; set; }
    public decimal MinTemp { get; set; }
    public decimal MaxTemp { get; set; }
}

public class CreateTankRequest
{
    public string TankName { get; set; } = string.Empty;
    public decimal LengthCm { get; set; }
    public decimal WidthCm { get; set; }
    public decimal HeightCm { get; set; }
    public string WaterType { get; set; } = "مياه عذبة";
}

public class EvaluateStockRequest
{
    public int TankId { get; set; }
    public int SpeciesId { get; set; }
    public int Quantity { get; set; }
    public bool SimulateOnly { get; set; } = false;
}

public class StockedFishDto
{
    public int StockId { get; set; }
    public int SpeciesId { get; set; }
    public string CommonName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal LitersPerFish { get; set; }
    public int AggressionLevel { get; set; }
}

public class TankDetailDto
{
    public int TankId { get; set; }
    public string TankName { get; set; } = string.Empty;
    public decimal LengthCm { get; set; }
    public decimal WidthCm { get; set; }
    public decimal HeightCm { get; set; }
    public decimal VolumeLiters { get; set; }
    public string WaterType { get; set; } = "مياه عذبة";
    public string? WeatherAlert { get; set; }
    public decimal CurrentLoadLiters { get; set; }
    public List<StockedFishDto> StockedFish { get; set; } = new();
    public List<MaintenanceLogDto> MaintenanceLogs { get; set; } = new();
}

public class MaintenanceLogDto
{
    public int LogId { get; set; }
    public int TankId { get; set; }
    public string TaskType { get; set; } = string.Empty;
    public string AlertMessage { get; set; } = string.Empty;
    public string DueDate { get; set; } = string.Empty;
    public bool IsOverdue { get; set; }
}

public class UpdateInventoryRequest
{
    public int StockQuantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class CreateInventoryRequest
{
    public int? SpeciesId { get; set; }
    public required string ItemName { get; set; }
    public required string Category { get; set; } // 'FISH', 'EQUIPMENT', 'FOOD', 'MEDICINE', 'PLANTS'
    public int StockQuantity { get; set; }
    public decimal UnitPrice { get; set; }
}