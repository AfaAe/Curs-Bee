import customtkinter as ctk
from tkinter import messagebox
from .. import state
from .. import api_client as api


def render(parent, app, mode="login"):
    for w in parent.winfo_children():
        w.destroy()

    if mode == "register":
        _register(parent, app)
        return

    ctk.CTkLabel(parent, text="Вход",
                 font=ctk.CTkFont(size=26, weight="bold")).pack(pady=(30, 20))

    form = ctk.CTkFrame(parent, fg_color="transparent")
    form.pack()

    ctk.CTkLabel(form, text="Логин или Email:").pack(anchor="w")
    loe = ctk.CTkEntry(form, width=340)
    loe.pack(pady=(0, 10))

    ctk.CTkLabel(form, text="Пароль:").pack(anchor="w")
    pwd = ctk.CTkEntry(form, width=340, show="•")
    pwd.pack(pady=(0, 10))

    def do_login():
        try:
            user = api.login(loe.get().strip(), pwd.get())
        except api.ApiError as e:
            messagebox.showerror("Ошибка входа", str(e))
            return
        state.set_user(user)
        messagebox.showinfo("Успех", f"Добро пожаловать, {user['name']}!")
        state.go("catalog")

    ctk.CTkButton(form, text="Войти", width=340, command=do_login).pack(pady=(10, 6))
    ctk.CTkButton(form, text="Нет аккаунта? Регистрация",
                  width=340, fg_color="transparent", text_color="#fb8500",
                  command=lambda: _register(parent, app)).pack()
    ctk.CTkButton(form, text="👤 Войти как гость",
                  width=340, fg_color="#e5e7eb", text_color="black",
                  command=_enter_as_guest).pack(pady=(12, 0))


def _enter_as_guest():
    state.login_as_guest()
    messagebox.showinfo("Режим гостя",
                        "Вы просматриваете каталог как гость.")
    state.go("catalog")


def _register(parent, app):
    for w in parent.winfo_children():
        w.destroy()

    ctk.CTkLabel(parent, text="Регистрация",
                 font=ctk.CTkFont(size=26, weight="bold")).pack(pady=(20, 10))

    form = ctk.CTkFrame(parent, fg_color="transparent")
    form.pack()

    fields = {
        "login": ("Логин (3–30):", ""),
        "name": ("Имя:", ""),
        "email": ("Email:", ""),
        "password": ("Пароль (минимум 6):", "•"),
    }
    entries = {}
    for key, (label, show) in fields.items():
        ctk.CTkLabel(form, text=label).pack(anchor="w")
        e = ctk.CTkEntry(form, width=340)
        if show:
            e.configure(show=show)
        e.pack(pady=(0, 8))
        entries[key] = e
    ctk.CTkLabel(form, text="Я хочу быть:").pack(anchor="w")
    role_box = ctk.CTkComboBox(form, width=340,
                               values=["Студент", "Преподаватель"],
                               state="readonly")
    role_box.set("Студент")
    role_box.pack(pady=(0, 8))

    def do_register():
        data = {k: v.get().strip() for k, v in entries.items()}
        if len(data["login"]) < 3:
            messagebox.showwarning("Ошибка", "Логин ≥ 3 символов")
            return
        if len(data["password"]) < 6:
            messagebox.showwarning("Ошибка", "Пароль ≥ 6 символов")
            return
        if "@" not in data["email"]:
            messagebox.showwarning("Ошибка", "Некорректный email")
            return

        wanted = role_box.get()
        interests = "ЗАЯВКА НА РОЛЬ: Преподаватель" if wanted == "Преподаватель" else None

        try:
            user = api.register(
                login=data["login"], name=data["name"], email=data["email"],
                password=data["password"], interests=interests,
            )
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return
        state.set_user(user)
        if wanted == "Преподаватель":
            messagebox.showinfo(
                "Заявка отправлена",
                "Вы зарегистрированы как Студент.\n"
                "Заявка на роль Преподавателя отправлена администратору."
            )
        else:
            messagebox.showinfo("Успех", "Регистрация выполнена")
        state.go("catalog")

    ctk.CTkButton(form, text="Создать аккаунт", width=340,
                  command=do_register).pack(pady=(10, 6))
    ctk.CTkButton(form, text="← Назад ко входу",
                  width=340, fg_color="transparent", text_color="#fb8500",
                  command=lambda: render(parent, app, "login")).pack()