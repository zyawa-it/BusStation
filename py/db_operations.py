import psycopg2
from psycopg2 import sql

DB_CONFIG = {
    "host": "localhost",
    "user": "postgres",
    "password": "12345",  # Замените на ваш пароль
    "dbname": "station_db",
    "client_encoding": "UTF-8"
}

def create_tables():
    """Создает только новые таблицы (без удаления старых)"""
    conn = None
    try:
        conn = psycopg2.connect(**DB_CONFIG)
        conn.autocommit = False  # Для транзакций

        with conn.cursor() as cur:
            # 1. Таблица users (админы и кассиры)
            cur.execute("""
                CREATE TABLE IF NOT EXISTS users (
                    id SERIAL PRIMARY KEY,
                    login VARCHAR(50) UNIQUE NOT NULL,
                    password VARCHAR(100) NOT NULL,
                    full_name VARCHAR(100) NOT NULL,
                    role VARCHAR(10) NOT NULL CHECK (role IN ('admin', 'cashier'))
                )
            """)
            print("✅ Таблица 'users' создана/проверена")

            # 2. Таблица routes (маршруты)
            cur.execute("""
                CREATE TABLE IF NOT EXISTS routes (
                    id SERIAL PRIMARY KEY,
                    departure_city VARCHAR(100) NOT NULL,
                    arrival_city VARCHAR(100) NOT NULL,
                    base_price NUMERIC(10,2) NOT NULL CHECK (base_price > 0),
                    UNIQUE (departure_city, arrival_city)
                )
            """)
            print("✅ Таблица 'routes' создана/проверена")

            # 3. Таблица buses (автобусы)
            cur.execute("""
                CREATE TABLE IF NOT EXISTS buses (
                    id SERIAL PRIMARY KEY,
                    number VARCHAR(20) UNIQUE NOT NULL,
                    model VARCHAR(50) NOT NULL,
                    seats INT NOT NULL CHECK (seats > 0)
                )
            """)
            print("✅ Таблица 'buses' создана/проверена")

            # 4. Таблица drivers (водители)
            cur.execute("""
                CREATE TABLE IF NOT EXISTS drivers (
                    id SERIAL PRIMARY KEY,
                    full_name VARCHAR(100) NOT NULL,
                    license_number VARCHAR(20) UNIQUE NOT NULL
                )
            """)
            print("✅ Таблица 'drivers' создана/проверена")

            # 5. Таблица trips (рейсы)
            cur.execute("""
                CREATE TABLE IF NOT EXISTS trips (
                    id SERIAL PRIMARY KEY,
                    route_id INT NOT NULL REFERENCES routes(id) ON DELETE CASCADE,
                    bus_id INT NOT NULL REFERENCES buses(id) ON DELETE RESTRICT,
                    driver_id INT NOT NULL REFERENCES drivers(id) ON DELETE RESTRICT,
                    departure_time TIMESTAMP NOT NULL,
                    status VARCHAR(20) NOT NULL DEFAULT 'active' CHECK (status IN ('active', 'canceled', 'completed'))
                )
            """)
            print("✅ Таблица 'trips' создана/проверена")

            # 6. Таблица passengers (пассажиры)
            cur.execute("""
                CREATE TABLE IF NOT EXISTS passengers (
                    id SERIAL PRIMARY KEY,
                    full_name VARCHAR(100) NOT NULL,
                    passport_data VARCHAR(50) UNIQUE NOT NULL
                )
            """)
            print("✅ Таблица 'passengers' создана/проверена")

            # 7. Таблица tickets (билеты)
            cur.execute("""
                CREATE TABLE IF NOT EXISTS tickets (
                    id SERIAL PRIMARY KEY,
                    trip_id INT NOT NULL REFERENCES trips(id) ON DELETE CASCADE,
                    passenger_id INT NOT NULL REFERENCES passengers(id) ON DELETE RESTRICT,
                    seat_number INT NOT NULL,
                    sale_date TIMESTAMP WITHOUT TIME ZONE DEFAULT (now() at time zone 'utc'),
                    price NUMERIC(10,2) NOT NULL,
                    UNIQUE (trip_id, seat_number)
                )
            """)
            print("✅ Таблица 'tickets' создана/проверена")

            # 8. Создание индексов для улучшения производительности
            cur.execute("CREATE INDEX IF NOT EXISTS idx_trips_departure_time ON trips(departure_time)")
            cur.execute("CREATE INDEX IF NOT EXISTS idx_trips_status ON trips(status)")
            cur.execute("CREATE INDEX IF NOT EXISTS idx_tickets_trip_id ON tickets(trip_id)")
            cur.execute("CREATE INDEX IF NOT EXISTS idx_tickets_sale_date ON tickets(sale_date)")
            cur.execute("CREATE INDEX IF NOT EXISTS idx_passengers_passport_data ON passengers(passport_data)")
            print("✅ Индексы созданы/проверены")

            # 9. Тестовые данные (только если таблицы пустые)
            cur.execute("SELECT 1 FROM users WHERE role = 'admin' LIMIT 1")
            if not cur.fetchone():
                cur.execute("""
                    INSERT INTO users (login, password, full_name, role)
                    VALUES ('admin', 'admin123', 'Главный Администратор', 'admin')
                """)
                print("✅ Тестовый администратор добавлен")

            conn.commit()
            return True

    except Exception as e:
        print(f"❌ Ошибка: {str(e).strip()}")
        if conn:
            conn.rollback()
        return False
    finally:
        if conn:
            conn.close()

