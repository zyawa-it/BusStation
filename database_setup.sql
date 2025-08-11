-- Создание базы данных station_db
-- Выполните этот скрипт в PostgreSQL

-- Создание базы данных (выполните в psql или pgAdmin)
-- CREATE DATABASE station_db;

-- Подключение к базе данных station_db
-- \c station_db;

-- Таблица пользователей (администраторы и кассиры)
CREATE TABLE IF NOT EXISTS users (
    id SERIAL PRIMARY KEY,
    login VARCHAR(50) UNIQUE NOT NULL,
    password VARCHAR(100) NOT NULL, -- В реальном проекте пароли нужно хешировать
    full_name VARCHAR(100) NOT NULL,
    role VARCHAR(10) NOT NULL CHECK (role IN ('admin', 'cashier'))
);

-- Таблица маршрутов
CREATE TABLE IF NOT EXISTS routes (
    id SERIAL PRIMARY KEY,
    departure_city VARCHAR(100) NOT NULL,
    arrival_city VARCHAR(100) NOT NULL,
    base_price NUMERIC(10,2) NOT NULL CHECK (base_price > 0),
    UNIQUE (departure_city, arrival_city)
);

-- Таблица автобусов
CREATE TABLE IF NOT EXISTS buses (
    id SERIAL PRIMARY KEY,
    number VARCHAR(20) UNIQUE NOT NULL,
    model VARCHAR(50) NOT NULL,
    seats INT NOT NULL CHECK (seats > 0)
);

-- Таблица водителей
CREATE TABLE IF NOT EXISTS drivers (
    id SERIAL PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    license_number VARCHAR(20) UNIQUE NOT NULL
);

-- Таблица рейсов
CREATE TABLE IF NOT EXISTS trips (
    id SERIAL PRIMARY KEY,
    route_id INT NOT NULL REFERENCES routes(id) ON DELETE CASCADE,
    bus_id INT NOT NULL REFERENCES buses(id) ON DELETE RESTRICT,
    driver_id INT NOT NULL REFERENCES drivers(id) ON DELETE RESTRICT,
    departure_time TIMESTAMP NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'active' CHECK (status IN ('active', 'canceled', 'completed'))
);

-- Таблица пассажиров
CREATE TABLE IF NOT EXISTS passengers (
    id SERIAL PRIMARY KEY,
    full_name VARCHAR(100) NOT NULL,
    passport_data VARCHAR(50) UNIQUE NOT NULL -- Паспортные данные для идентификации
);

-- Таблица билетов
CREATE TABLE IF NOT EXISTS tickets (
    id SERIAL PRIMARY KEY,
    trip_id INT NOT NULL REFERENCES trips(id) ON DELETE CASCADE,
    passenger_id INT NOT NULL REFERENCES passengers(id) ON DELETE RESTRICT,
    seat_number INT NOT NULL,
    sale_date TIMESTAMP WITHOUT TIME ZONE DEFAULT (now() at time zone 'utc'),
    price NUMERIC(10,2) NOT NULL,
    UNIQUE (trip_id, seat_number) -- Защита от продажи одного места дважды
);

-- Примеры тестовых данных
INSERT INTO users (login, password, full_name, role) VALUES 
('admin', 'admin123', 'Главный Диспетчер', 'admin'),
('cashier1', 'cashier123', 'Иванова Мария', 'cashier')
ON CONFLICT (login) DO NOTHING;

-- Тестовые маршруты
INSERT INTO routes (departure_city, arrival_city, base_price) VALUES 
('Москва', 'Санкт-Петербург', 1500.00),
('Москва', 'Казань', 800.00),
('Санкт-Петербург', 'Москва', 1500.00),
('Казань', 'Москва', 800.00),
('Москва', 'Нижний Новгород', 600.00)
ON CONFLICT (departure_city, arrival_city) DO NOTHING;

