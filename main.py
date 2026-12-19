import tkinter as tk
from tkinter import ttk, messagebox
import sqlite3
import hashlib
import os
import re

DB_PATH = "courses.db"
EMAIL_RE = re.compile(r"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$")
LOGIN_RE = re.compile(r"^[A-Za-z0-9_]{3,20}$")


def get_conn():
    conn = sqlite3.connect(DB_PATH)
    conn.row_factory = sqlite3.Row
    return conn


def hash_password(password, salt=None):
    if salt is None:
        salt = os.urandom(16).hex()
    h = hashlib.sha256((salt + password).encode()).hexdigest()
    return f"{salt}${h}"


def verify_password(password, stored):
    try:
        salt, _ = stored.split("$", 1)
    except ValueError:
        return False
    return hash_password(password, salt) == stored


def init_db():
    with get_conn() as conn:
        conn.executescript("""
        CREATE TABLE IF NOT EXISTS users (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            login TEXT UNIQUE NOT NULL,
            email TEXT UNIQUE NOT NULL,
            password TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS courses (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            title TEXT NOT NULL,
            description TEXT
        );
        CREATE TABLE IF NOT EXISTS lessons (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            course_id INTEGER NOT NULL,
            title TEXT NOT NULL,
            content TEXT,
            position INTEGER,
            FOREIGN KEY(course_id) REFERENCES courses(id)
        );
        CREATE TABLE IF NOT EXISTS enrollments (
            user_id INTEGER,
            course_id INTEGER,
            PRIMARY KEY (user_id, course_id)
        );
        CREATE TABLE IF NOT EXISTS progress (
            user_id INTEGER,
            lesson_id INTEGER,
            completed_at TEXT DEFAULT CURRENT_TIMESTAMP,
            PRIMARY KEY (user_id, lesson_id)
        );
        """)

        if conn.execute("SELECT COUNT(*) FROM courses").fetchone()[0] == 0:
            cur = conn.cursor()
            cur.execute("INSERT INTO courses (title, description) VALUES (?, ?)",
                        ("Python с нуля", "Основы программирования"))
            cid = cur.lastrowid
            cur.executemany(
                "INSERT INTO lessons (course_id, title, content, position) VALUES (?, ?, ?, ?)",
                [
                    (cid, "Установка Python", "Скачайте с python.org...", 1),
                    (cid, "Переменные", "Переменная — это имя для значения...", 2),
                ]
            )
            cur.execute("INSERT INTO courses (title, description) VALUES (?, ?)",
                        ("Django", "Веб-разработка"))
            cid2 = cur.lastrowid
            cur.execute(
                "INSERT INTO lessons (course_id, title, content, position) VALUES (?, ?, ?, ?)",
                (cid2, "Структура проекта", "django-admin startproject...", 1)
            )
        conn.commit()


class LocalDB:
    def __init__(self):
        init_db()
        self.user = None
        self.user_id = None

    def register(self, login, email, password):
        try:
            with get_conn() as conn:
                cur = conn.execute(
                    "INSERT INTO users (login, email, password) VALUES (?, ?, ?)",
                    (login, email, hash_password(password))
                )
                conn.commit()
                return cur.lastrowid
        except sqlite3.IntegrityError:
            raise ValueError("Этот логин или email уже зарегистрирован")

    def login_user(self, email, password):
        with get_conn() as conn:
            row = conn.execute(
                "SELECT id, login, email, password FROM users WHERE email = ?",
                (email,)
            ).fetchone()
        if not row or not verify_password(password, row["password"]):
            raise ValueError("Неверный email или пароль")
        self.user_id = row["id"]
        self.user = {"id": row["id"], "login": row["login"], "email": row["email"]}
        return self.user

    def logout(self):
        self.user = None
        self.user_id = None

    def get_courses(self):
        with get_conn() as conn:
            rows = conn.execute("SELECT id, title, description FROM courses").fetchall()
        return [dict(r) for r in rows]

    def get_lessons(self, course_id):
        with get_conn() as conn:
            rows = conn.execute(
                "SELECT id, title, content FROM lessons "
                "WHERE course_id = ? ORDER BY position",
                (course_id,)
            ).fetchall()
        return [dict(r) for r in rows]

    def is_completed(self, lesson_id):
        if not self.user_id:
            return False
        with get_conn() as conn:
            row = conn.execute(
                "SELECT 1 FROM progress WHERE user_id = ? AND lesson_id = ?",
                (self.user_id, lesson_id)
            ).fetchone()
        return row is not None

    def mark_completed(self, lesson_id):
        with get_conn() as conn:
            conn.execute(
                "INSERT OR IGNORE INTO progress (user_id, lesson_id) VALUES (?, ?)",
                (self.user_id, lesson_id)
            )
            conn.commit()


