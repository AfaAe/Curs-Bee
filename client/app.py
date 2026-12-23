import customtkinter as ctk
from tkinter import messagebox
from . import state
from client.views import login as v_login
from client.views import catalog as v_catalog
from client.views import course as v_course
from client.views import profile as v_profile
from client.views import professor as v_prof
from client.views import admin as v_admin

ctk.set_appearance_mode("light")
ctk.set_default_color_theme("blue")


class CursBeeApp(ctk.CTk):
    def __init__(self):
        super().__init__()
        self.title("🐝 Curs-Bee")
        self.geometry("1100x720")
        self.minsize(900, 600)

        self.topbar = ctk.CTkFrame(self, height=50)
        self.topbar.pack(fill="x")
        self.topbar.pack_propagate(False)

        self.logo = ctk.CTkLabel(self.topbar, text="🐝 Curs-Bee",
                                 font=ctk.CTkFont(size=18, weight="bold"),
                                 text_color="#fb8500")
        self.logo.pack(side="left", padx=16)
        self.logo.bind("<Button-1>", lambda e: state.go("catalog"))

        self.nav_frame = ctk.CTkFrame(self.topbar, fg_color="transparent")
        self.nav_frame.pack(side="left", padx=16)

        self.user_frame = ctk.CTkFrame(self.topbar, fg_color="transparent")
        self.user_frame.pack(side="right", padx=16)

        self.container = ctk.CTkFrame(self)
        self.container.pack(fill="both", expand=True, padx=16, pady=16)

        state.bind_navigator(self._switch)
        self._rebuild_topbar()
        self._switch("catalog")

    def _switch(self, route: str):
        for w in self.container.winfo_children():
            w.destroy()
        self._rebuild_topbar()

        if route in ("profile", "prof", "admin") and not state.user:
            messagebox.showwarning(
                "Требуется вход",
                "Раздел доступен только авторизованным пользователям."
            )
            v_login.render(self.container, self)
            return

        if route == "prof" and state.user["role_title"] != "Преподаватель":
            messagebox.showerror("Доступ запрещён", "Только для преподавателей")
            v_catalog.render(self.container, self)
            return

        if route == "admin" and state.user["role_title"] != "Администратор":
            messagebox.showerror("Доступ запрещён", "Только для администраторов")
            v_catalog.render(self.container, self)
            return

        if route == "login":
            v_login.render(self.container, self)
        elif route == "register":
            v_login.render(self.container, self, mode="register")
        elif route == "catalog":
            v_catalog.render(self.container, self)
        elif route == "course":
            v_course.render(self.container, self)
        elif route == "profile":
            v_profile.render(self.container, self)
        elif route == "prof":
            v_prof.render(self.container, self)
        elif route == "admin":
            v_admin.render(self.container, self)
        else:
            v_catalog.render(self.container, self)

    def _rebuild_topbar(self):
        for w in self.nav_frame.winfo_children():
            w.destroy()
        for w in self.user_frame.winfo_children():
            w.destroy()

        def btn(text, route):
            ctk.CTkButton(self.nav_frame, text=text, width=120, height=32,
                          fg_color="transparent", text_color=("black", "white"),
                          command=lambda: state.go(route)).pack(side="left", padx=4)

        btn("Каталог", "catalog")

        if state.user:
            btn("Мои курсы", "profile")
            if state.user["role_title"] == "Преподаватель":
                btn("Преподаватель", "prof")
            if state.user["role_title"] == "Администратор":
                btn("Админ", "admin")

        if state.user:
            ctk.CTkLabel(self.user_frame,
                         text=f"{state.user['name']} ({state.user['role_title']})",
                         font=ctk.CTkFont(size=13)).pack(side="left", padx=8)
            ctk.CTkButton(self.user_frame, text="Выйти", width=80, height=32,
                          fg_color="#e5e7eb", text_color="black",
                          command=self._logout).pack(side="left")
        else:
            if state.is_guest:
                ctk.CTkLabel(self.user_frame, text="👤 Гость",
                             text_color="gray").pack(side="left", padx=8)
            ctk.CTkButton(self.user_frame, text="Войти", width=90, height=32,
                          command=lambda: state.go("login")).pack(side="left", padx=4)
            ctk.CTkButton(self.user_frame, text="Регистрация", width=110, height=32,
                          fg_color="#e5e7eb", text_color="black",
                          command=lambda: state.go("register")).pack(side="left", padx=4)
            if not state.is_guest:
                ctk.CTkButton(self.user_frame, text="👤 Гость", width=90, height=32,
                              fg_color="transparent", text_color="#fb8500",
                              command=self._enter_guest).pack(side="left", padx=4)

    def _enter_guest(self):
        state.login_as_guest()
        messagebox.showinfo("Режим гостя",
                            "Вы просматриваете каталог как гость.")
        state.go("catalog")

    def _logout(self):
        was_guest = state.is_guest
        state.logout()
        state.go("catalog")
        if not was_guest:
            messagebox.showinfo("Выход", "Вы вышли из аккаунта")


def main():
    app = CursBeeApp()
    app.mainloop()


if __name__ == "__main__":
    main()