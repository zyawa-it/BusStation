from flask import Flask, request, jsonify
from flask_cors import CORS
from database_manager import DatabaseManager, get_db_manager
from datetime import datetime, timedelta
import json

app = Flask(__name__)
CORS(app)  # Разрешаем CORS для всех доменов

# Инициализация менеджера базы данных
db = get_db_manager()

@app.route('/')
def home():
    """Главная страница API"""
    return jsonify({
        "message": "API сервер автовокзала",
        "version": "1.0.0",
        "endpoints": {
            "routes": "/api/routes",
            "buses": "/api/buses", 
            "drivers": "/api/drivers",
            "trips": "/api/trips",
            "passengers": "/api/passengers",
            "tickets": "/api/tickets",
            "stats": "/api/stats"
        }
    })

# Маршруты API
@app.route('/api/routes', methods=['GET'])
def get_routes():
    """Получение всех маршрутов"""
    try:
        routes = db.get_all_routes()
        return jsonify({
            "success": True,
            "data": routes,
            "count": len(routes)
        })
    except Exception as e:
        return jsonify({
            "success": False,
            "error": str(e)
        }), 500

@app.route('/api/buses', methods=['GET'])
def get_buses():
    """Получение всех автобусов"""
    try:
        buses = db.get_all_buses()
        return jsonify({
            "success": True,
            "data": buses,
            "count": len(buses)
        })
    except Exception as e:
        return jsonify({
            "success": False,
            "error": str(e)
        }), 500

@app.route('/api/drivers', methods=['GET'])
def get_drivers():
    """Получение всех водителей"""
    try:
        drivers = db.get_all_drivers()
        return jsonify({
            "success": True,
            "data": drivers,
            "count": len(drivers)
        })
    except Exception as e:
        return jsonify({
            "success": False,
            "error": str(e)
        }), 500

@app.route('/api/trips', methods=['GET'])
def get_trips():
    """Получение активных рейсов"""
    try:
        trips = db.get_active_trips()
        return jsonify({
            "success": True,
            "data": trips,
            "count": len(trips)
        })
    except Exception as e:
        return jsonify({
            "success": False,
            "error": str(e)
        }), 500

@app.route('/api/trips/<int:trip_id>', methods=['GET'])
def get_trip_details(trip_id):
    """Получение детальной информации о рейсе"""
    try:
        trip = db.get_trip_details(trip_id)
        if not trip:
            return jsonify({
                "success": False,
                "error": "Рейс не найден"
            }), 404
        
        # Получаем свободные места
        available_seats = db.get_available_seats(trip_id)
        trip['available_seats'] = available_seats
        trip['available_seats_count'] = len(available_seats)
        
        return jsonify({
            "success": True,
            "data": trip
        })
    except Exception as e:
        return jsonify({
            "success": False,
            "error": str(e)
        }), 500

@app.route('/api/trips/<int:trip_id>/seats', methods=['GET'])
def get_trip_seats(trip_id):
    """Получение информации о местах в рейсе"""
    try:
        trip = db.get_trip_details(trip_id)
        if not trip:
            return jsonify({
                "success": False,
                "error": "Рейс не найден"
            }), 404
        
        available_seats = db.get_available_seats(trip_id)
        occupied_seats = list(set(range(1, trip['seats'] + 1)) - set(available_seats))
        
        return jsonify({
            "success": True,
            "data": {
                "trip_id": trip_id,
                "total_seats": trip['seats'],
                "available_seats": available_seats,
                "occupied_seats": occupied_seats,
                "available_count": len(available_seats),
                "occupied_count": len(occupied_seats)
            }
        })
    except Exception as e:
        return jsonify({
            "success": False,
            "error": str(e)
        }), 500

@app.route('/api/passengers', methods=['POST'])
def create_passenger():
    """Создание нового пассажира"""
    try:
        data = request.get_json()
        full_name = data.get('full_name')
        passport_data = data.get('passport_data')
        
        if not full_name or not passport_data:
            return jsonify({
                "success": False,
                "error": "Необходимо указать полное имя и паспортные данные"
            }), 400
        
        # Проверяем, существует ли уже пассажир с такими паспортными данными
        existing_passenger = db.search_passenger(passport_data)
        if existing_passenger:
            return jsonify({
                "success": True,
                "data": existing_passenger,
                "message": "Пассажир уже существует"
            })
        
        # Создаем нового пассажира
        result = db.create_passenger(full_name, passport_data)
        if result:
            passenger = db.search_passenger(passport_data)
            return jsonify({
                "success": True,
                "data": passenger,
                "message": "Пассажир создан успешно"
            })
        else:
            return jsonify({
                "success": False,
                "error": "Ошибка при создании пассажира"
            }), 500
            
    except Exception as e:
        return jsonify({
            "success": False,
            "error": str(e)
        }), 500

