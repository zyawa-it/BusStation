namespace BusStation;

using Dapper;
using Npgsql;

using System;
using System.Collections.Generic;
using System.Windows.Forms;

public static class DatabaseHelper
{
    private const string ConnectionString = "Host=localhost;Port=5432;Username=postgres;Password=12345;Database=station_db";

    /// <summary>
    /// Тестирование подключения к базе данных
    /// </summary>
    public static bool TestConnection()
    {
        try
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                conn.Open();
                return true;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка подключения: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Проверка пользователя при авторизации
    /// </summary>
    public static (bool IsValid, string Role) ValidateUser(string login, string password)
    {
        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            return (false, "");

        try
        {
            using (var conn = new NpgsqlConnection(ConnectionString))
            {
                var query = "SELECT role FROM users WHERE login = @login AND password = @password";
                var role = conn.QuerySingleOrDefault<string>(query, new { login, password });
                return (role != null, role ?? "");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка авторизации: {ex.Message}");
            return (false, "");
        }
    }

    // ========== РАБОТА С ПОЛЬЗОВАТЕЛЯМИ ==========
    
    /// <summary>
    /// Получение списка всех пользователей
    /// </summary>
    public static List<User> GetUsers()
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            return conn.Query<User>("SELECT id, login, full_name, role FROM users ORDER BY full_name").AsList();
        }
    }