class LoginView(ttk.Frame):
    def __init__(self, parent, db, on_success, on_register):
        super().__init__(parent)
        self.db = db
        self.on_success = on_success
        self.on_register = on_register
        self._build()

    def _build(self):
        frame = ttk.Frame(self, padding=20)
        frame.pack(expand=True)

        ttk.Label(frame, text="Вход", font=("Segoe UI", 16, "bold")).grid(
            row=0, column=0, columnspan=2, pady=(0, 10))

        ttk.Label(frame, text="Email:").grid(row=1, column=0, sticky="e", pady=5)
        self.email = ttk.Entry(frame, width=28)
        self.email.grid(row=1, column=1, pady=5)

        ttk.Label(frame, text="Пароль:").grid(row=2, column=0, sticky="e", pady=5)
        self.password = ttk.Entry(frame, width=28, show="*")
        self.password.grid(row=2, column=1, pady=5)

        self.btn = ttk.Button(frame, text="Войти", command=self._login)
        self.btn.grid(row=3, column=0, columnspan=2, pady=(15, 5), sticky="ew")

        ttk.Separator(frame, orient="horizontal").grid(
            row=4, column=0, columnspan=2, sticky="ew", pady=10)

        ttk.Label(frame, text="Нет аккаунта?",
                  foreground="gray").grid(row=5, column=0, columnspan=2)
        ttk.Button(frame, text="Зарегистрироваться",
                   command=self.on_register).grid(row=6, column=0, columnspan=2,
                                                  pady=5, sticky="ew")

        self.error = ttk.Label(frame, text="", foreground="red")
        self.error.grid(row=7, column=0, columnspan=2)

        self.email.bind("<Return>", lambda e: self.password.focus())
        self.password.bind("<Return>", lambda e: self._login())
        self.email.focus_set()

    def _login(self):
        email = self.email.get().strip()
        password = self.password.get()
        if not email or not password:
            self.error.config(text="Заполните оба поля")
            return
        try:
            self.db.login_user(email, password)
        except ValueError as e:
            self.error.config(text=str(e))
            return
        self.on_success()


class RegisterView(ttk.Frame):
    def __init__(self, parent, db, on_success, on_back):
        super().__init__(parent)
        self.db = db
        self.on_success = on_success
        self.on_back = on_back
        self._build()

    def _build(self):
        frame = ttk.Frame(self, padding=20)
        frame.pack(expand=True)

        ttk.Label(frame, text="Регистрация",
                  font=("Segoe UI", 16, "bold")).grid(
            row=0, column=0, columnspan=2, pady=(0, 10))

        ttk.Label(frame, text="Логин:").grid(row=1, column=0, sticky="e", pady=5)
        self.login = ttk.Entry(frame, width=28)
        self.login.grid(row=1, column=1, pady=5)

        ttk.Label(frame, text="Email:").grid(row=2, column=0, sticky="e", pady=5)
        self.email = ttk.Entry(frame, width=28)
        self.email.grid(row=2, column=1, pady=5)

        ttk.Label(frame, text="Пароль:").grid(row=3, column=0, sticky="e", pady=5)
        self.password = ttk.Entry(frame, width=28, show="*")
        self.password.grid(row=3, column=1, pady=5)

        ttk.Label(frame, text="Повторите пароль:").grid(
            row=4, column=0, sticky="e", pady=5)
        self.password2 = ttk.Entry(frame, width=28, show="*")
        self.password2.grid(row=4, column=1, pady=5)

        self.btn = ttk.Button(frame, text="Создать аккаунт",
                              command=self._register)
        self.btn.grid(row=5, column=0, columnspan=2, pady=(15, 5), sticky="ew")

        ttk.Separator(frame, orient="horizontal").grid(
            row=6, column=0, columnspan=2, sticky="ew", pady=10)

        ttk.Button(frame, text="Вернуться к входу",
                   command=self.on_back).grid(row=7, column=0, columnspan=2,
                                              pady=5, sticky="ew")

        self.error = ttk.Label(frame, text="", foreground="red",
                               wraplength=250, justify="center")
        self.error.grid(row=8, column=0, columnspan=2, pady=(5, 0))

        self.login.focus_set()
        for w in (self.login, self.email, self.password, self.password2):
            w.bind("<Return>", lambda e: self._register())

    def _validate(self):
        login = self.login.get().strip()
        email = self.email.get().strip()
        password = self.password.get()
        password2 = self.password2.get()

        if not LOGIN_RE.match(login):
            return None, "Логин: 3–20 символов, буквы/цифры/_"
        if not EMAIL_RE.match(email):
            return None, "Введите корректный email"
        if len(password) < 6:
            return None, "Пароль должен быть минимум 6 символов"
        if password != password2:
            return None, "Пароли не совпадают"
        return (login, email, password), None

    def _register(self):
        data, err = self._validate()
        if err:
            self.error.config(text=err)
            return
        login, email, password = data
        try:
            self.db.register(login, email, password)
            self.db.login_user(email, password)
        except ValueError as e:
            self.error.config(text=str(e))
            return
        messagebox.showinfo("Готово", "Регистрация прошла успешно!")
        self.on_success()


