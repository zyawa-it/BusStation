import os
import subprocess
import shutil

PG_BIN = os.path.join("postgres", "bin")
PG_DATA = os.path.join("postgres", "data")


def stop_postgres(clean_data=False):
    try:
        # Остановка сервера
        print("Остановка сервера PostgreSQL...")
        subprocess.run([
            os.path.join(PG_BIN, "pg_ctl.exe"),
            "stop", "-D", PG_DATA, "-m", "fast"
        ], shell=True)

        # Очистка данных (опционально)
        if clean_data:
            print("Очистка данных...")
            if os.path.exists(PG_DATA):
                shutil.rmtree(PG_DATA)
            print("✅ Данные удалены")

        print("✅ Сервер остановлен")
        return True

    except Exception as e:
        print(f"❌ Ошибка остановки: {e}")
        return False


if __name__ == "__main__":
    stop_postgres(clean_data=False)  # Для полной очистки clean_data=True