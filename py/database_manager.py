import psycopg2
from psycopg2.extras import RealDictCursor
from datetime import datetime, timedelta
import json

DB_CONFIG = {
    "host": "localhost",
    "user": "postgres",
    "password": "12345",
    "dbname": "station_db",
    "client_encoding": "UTF-8"
}

class DatabaseManager:
    def __init__(self):
        self.config = DB_CONFIG
    
    def get_connection(self):
        """Получение соединения с базой данных"""
        return psycopg2.connect(**self.config)
    
    def execute_query(self, query, params=None, fetch=True):
        """Выполнение запроса с автоматическим управлением соединением"""
        conn = None
        try:
            conn = self.get_connection()
            with conn.cursor(cursor_factory=RealDictCursor) as cur:
                cur.execute(query, params)
                if fetch:
                    return cur.fetchall()
                conn.commit()
                return True
        except Exception as e:
            if conn:
                conn.rollback()
            print(f"❌ Ошибка выполнения запроса: {e}")
            return None
        finally:
            if conn:
                conn.close()
    
    def get_all_routes(self):
        """Получение всех маршрутов"""
        query = "SELECT * FROM routes ORDER BY departure_city, arrival_city"
        return self.execute_query(query)
    
    def get_all_buses(self):
        """Получение всех автобусов"""
        query = "SELECT * FROM buses ORDER BY number"
        return self.execute_query(query)
    
    def get_all_drivers(self):
        """Получение всех водителей"""
        query = "SELECT * FROM drivers ORDER BY full_name"
        return self.execute_query(query)
    
    def get_active_trips(self):
        """Получение активных рейсов с информацией о маршруте, автобусе и водителе"""
        query = """
            SELECT t.*, r.departure_city, r.arrival_city, r.base_price,
                   b.number as bus_number, b.model as bus_model, b.seats,
                   d.full_name as driver_name
            FROM trips t
            JOIN routes r ON t.route_id = r.id
            JOIN buses b ON t.bus_id = b.id
            JOIN drivers d ON t.driver_id = d.id
            WHERE t.status = 'active' AND t.departure_time > NOW()
            ORDER BY t.departure_time
        """
        return self.execute_query(query)
    
    def get_trip_details(self, trip_id):
        """Получение детальной информации о рейсе"""
        query = """
            SELECT t.*, r.departure_city, r.arrival_city, r.base_price,
                   b.number as bus_number, b.model as bus_model, b.seats,
                   d.full_name as driver_name, d.license_number
            FROM trips t
            JOIN routes r ON t.route_id = r.id
            JOIN buses b ON t.bus_id = b.id
            JOIN drivers d ON t.driver_id = d.id
            WHERE t.id = %s
        """
        result = self.execute_query(query, (trip_id,))
        return result[0] if result else None
    
    def get_available_seats(self, trip_id):
        """Получение свободных мест в рейсе"""
        query = """
            SELECT seat_number
            FROM tickets
            WHERE trip_id = %s
        """
        occupied_seats = self.execute_query(query, (trip_id,))
        occupied_seat_numbers = [seat['seat_number'] for seat in occupied_seats]
        
        # Получаем общее количество мест в автобусе
        trip_info = self.get_trip_details(trip_id)
        if not trip_info:
            return []
        
        total_seats = trip_info['seats']
        available_seats = [i for i in range(1, total_seats + 1) if i not in occupied_seat_numbers]
        
        return available_seats
    
    def create_passenger(self, full_name, passport_data):
        """Создание нового пассажира"""
        query = """
            INSERT INTO passengers (full_name, passport_data)
            VALUES (%s, %s)
            RETURNING id
        """
        result = self.execute_query(query, (full_name, passport_data), fetch=False)
        return result
    
    def sell_ticket(self, trip_id, passenger_id, seat_number, price):
        """Продажа билета"""
        query = """
            INSERT INTO tickets (trip_id, passenger_id, seat_number, price)
            VALUES (%s, %s, %s, %s)
            RETURNING id
        """
        return self.execute_query(query, (trip_id, passenger_id, seat_number, price), fetch=False)
    
    def get_ticket_info(self, ticket_id):
        """Получение информации о билете"""
        query = """
            SELECT t.*, p.full_name as passenger_name, p.passport_data,
                   tr.departure_time, r.departure_city, r.arrival_city
            FROM tickets t
            JOIN passengers p ON t.passenger_id = p.id
            JOIN trips tr ON t.trip_id = tr.id
            JOIN routes r ON tr.route_id = r.id
            WHERE t.id = %s
        """
        result = self.execute_query(query, (ticket_id,))
        return result[0] if result else None
    
    def get_sales_report(self, start_date=None, end_date=None):
        """Отчет по продажам билетов"""
        if not start_date:
            start_date = datetime.now().replace(hour=0, minute=0, second=0, microsecond=0)
        if not end_date:
            end_date = start_date + timedelta(days=1)
        
        query = """
            SELECT 
                COUNT(*) as total_tickets,
                SUM(price) as total_revenue,
                AVG(price) as avg_price,
                COUNT(DISTINCT trip_id) as unique_trips,
                COUNT(DISTINCT passenger_id) as unique_passengers
            FROM tickets
            WHERE sale_date >= %s AND sale_date < %s
        """
        return self.execute_query(query, (start_date, end_date))
    
    def get_trip_report(self):
        """Отчет по рейсам"""
        query = """
            SELECT 
                t.id,
                r.departure_city,
                r.arrival_city,
                t.departure_time,
                t.status,
                b.number as bus_number,
                d.full_name as driver_name,
                COUNT(tk.id) as sold_tickets,
                b.seats as total_seats,
                ROUND(COUNT(tk.id) * 100.0 / b.seats, 2) as occupancy_percent
            FROM trips t
            JOIN routes r ON t.route_id = r.id
            JOIN buses b ON t.bus_id = b.id
            JOIN drivers d ON t.driver_id = d.id
            LEFT JOIN tickets tk ON t.id = tk.trip_id
            GROUP BY t.id, r.departure_city, r.arrival_city, t.departure_time, 
                     t.status, b.number, d.full_name, b.seats
            ORDER BY t.departure_time DESC
        """
        return self.execute_query(query)
    
    def search_passenger(self, passport_data):
        """Поиск пассажира по паспортным данным"""
        query = "SELECT * FROM passengers WHERE passport_data = %s"
        result = self.execute_query(query, (passport_data,))
        return result[0] if result else None
    
    def get_database_stats(self):
        """Получение статистики базы данных"""
        stats = {}
        
        # Количество записей в каждой таблице
        tables = ['users', 'routes', 'buses', 'drivers', 'trips', 'passengers', 'tickets']
        for table in tables:
            query = f"SELECT COUNT(*) as count FROM {table}"
            result = self.execute_query(query)
            stats[table] = result[0]['count'] if result else 0
        
        # Дополнительная статистика
        stats['active_trips'] = len(self.execute_query("SELECT id FROM trips WHERE status = 'active'"))
        stats['today_tickets'] = len(self.execute_query(
            "SELECT id FROM tickets WHERE DATE(sale_date) = CURRENT_DATE"
        ))
        
        return stats

