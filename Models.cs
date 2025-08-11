using System;

namespace BusStation;

/// <summary>
/// Модель пользователя (администратор или кассир)
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Login { get; set; }
    public string FullName { get; set; }
    public string Role { get; set; }
}

/// <summary>
/// Модель маршрута
/// </summary>
public class Route
{
    public int Id { get; set; }
    public string DepartureCity { get; set; }
    public string ArrivalCity { get; set; }
    public decimal BasePrice { get; set; }
}

/// <summary>
/// Модель автобуса
/// </summary>
public class Bus
{
    public int Id { get; set; }
    public string Number { get; set; }
    public string Model { get; set; }
    public int Seats { get; set; }
}

/// <summary>
/// Модель водителя
/// </summary>
public class Driver
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string LicenseNumber { get; set; }
}

/// <summary>
/// Модель рейса
/// </summary>
public class Trip
{
    public int Id { get; set; }
    public int RouteId { get; set; }
    public int BusId { get; set; }
    public int DriverId { get; set; }
    public DateTime DepartureTime { get; set; }
    public string Status { get; set; }
    
    // Навигационные свойства для удобства отображения
    public Route Route { get; set; }
    public Bus Bus { get; set; }
    public Driver Driver { get; set; }
}

/// <summary>
/// Модель пассажира
/// </summary>
public class Passenger
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string PassportData { get; set; }
}

/// <summary>
/// Модель билета
/// </summary>
public class Ticket
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public int PassengerId { get; set; }
    public int SeatNumber { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal Price { get; set; }
    
    // Навигационные свойства
    public Trip Trip { get; set; }
    public Passenger Passenger { get; set; }
}

/// <summary>
/// Модель представления рейса для отображения в интерфейсе
/// </summary>
public class TripViewModel
{
    public int Id { get; set; }
    public string RouteInfo { get; set; } // "Город отправления - Город прибытия"
    public string BusInfo { get; set; } // "Номер (Модель)"
    public string DriverInfo { get; set; } // "ФИО водителя"
    public DateTime DepartureTime { get; set; }
    public string Status { get; set; }
    public int TotalSeats { get; set; }
    public int SoldSeats { get; set; }
    public int AvailableSeats => TotalSeats - SoldSeats;
    public decimal BasePrice { get; set; }
} 