class CoursesView(ttk.Frame):
    def __init__(self, parent, db, on_logout):
        super().__init__(parent)
        self.db = db
        self.on_logout = on_logout
        self._build()
        self._load_courses()

    def _build(self):
        top = ttk.Frame(self, padding=10)
        top.pack(fill="x")

        login_name = self.db.user.get("login", "Пользователь") if self.db.user else "Пользователь"
        ttk.Label(top, text=f"Привет, {login_name}!",
                  font=("Segoe UI", 12, "bold")).pack(side="left")
        ttk.Button(top, text="Выйти", command=self.on_logout).pack(side="right")

        self.tree = ttk.Treeview(self, columns=("id", "title"), show="headings")
        self.tree.heading("id", text="ID")
        self.tree.heading("title", text="Название")
        self.tree.column("id", width=60, anchor="center")
        self.tree.pack(fill="both", expand=True, padx=10, pady=10)
        self.tree.bind("<Double-1>", self._open_course)

    def _load_courses(self):
        self.tree.delete(*self.tree.get_children())
        for c in self.db.get_courses():
            self.tree.insert("", "end", values=(c["id"], c["title"]))

    def _open_course(self, event):
        sel = self.tree.selection()
        if not sel:
            return
        cid, title = self.tree.item(sel[0], "values")
        lessons = self.db.get_lessons(int(cid))

        win = tk.Toplevel(self)
        win.title(f"Курс: {title}")
        win.geometry("500x400")

        ttk.Label(win, text=title, font=("Segoe UI", 13, "bold"),
                  padding=10).pack(anchor="w")

        lb = tk.Listbox(win)
        lb.pack(fill="both", expand=True, padx=10, pady=(0, 10))
        for i, lesson in enumerate(lessons, 1):
            mark = "✓ " if self.db.is_completed(lesson["id"]) else "   "
            lb.insert("end", f"{mark}{i}. {lesson['title']}")

        def open_lesson(_event):
            s = lb.curselection()
            if not s:
                return
            lesson = lessons[s[0]]
            lw = tk.Toplevel(win)
            lw.title(lesson["title"])
            lw.geometry("600x450")
            ttk.Label(lw, text=lesson["title"],
                      font=("Segoe UI", 13, "bold"),
                      padding=10).pack(anchor="w")
            content = tk.Text(lw, wrap="word")
            content.insert("1.0", lesson["content"] or "")
            content.config(state="disabled")
            content.pack(fill="both", expand=True, padx=10, pady=(0, 10))

            def complete():
                self.db.mark_completed(lesson["id"])
                lb.delete(s[0])
                lb.insert(s[0], f"✓ {s[0] + 1}. {lesson['title']}")
                btn.config(state="disabled", text="✓ Пройден")

            btn = ttk.Button(lw, text="Отметить как пройденный",
                             command=complete)
            btn.pack(pady=5)
            if self.db.is_completed(lesson["id"]):
                btn.config(state="disabled", text="✓ Пройден")

        lb.bind("<Double-1>", open_lesson)


class App(tk.Tk):
    def __init__(self):
        super().__init__()
        self.title("Платформа курсов")
        self.geometry("800x500")
        self.minsize(600, 400)

        self.db = LocalDB()
        self.container = ttk.Frame(self)
        self.container.pack(fill="both", expand=True)

        self.current = None
        self.show_login()

    def _clear(self):
        if self.current:
            self.current.destroy()
            self.current = None

    def show_login(self):
        self._clear()
        self.current = LoginView(self.container, self.db,
                                 on_success=self.show_courses,
                                 on_register=self.show_register)
        self.current.pack(fill="both", expand=True)

    def show_register(self):
        self._clear()
        self.current = RegisterView(self.container, self.db,
                                    on_success=self.show_courses,
                                    on_back=self.show_login)
        self.current.pack(fill="both", expand=True)

    def show_courses(self):
        self._clear()
        self.current = CoursesView(self.container, self.db,
                                   on_logout=self._logout)
        self.current.pack(fill="both", expand=True)

    def _logout(self):
        if messagebox.askyesno("Выход", "Выйти из аккаунта?"):
            self.db.logout()
            self.show_login()


if __name__ == "__main__":
    App().mainloop()