# Функции для удобного использования
def get_db_manager():
    """Получение экземпляра менеджера базы данных"""
    return DatabaseManager()

def print_database_stats():
    """Вывод статистики базы данных"""
    db = get_db_manager()
    stats = db.get_database_stats()
    
    print("\n📊 Статистика базы данных:")
    print(f"👥 Пользователи: {stats['users']}")
    print(f"🛣️ Маршруты: {stats['routes']}")
    print(f"🚌 Автобусы: {stats['buses']}")
    print(f"👨‍💼 Водители: {stats['drivers']}")
    print(f"🚍 Рейсы: {stats['trips']} (активных: {stats['active_trips']})")
    print(f"👤 Пассажиры: {stats['passengers']}")
    print(f"🎫 Билеты: {stats['tickets']} (сегодня: {stats['today_tickets']})")

if __name__ == "__main__":
    # Тестирование функций
    db = get_db_manager()
    
    print("🔍 Тестирование функций базы данных...")
    
    # Статистика
    print_database_stats()
    
    # Активные рейсы
    active_trips = db.get_active_trips()
    print(f"\n🚍 Активных рейсов: {len(active_trips)}")
    
    if active_trips:
        print("\n📋 Список активных рейсов:")
        for trip in active_trips[:3]:  # Показываем первые 3
            print(f"  • {trip['departure_city']} → {trip['arrival_city']} "
                  f"({trip['departure_time'].strftime('%d.%m.%Y %H:%M')})")
    
    print("\n✅ Тестирование завершено!") 