    /// <summary>
    /// Получение списка кассиров
    /// </summary>
    public static List<User> GetCashiers()
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            return conn.Query<User>("SELECT id, login, full_name, role FROM users WHERE role = 'cashier' ORDER BY full_name").AsList();
        }
    }

    /// <summary>
    /// Добавление нового пользователя
    /// </summary>
    public static void AddUser(User user, string password)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = "INSERT INTO users (login, password, full_name, role) VALUES (@Login, @Password, @FullName, @Role)";
            conn.Execute(sql, new { user.Login, Password = password, user.FullName, user.Role });
        }
    }

    /// <summary>
    /// Обновление пользователя
    /// </summary>
    public static void UpdateUser(User user)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = "UPDATE users SET login = @Login, full_name = @FullName, role = @Role WHERE id = @Id";
            conn.Execute(sql, user);
        }
    }

    /// <summary>
    /// Удаление пользователя
    /// </summary>
    public static void DeleteUser(int id)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            conn.Execute("DELETE FROM users WHERE id = @id", new { id });
        }
    }

    // ========== РАБОТА С МАРШРУТАМИ ==========
    
    /// <summary>
    /// Получение списка всех маршрутов
    /// </summary>
    public static List<Route> GetRoutes()
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            return conn.Query<Route>("SELECT id, departure_city, arrival_city, base_price FROM routes ORDER BY departure_city, arrival_city").AsList();
        }
    }

    /// <summary>
    /// Добавление нового маршрута
    /// </summary>
    public static void AddRoute(Route route)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = "INSERT INTO routes (departure_city, arrival_city, base_price) VALUES (@DepartureCity, @ArrivalCity, @BasePrice)";
            conn.Execute(sql, route);
        }
    }

    /// <summary>
    /// Обновление маршрута
    /// </summary>
    public static void UpdateRoute(Route route)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = "UPDATE routes SET departure_city = @DepartureCity, arrival_city = @ArrivalCity, base_price = @BasePrice WHERE id = @Id";
            conn.Execute(sql, route);
        }
    }

    /// <summary>
    /// Удаление маршрута
    /// </summary>
    public static void DeleteRoute(int id)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            conn.Execute("DELETE FROM routes WHERE id = @id", new { id });
        }
    }

    // ========== РАБОТА С АВТОБУСАМИ ==========
    
    /// <summary>
    /// Получение списка всех автобусов
    /// </summary>
    public static List<Bus> GetBuses()
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            return conn.Query<Bus>("SELECT id, number, model, seats FROM buses ORDER BY number").AsList();
        }
    }

    /// <summary>
    /// Добавление нового автобуса
    /// </summary>
    public static void AddBus(Bus bus)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = "INSERT INTO buses (number, model, seats) VALUES (@Number, @Model, @Seats)";
            conn.Execute(sql, bus);
        }
    }

    /// <summary>
    /// Обновление автобуса
    /// </summary>
    public static void UpdateBus(Bus bus)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = "UPDATE buses SET number = @Number, model = @Model, seats = @Seats WHERE id = @Id";
            conn.Execute(sql, bus);
        }
    }

    /// <summary>
    /// Удаление автобуса
    /// </summary>
    public static void DeleteBus(int id)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            conn.Execute("DELETE FROM buses WHERE id = @id", new { id });
        }
    }

    // ========== РАБОТА С ВОДИТЕЛЯМИ ==========
    
    /// <summary>
    /// Получение списка всех водителей
    /// </summary>
    public static List<Driver> GetDrivers()
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            return conn.Query<Driver>("SELECT id, full_name, license_number FROM drivers ORDER BY full_name").AsList();
        }
    }

    /// <summary>
    /// Добавление нового водителя
    /// </summary>
    public static void AddDriver(Driver driver)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = "INSERT INTO drivers (full_name, license_number) VALUES (@FullName, @LicenseNumber)";
            conn.Execute(sql, driver);
        }
    }

    /// <summary>
    /// Обновление водителя
    /// </summary>
    public static void UpdateDriver(Driver driver)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = "UPDATE drivers SET full_name = @FullName, license_number = @LicenseNumber WHERE id = @Id";
            conn.Execute(sql, driver);
        }
    }

    /// <summary>
    /// Удаление водителя
    /// </summary>
    public static void DeleteDriver(int id)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            conn.Execute("DELETE FROM drivers WHERE id = @id", new { id });
        }
    }

    // ========== РАБОТА С РЕЙСАМИ ==========
    
    /// <summary>
    /// Получение списка всех рейсов с связанными данными
    /// </summary>
    public static List<Trip> GetTrips()
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = @"
                SELECT t.id, t.route_id, t.bus_id, t.driver_id, t.departure_time, t.status,
                       r.departure_city, r.arrival_city, r.base_price,
                       b.number, b.model, b.seats,
                       d.full_name, d.license_number
                FROM trips t
                JOIN routes r ON t.route_id = r.id
                JOIN buses b ON t.bus_id = b.id
                JOIN drivers d ON t.driver_id = d.id
                ORDER BY t.departure_time DESC";
            
            var trips = new List<Trip>();
            var result = conn.Query<Trip, Route, Bus, Driver, Trip>(sql, (trip, route, bus, driver) =>
            {
                trip.Route = route;
                trip.Bus = bus;
                trip.Driver = driver;
                return trip;
            }, splitOn: "departure_city,number,full_name");
            
            return result.AsList();
        }
    }

    /// <summary>
    /// Получение списка рейсов для отображения в интерфейсе
    /// </summary>
    public static List<TripViewModel> GetTripViewModels()
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = @"
                SELECT 
                    t.id,
                    CONCAT(r.departure_city, ' - ', r.arrival_city) as route_info,
                    CONCAT(b.number, ' (', b.model, ')') as bus_info,
                    d.full_name as driver_info,
                    t.departure_time,
                    t.status,
                    b.seats as total_seats,
                    COALESCE(ticket_count.sold_seats, 0) as sold_seats,
                    r.base_price
                FROM trips t
                JOIN routes r ON t.route_id = r.id
                JOIN buses b ON t.bus_id = b.id
                JOIN drivers d ON t.driver_id = d.id
                LEFT JOIN (
                    SELECT trip_id, COUNT(*) as sold_seats
                    FROM tickets
                    GROUP BY trip_id
                ) ticket_count ON t.id = ticket_count.trip_id
                ORDER BY t.departure_time DESC";
            
            return conn.Query<TripViewModel>(sql).AsList();
        }
    }

    /// <summary>
    /// Добавление нового рейса
    /// </summary>
    public static void AddTrip(Trip trip)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = "INSERT INTO trips (route_id, bus_id, driver_id, departure_time, status) VALUES (@RouteId, @BusId, @DriverId, @DepartureTime, @Status)";
            conn.Execute(sql, trip);
        }
    }

    /// <summary>
    /// Обновление рейса
    /// </summary>
    public static void UpdateTrip(Trip trip)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = "UPDATE trips SET route_id = @RouteId, bus_id = @BusId, driver_id = @DriverId, departure_time = @DepartureTime, status = @Status WHERE id = @Id";
            conn.Execute(sql, trip);
        }
    }

    /// <summary>
    /// Удаление рейса
    /// </summary>
    public static void DeleteTrip(int id)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            conn.Execute("DELETE FROM trips WHERE id = @id", new { id });
        }
    }

    // ========== РАБОТА С ПАССАЖИРАМИ ==========
    
    /// <summary>
    /// Получение списка всех пассажиров
    /// </summary>
    public static List<Passenger> GetPassengers()
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            return conn.Query<Passenger>("SELECT id, full_name, passport_data FROM passengers ORDER BY full_name").AsList();
        }
    }

    /// <summary>
    /// Поиск пассажира по паспортным данным
    /// </summary>
    public static Passenger GetPassengerByPassport(string passportData)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            return conn.QuerySingleOrDefault<Passenger>("SELECT id, full_name, passport_data FROM passengers WHERE passport_data = @passportData", new { passportData });
        }
    }

    /// <summary>
    /// Добавление нового пассажира
    /// </summary>
    public static void AddPassenger(Passenger passenger)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = "INSERT INTO passengers (full_name, passport_data) VALUES (@FullName, @PassportData)";
            conn.Execute(sql, passenger);
        }
    }

    /// <summary>
    /// Обновление пассажира
    /// </summary>
    public static void UpdatePassenger(Passenger passenger)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = "UPDATE passengers SET full_name = @FullName, passport_data = @PassportData WHERE id = @Id";
            conn.Execute(sql, passenger);
        }
    }

    /// <summary>
    /// Удаление пассажира
    /// </summary>
    public static void DeletePassenger(int id)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            conn.Execute("DELETE FROM passengers WHERE id = @id", new { id });
        }
    }

    // ========== РАБОТА С БИЛЕТАМИ ==========
    
    /// <summary>
    /// Получение списка всех билетов
    /// </summary>
    public static List<Ticket> GetTickets()
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = @"
                SELECT t.id, t.trip_id, t.passenger_id, t.seat_number, t.sale_date, t.price,
                       p.full_name, p.passport_data
                FROM tickets t
                JOIN passengers p ON t.passenger_id = p.id
                ORDER BY t.sale_date DESC";
            
            var result = conn.Query<Ticket, Passenger, Ticket>(sql, (ticket, passenger) =>
            {
                ticket.Passenger = passenger;
                return ticket;
            }, splitOn: "full_name");
            
            return result.AsList();
        }
    }

    /// <summary>
    /// Получение списка свободных мест для рейса
    /// </summary>
    public static List<int> GetAvailableSeats(int tripId)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            // Получаем общее количество мест в автобусе
            var totalSeats = conn.QuerySingle<int>(@"
                SELECT b.seats 
                FROM trips t 
                JOIN buses b ON t.bus_id = b.id 
                WHERE t.id = @tripId", new { tripId });

            // Получаем занятые места
            var occupiedSeats = conn.Query<int>(@"
                SELECT seat_number 
                FROM tickets 
                WHERE trip_id = @tripId", new { tripId }).AsList();

            // Формируем список свободных мест
            var availableSeats = new List<int>();
            for (int i = 1; i <= totalSeats; i++)
            {
                if (!occupiedSeats.Contains(i))
                {
                    availableSeats.Add(i);
                }
            }

            return availableSeats;
        }
    }

    /// <summary>
    /// Продажа билета (транзакционный метод)
    /// </summary>
    public static void SellTicket(int tripId, Passenger passenger, int seatNumber, decimal price)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            conn.Open();
            using (var transaction = conn.BeginTransaction())
            {
                try
                {
                    // Проверяем, существует ли пассажир с такими паспортными данными
                    var existingPassenger = conn.QuerySingleOrDefault<Passenger>(
                        "SELECT id, full_name, passport_data FROM passengers WHERE passport_data = @passportData",
                        new { passenger.PassportData }, transaction);

                    int passengerId;
                    if (existingPassenger != null)
                    {
                        // Обновляем данные существующего пассажира
                        conn.Execute(
                            "UPDATE passengers SET full_name = @FullName WHERE id = @Id",
                            new { passenger.FullName, existingPassenger.Id }, transaction);
                        passengerId = existingPassenger.Id;
                    }
                    else
                    {
                        // Создаем нового пассажира
                        passengerId = conn.QuerySingle<int>(
                            "INSERT INTO passengers (full_name, passport_data) VALUES (@FullName, @PassportData) RETURNING id",
                            passenger, transaction);
                    }

                    // Создаем билет
                    conn.Execute(
                        "INSERT INTO tickets (trip_id, passenger_id, seat_number, price) VALUES (@TripId, @PassengerId, @SeatNumber, @Price)",
                        new { TripId = tripId, PassengerId = passengerId, SeatNumber = seatNumber, Price = price }, transaction);

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }

    /// <summary>
    /// Добавление нового билета
    /// </summary>
    public static void AddTicket(Ticket ticket)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = "INSERT INTO tickets (trip_id, passenger_id, seat_number, price) VALUES (@TripId, @PassengerId, @SeatNumber, @Price)";
            conn.Execute(sql, ticket);
        }
    }

    /// <summary>
    /// Удаление билета
    /// </summary>
    public static void DeleteTicket(int id)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            conn.Execute("DELETE FROM tickets WHERE id = @id", new { id });
        }
    }

    // ========== ОТЧЕТЫ ==========
    
    /// <summary>
    /// Отчет "Объем перевозок за период"
    /// </summary>
    public static (int TotalTickets, decimal TotalRevenue) GetTransportationVolumeReport(DateTime startDate, DateTime endDate)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = @"
                SELECT 
                    COUNT(*) as total_tickets,
                    COALESCE(SUM(price), 0) as total_revenue
                FROM tickets t
                JOIN trips tr ON t.trip_id = tr.id
                WHERE tr.departure_time BETWEEN @startDate AND @endDate";
            
            var result = conn.QuerySingle(sql, new { startDate, endDate });
            return ((int)result.total_tickets, (decimal)result.total_revenue);
        }
    }

    /// <summary>
    /// Отчет "Качество выполнения расписания"
    /// </summary>
    public static int GetScheduleQualityReport(DateTime startDate, DateTime endDate)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = @"
                SELECT COUNT(*) as canceled_trips
                FROM trips
                WHERE status = 'canceled' 
                AND departure_time BETWEEN @startDate AND @endDate";
            
            return conn.QuerySingle<int>(sql, new { startDate, endDate });
        }
    }

    /// <summary>
    /// Отчет "Число выходов автобусов на маршрут"
    /// </summary>
    public static List<dynamic> GetBusTripsReport(DateTime startDate, DateTime endDate)
    {
        using (var conn = new NpgsqlConnection(ConnectionString))
        {
            var sql = @"
                SELECT 
                    CONCAT(r.departure_city, ' - ', r.arrival_city) as route_name,
                    COUNT(*) as trips_count
                FROM trips t
                JOIN routes r ON t.route_id = r.id
                WHERE t.departure_time BETWEEN @startDate AND @endDate
                GROUP BY r.id, r.departure_city, r.arrival_city
                ORDER BY trips_count DESC";
            
            return conn.Query(sql, new { startDate, endDate }).AsList();
        }
    }
}