-- Тестовые автобусы
INSERT INTO buses (number, model, seats) VALUES 
('А001МО', 'Мерседес-Бенц O500', 45),
('А002МО', 'ПАЗ-4234', 35),
('А003МО', 'НефАЗ-5299', 50),
('А004МО', 'ЛиАЗ-5256', 40),
('А005МО', 'МАЗ-206', 30)
ON CONFLICT (number) DO NOTHING;

-- Тестовые водители
INSERT INTO drivers (full_name, license_number) VALUES 
('Петров Иван Сергеевич', '77АА123456'),
('Сидоров Алексей Владимирович', '77АА789012'),
('Козлов Дмитрий Петрович', '77АА345678'),
('Морозов Сергей Александрович', '77АА901234'),
('Волков Андрей Николаевич', '77АА567890')
ON CONFLICT (license_number) DO NOTHING;

-- Тестовые рейсы
INSERT INTO trips (route_id, bus_id, driver_id, departure_time, status) VALUES 
(1, 1, 1, NOW() + INTERVAL '1 day', 'active'),
(2, 2, 2, NOW() + INTERVAL '2 days', 'active'),
(3, 3, 3, NOW() + INTERVAL '3 days', 'active'),
(4, 4, 4, NOW() + INTERVAL '4 days', 'active'),
(5, 5, 5, NOW() + INTERVAL '5 days', 'active'),
(1, 1, 1, NOW() + INTERVAL '6 days', 'active'),
(2, 2, 2, NOW() + INTERVAL '7 days', 'active')
ON CONFLICT DO NOTHING;

-- Тестовые пассажиры
INSERT INTO passengers (full_name, passport_data) VALUES 
('Иванов Иван Иванович', '4510 123456'),
('Петрова Анна Сергеевна', '4510 654321'),
('Сидорова Елена Владимировна', '4510 111111'),
('Козлов Михаил Дмитриевич', '4510 222222'),
('Морозова Ольга Александровна', '4510 333333')
ON CONFLICT (passport_data) DO NOTHING;

-- Тестовые билеты
INSERT INTO tickets (trip_id, passenger_id, seat_number, price) VALUES 
(1, 1, 1, 1500.00),
(1, 2, 2, 1500.00),
(1, 3, 3, 1500.00),
(2, 4, 1, 800.00),
(2, 5, 2, 800.00)
ON CONFLICT (trip_id, seat_number) DO NOTHING;

-- Создание индексов для улучшения производительности
CREATE INDEX IF NOT EXISTS idx_trips_departure_time ON trips(departure_time);
CREATE INDEX IF NOT EXISTS idx_trips_status ON trips(status);
CREATE INDEX IF NOT EXISTS idx_tickets_trip_id ON tickets(trip_id);
CREATE INDEX IF NOT EXISTS idx_tickets_sale_date ON tickets(sale_date);
CREATE INDEX IF NOT EXISTS idx_passengers_passport_data ON passengers(passport_data);

-- Комментарии к таблицам
COMMENT ON TABLE users IS 'Пользователи системы (администраторы и кассиры)';
COMMENT ON TABLE routes IS 'Маршруты автобусов';
COMMENT ON TABLE buses IS 'Автобусы';
COMMENT ON TABLE drivers IS 'Водители';
COMMENT ON TABLE trips IS 'Рейсы';
COMMENT ON TABLE passengers IS 'Пассажиры';
COMMENT ON TABLE tickets IS 'Билеты';

-- Проверка созданных таблиц
SELECT 'База данных station_db успешно создана!' as status;
SELECT COUNT(*) as users_count FROM users;
SELECT COUNT(*) as routes_count FROM routes;
SELECT COUNT(*) as buses_count FROM buses;
SELECT COUNT(*) as drivers_count FROM drivers;
SELECT COUNT(*) as trips_count FROM trips;
SELECT COUNT(*) as passengers_count FROM passengers;
SELECT COUNT(*) as tickets_count FROM tickets; 