import os
import subprocess

PG_BIN = os.path.join("postgres", "bin")
PG_DATA = os.path.join("postgres", "data")


def start_postgres():
    try:
        # Инициализация (если данные не существуют)
        if not os.path.exists(PG_DATA):
            print("Инициализация кластера PostgreSQL...")
            subprocess.run([
                os.path.join(PG_BIN, "initdb.exe"),
                "-D", PG_DATA,
                "--username=postgres",
                "--encoding=UTF8",
                "--locale=Russian_Russia.1251",
                "--auth=trust"
            ], check=True)

        # Запуск сервера
        print("Запуск сервера PostgreSQL...")
        subprocess.Popen([
            os.path.join(PG_BIN, "pg_ctl.exe"),
            "start", "-D", PG_DATA, "-w", "-l", os.path.join(PG_DATA, "postgres.log")
        ], shell=True)

        print("✅ Сервер успешно запущен")
        return True

    except Exception as e:
        print(f"❌ Ошибка запуска: {e}")
        return False


if __name__ == "__main__":
    start_postgres()