def insert_test_data():
    """Добавляет тестовые данные во все таблицы"""
    conn = None
    try:
        conn = psycopg2.connect(**DB_CONFIG)
        conn.autocommit = False

        with conn.cursor() as cur:
            # Очистка таблиц (опционально, если нужно перезаписать данные)
            cur.execute("TRUNCATE TABLE tickets, passengers, trips, drivers, buses, routes RESTART IDENTITY CASCADE")
            print("🗑️ Таблицы очищены")

            # 1. Добавляем маршруты
            routes = [
                ("Москва", "Санкт-Петербург", 1500.00),
                ("Москва", "Казань", 800.00),
                ("Санкт-Петербург", "Москва", 1500.00),
                ("Казань", "Москва", 800.00),
                ("Москва", "Нижний Новгород", 600.00)
            ]
            cur.executemany(
                "INSERT INTO routes (departure_city, arrival_city, base_price) VALUES (%s, %s, %s)",
                routes
            )
            print(f"✅ Добавлено {len(routes)} маршрутов")

            # 2. Добавляем автобусы
            buses = [
                ("А001МО", "Мерседес-Бенц O500", 45),
                ("А002МО", "ПАЗ-4234", 35),
                ("А003МО", "НефАЗ-5299", 50),
                ("А004МО", "ЛиАЗ-5256", 40),
                ("А005МО", "МАЗ-206", 30)
            ]
            cur.executemany(
                "INSERT INTO buses (number, model, seats) VALUES (%s, %s, %s)",
                buses
            )
            print(f"✅ Добавлено {len(buses)} автобусов")

            # 3. Добавляем водителей
            drivers = [
                ("Петров Иван Сергеевич", "77АА123456"),
                ("Сидоров Алексей Владимирович", "77АА789012"),
                ("Козлов Дмитрий Петрович", "77АА345678"),
                ("Морозов Сергей Александрович", "77АА901234"),
                ("Волков Андрей Николаевич", "77АА567890")
            ]
            cur.executemany(
                "INSERT INTO drivers (full_name, license_number) VALUES (%s, %s)",
                drivers
            )
            print(f"✅ Добавлено {len(drivers)} водителей")

            # 4. Добавляем пассажиров
            passengers = [
                ("Иванов Иван Иванович", "4510 123456"),
                ("Петрова Анна Сергеевна", "4510 654321"),
                ("Сидорова Елена Владимировна", "4510 111111"),
                ("Козлов Михаил Дмитриевич", "4510 222222"),
                ("Морозова Ольга Александровна", "4510 333333")
            ]
            cur.executemany(
                "INSERT INTO passengers (full_name, passport_data) VALUES (%s, %s)",
                passengers
            )
            print(f"✅ Добавлено {len(passengers)} пассажиров")

            # 5. Добавляем рейсы
            trips = [
                (1, 1, 1, "2023-12-15 08:00:00", "active"),
                (2, 2, 2, "2023-12-16 10:30:00", "active"),
                (3, 3, 3, "2023-12-14 15:45:00", "completed"),
                (4, 4, 4, "2023-12-17 12:00:00", "active"),
                (5, 5, 5, "2023-12-18 09:15:00", "active")
            ]
            cur.executemany(
                """INSERT INTO trips (route_id, bus_id, driver_id, departure_time, status) 
                   VALUES (%s, %s, %s, %s, %s)""",
                trips
            )
            print(f"✅ Добавлено {len(trips)} рейсов")

            # 6. Добавляем билеты
            tickets = [
                (1, 1, 1, 1500.00),
                (1, 2, 2, 1500.00),
                (1, 3, 3, 1500.00),
                (2, 4, 1, 800.00),
                (2, 5, 2, 800.00)
            ]
            cur.executemany(
                "INSERT INTO tickets (trip_id, passenger_id, seat_number, price) VALUES (%s, %s, %s, %s)",
                tickets
            )
            print(f"✅ Добавлено {len(tickets)} билетов")

            conn.commit()
            return True

    except Exception as e:
        print(f"❌ Ошибка: {e}")
        if conn:
            conn.rollback()
        return False
    finally:
        if conn:
            conn.close()

if __name__ == "__main__":
    create_tables()
    insert_test_data()