@app.route('/api/passengers/search', methods=['POST'])
def search_passenger():
    """Поиск пассажира по паспортным данным"""
    try:
        data = request.get_json()
        passport_data = data.get('passport_data')
        
        if not passport_data:
            return jsonify({
                "success": False,
                "error": "Необходимо указать паспортные данные"
            }), 400
        
        passenger = db.search_passenger(passport_data)
        if passenger:
            return jsonify({
                "success": True,
                "data": passenger
            })
        else:
            return jsonify({
                "success": False,
                "error": "Пассажир не найден"
            }), 404
            
    except Exception as e:
        return jsonify({
            "success": False,
            "error": str(e)
        }), 500

@app.route('/api/tickets', methods=['POST'])
def sell_ticket():
    """Продажа билета"""
    try:
        data = request.get_json()
        trip_id = data.get('trip_id')
        passenger_id = data.get('passenger_id')
        seat_number = data.get('seat_number')
        price = data.get('price')
        
        if not all([trip_id, passenger_id, seat_number, price]):
            return jsonify({
                "success": False,
                "error": "Необходимо указать все параметры билета"
            }), 400
        
        # Проверяем, свободно ли место
        available_seats = db.get_available_seats(trip_id)
        if seat_number not in available_seats:
            return jsonify({
                "success": False,
                "error": "Место уже занято"
            }), 400
        
        # Продаем билет
        result = db.sell_ticket(trip_id, passenger_id, seat_number, price)
        if result:
            # Получаем информацию о проданном билете
            # Здесь нужно будет добавить метод для получения последнего созданного билета
            return jsonify({
                "success": True,
                "message": "Билет продан успешно",
                "data": {
                    "trip_id": trip_id,
                    "passenger_id": passenger_id,
                    "seat_number": seat_number,
                    "price": price
                }
            })
        else:
            return jsonify({
                "success": False,
                "error": "Ошибка при продаже билета"
            }), 500
            
    except Exception as e:
        return jsonify({
            "success": False,
            "error": str(e)
        }), 500

@app.route('/api/tickets/<int:ticket_id>', methods=['GET'])
def get_ticket_info(ticket_id):
    """Получение информации о билете"""
    try:
        ticket = db.get_ticket_info(ticket_id)
        if not ticket:
            return jsonify({
                "success": False,
                "error": "Билет не найден"
            }), 404
        
        return jsonify({
            "success": True,
            "data": ticket
        })
    except Exception as e:
        return jsonify({
            "success": False,
            "error": str(e)
        }), 500

@app.route('/api/reports/sales', methods=['GET'])
def get_sales_report():
    """Отчет по продажам"""
    try:
        start_date = request.args.get('start_date')
        end_date = request.args.get('end_date')
        
        if start_date:
            start_date = datetime.strptime(start_date, '%Y-%m-%d')
        if end_date:
            end_date = datetime.strptime(end_date, '%Y-%m-%d')
        
        report = db.get_sales_report(start_date, end_date)
        return jsonify({
            "success": True,
            "data": report[0] if report else {}
        })
    except Exception as e:
        return jsonify({
            "success": False,
            "error": str(e)
        }), 500

@app.route('/api/reports/trips', methods=['GET'])
def get_trip_report():
    """Отчет по рейсам"""
    try:
        report = db.get_trip_report()
        return jsonify({
            "success": True,
            "data": report,
            "count": len(report)
        })
    except Exception as e:
        return jsonify({
            "success": False,
            "error": str(e)
        }), 500

@app.route('/api/stats', methods=['GET'])
def get_stats():
    """Получение статистики базы данных"""
    try:
        stats = db.get_database_stats()
        return jsonify({
            "success": True,
            "data": stats
        })
    except Exception as e:
        return jsonify({
            "success": False,
            "error": str(e)
        }), 500

@app.errorhandler(404)
def not_found(error):
    return jsonify({
        "success": False,
        "error": "Эндпоинт не найден"
    }), 404

@app.errorhandler(500)
def internal_error(error):
    return jsonify({
        "success": False,
        "error": "Внутренняя ошибка сервера"
    }), 500

if __name__ == '__main__':
    print("🚀 Запуск API сервера автовокзала...")
    print("📊 Проверка подключения к базе данных...")
    
    try:
        # Проверяем подключение к базе данных
        stats = db.get_database_stats()
        print("✅ Подключение к базе данных успешно")
        print(f"📈 Записей в базе: {sum(stats.values())}")
        
        # Запускаем сервер
        app.run(host='0.0.0.0', port=5000, debug=True)
        
    except Exception as e:
        print(f"❌ Ошибка подключения к базе данных: {e}")
        print("💡 Убедитесь, что PostgreSQL запущен и база данных создана") 