import sys
import os
import threading
import time
import socket

BASE_DIR = os.path.dirname(sys.executable) if getattr(sys, "frozen", False) \
    else os.path.dirname(os.path.abspath(__file__))

if BASE_DIR not in sys.path:
    sys.path.insert(0, BASE_DIR)

os.chdir(BASE_DIR)

def _port_open(host: str, port: int, timeout: float = 0.3) -> bool:
    with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as s:
        s.settimeout(timeout)
        return s.connect_ex((host, port)) == 0

def _ensure_db():
    db_file = os.path.join(BASE_DIR, "data.db")
    if os.path.exists(db_file):
        return
    try:
        import db
        db.load_data()
    except Exception as e:
        print("Ошибка инициализации БД:", e)

def _start_server():
    if _port_open("127.0.0.1", 8000):
        return None
    try:
        import uvicorn
        import main as server_main

        config = uvicorn.Config(
            server_main.app,
            host="127.0.0.1",
            port=8000,
            log_level="warning",
            log_config=None,
            loop="asyncio",
            workers=1,
        )
        server = uvicorn.Server(config)
        server.install_signal_handlers = lambda: None
        t = threading.Thread(target=server.run, daemon=True)
        t.start()

        for _ in range(100):
            if _port_open("127.0.0.1", 8000):
                return server
            time.sleep(0.1)
        return None
    except Exception as e:
        print("Не удалось запустить сервер:", e)
        return None

def main():
    _ensure_db()
    server = _start_server()
    try:
        from client.app import main as client_main
        client_main()
    finally:
        if server is not None:
            try:
                server.should_exit = True
            except Exception:
                pass

if __name__ == "__main__":
    main()