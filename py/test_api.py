import requests
import json
from datetime import datetime

BASE_URL = "http://localhost:5000"

def test_api():
    """Тестирование API сервера"""
    print("🧪 Тестирование API сервера автовокзала...")
    print(f"📍 URL: {BASE_URL}")
    print("-" * 50)
    
    # Тест 1: Главная страница
    print("1️⃣ Тест главной страницы...")
    try:
        response = requests.get(f"{BASE_URL}/")
        if response.status_code == 200:
            data = response.json()
            print(f"✅ Главная страница: {data.get('message', 'OK')}")
        else:
            print(f"❌ Ошибка: {response.status_code}")
    except Exception as e:
        print(f"❌ Ошибка подключения: {e}")
        return
    
    # Тест 2: Статистика
    print("\n2️⃣ Тест статистики...")
    try:
        response = requests.get(f"{BASE_URL}/api/stats")
        if response.status_code == 200:
            data = response.json()
            if data.get('success'):
                stats = data['data']
                print(f"✅ Статистика получена:")
                print(f"   👥 Пользователи: {stats.get('users', 0)}")
                print(f"   🛣️ Маршруты: {stats.get('routes', 0)}")
                print(f"   🚌 Автобусы: {stats.get('buses', 0)}")
                print(f"   👨‍💼 Водители: {stats.get('drivers', 0)}")
                print(f"   🚍 Рейсы: {stats.get('trips', 0)}")
                print(f"   👤 Пассажиры: {stats.get('passengers', 0)}")
                print(f"   🎫 Билеты: {stats.get('tickets', 0)}")
            else:
                print(f"❌ Ошибка: {data.get('error', 'Неизвестная ошибка')}")
        else:
            print(f"❌ Ошибка: {response.status_code}")
    except Exception as e:
        print(f"❌ Ошибка: {e}")
    
    # Тест 3: Маршруты
    print("\n3️⃣ Тест получения маршрутов...")
    try:
        response = requests.get(f"{BASE_URL}/api/routes")
        if response.status_code == 200:
            data = response.json()
            if data.get('success'):
                routes = data['data']
                print(f"✅ Получено маршрутов: {len(routes)}")
                for route in routes[:3]:  # Показываем первые 3
                    print(f"   • {route['departure_city']} → {route['arrival_city']} ({route['base_price']} ₽)")
            else:
                print(f"❌ Ошибка: {data.get('error', 'Неизвестная ошибка')}")
        else:
            print(f"❌ Ошибка: {response.status_code}")
    except Exception as e:
        print(f"❌ Ошибка: {e}")
    
    # Тест 4: Рейсы
    print("\n4️⃣ Тест получения рейсов...")
    try:
        response = requests.get(f"{BASE_URL}/api/trips")
        if response.status_code == 200:
            data = response.json()
            if data.get('success'):
                trips = data['data']
                print(f"✅ Получено активных рейсов: {len(trips)}")
                for trip in trips[:3]:  # Показываем первые 3
                    print(f"   • {trip['departure_city']} → {trip['arrival_city']} "
                          f"({trip['departure_time'][:16]})")
            else:
                print(f"❌ Ошибка: {data.get('error', 'Неизвестная ошибка')}")
        else:
            print(f"❌ Ошибка: {response.status_code}")
    except Exception as e:
        print(f"❌ Ошибка: {e}")
    
    # Тест 5: Создание пассажира
    print("\n5️⃣ Тест создания пассажира...")
    try:
        passenger_data = {
            "full_name": "Тестовый Пассажир",
            "passport_data": "9999 999999"
        }
        response = requests.post(
            f"{BASE_URL}/api/passengers",
            json=passenger_data,
            headers={"Content-Type": "application/json"}
        )
        if response.status_code == 200:
            data = response.json()
            if data.get('success'):
                print(f"✅ Пассажир создан: {data['data']['full_name']}")
            else:
                print(f"ℹ️ {data.get('message', 'Пассажир уже существует')}")
        else:
            print(f"❌ Ошибка: {response.status_code}")
    except Exception as e:
        print(f"❌ Ошибка: {e}")
    
    # Тест 6: Поиск пассажира
    print("\n6️⃣ Тест поиска пассажира...")
    try:
        search_data = {"passport_data": "9999 999999"}
        response = requests.post(
            f"{BASE_URL}/api/passengers/search",
            json=search_data,
            headers={"Content-Type": "application/json"}
        )
        if response.status_code == 200:
            data = response.json()
            if data.get('success'):
                passenger = data['data']
                print(f"✅ Пассажир найден: {passenger['full_name']}")
            else:
                print(f"❌ Пассажир не найден")
        else:
            print(f"❌ Ошибка: {response.status_code}")
    except Exception as e:
        print(f"❌ Ошибка: {e}")
    
    # Тест 7: Отчет по рейсам
    print("\n7️⃣ Тест отчета по рейсам...")
    try:
        response = requests.get(f"{BASE_URL}/api/reports/trips")
        if response.status_code == 200:
            data = response.json()
            if data.get('success'):
                trips = data['data']
                print(f"✅ Получено рейсов в отчете: {len(trips)}")
                if trips:
                    trip = trips[0]
                    print(f"   • Пример: {trip['departure_city']} → {trip['arrival_city']} "
                          f"(занято: {trip['sold_tickets']}/{trip['total_seats']})")
            else:
                print(f"❌ Ошибка: {data.get('error', 'Неизвестная ошибка')}")
        else:
            print(f"❌ Ошибка: {response.status_code}")
    except Exception as e:
        print(f"❌ Ошибка: {e}")
    
    print("\n" + "=" * 50)
    print("🎉 Тестирование завершено!")
    print("💡 Для полного тестирования убедитесь, что:")
    print("   • PostgreSQL запущен")
    print("   • База данных station_db создана")
    print("   • Таблицы инициализированы (python db_operations.py)")
    print("   • API сервер запущен (python api_server.py)")

if __name__ == "__main__":
    test_api() 