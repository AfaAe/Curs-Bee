import customtkinter as ctk
from tkinter import messagebox
from .. import state
from .. import api_client as api


def render(parent, app):
    if not state.user or state.user["role_title"] != "Преподаватель":
        ctk.CTkLabel(parent, text="Доступно только преподавателям",
                     text_color="gray").pack(pady=30)
        return

    scroll = ctk.CTkScrollableFrame(parent)
    scroll.pack(fill="both", expand=True)

    def load():
        for w in scroll.winfo_children():
            w.destroy()

        bar = ctk.CTkFrame(scroll, fg_color="transparent")
        bar.pack(fill="x", pady=(0, 12))
        ctk.CTkButton(bar, text="+ Новый курс",
                      command=lambda: _new_course(load)).pack(side="left")
        ctk.CTkButton(bar, text="Обновить", fg_color="gray",
                      command=load).pack(side="left", padx=8)

        try:
            courses = api.professor_courses(state.user["id"])
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return

        if not courses:
            ctk.CTkLabel(scroll, text="У вас ещё нет курсов",
                         text_color="gray").pack(pady=30)
            return

        for c in courses:
            card = ctk.CTkFrame(scroll, corner_radius=10)
            card.pack(fill="x", pady=6)

            top = ctk.CTkFrame(card, fg_color="transparent")
            top.pack(fill="x", padx=12, pady=(10, 4))
            ctk.CTkLabel(top, text=c["curs_name"],
                         font=ctk.CTkFont(size=16, weight="bold")).pack(side="left")
            ctk.CTkButton(top, text="Удалить", width=90, height=28,
                          fg_color="#ef4444",
                          command=lambda cid=c["id"], name=c["curs_name"]:
                          _delete_course(cid, name, load)
                          ).pack(side="right")

            ctk.CTkLabel(card,
                         text=f"★ {c['rating']}  ·  студентов: {len(c['students'])}",
                         text_color="gray").pack(anchor="w", padx=12)

            if c["students"]:
                ctk.CTkLabel(card, text="Студенты:",
                             font=ctk.CTkFont(weight="bold")
                             ).pack(anchor="w", padx=12, pady=(8, 2))
                for s in c["students"]:
                    ctk.CTkLabel(
                        card,
                        text=f"  • {s['name']} ({s['email']}) — {s['progress_percent']}%"
                    ).pack(anchor="w", padx=12)
            else:
                ctk.CTkLabel(card, text="Студентов пока нет",
                             text_color="gray").pack(anchor="w", padx=12, pady=(8, 0))

            btn_row = ctk.CTkFrame(card, fg_color="transparent")
            btn_row.pack(fill="x", padx=12, pady=(10, 10))
            ctk.CTkButton(btn_row, text="+ Модуль", width=110, height=28,
                          command=lambda cid=c["id"]: _new_module(cid)
                          ).pack(side="left")
            ctk.CTkButton(btn_row, text="+ Урок", width=110, height=28,
                          fg_color="#10b981",
                          command=lambda cid=c["id"]: _new_lesson(cid)
                          ).pack(side="left", padx=8)

    def _new_course(reload_fn):
        CourseDialog(app, state.user["id"], reload_fn)

    def _delete_course(cid, name, reload_fn):
        if not messagebox.askyesno("Удалить курс", f"Удалить «{name}»?"):
            return
        try:
            api.delete_course(cid)
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return
        reload_fn()

    def _new_module(curs_id):
        dlg = ctk.CTkInputDialog(text="Название модуля:", title="Новый модуль")
        title = dlg.get_input()
        if not title:
            return
        dlg2 = ctk.CTkInputDialog(text="Номер модуля (1–99):", title="Новый модуль")
        num_str = dlg2.get_input()
        if not num_str:
            return
        try:
            num = int(num_str)
        except ValueError:
            messagebox.showwarning("Ошибка", "Номер должен быть числом")
            return
        try:
            api.create_module({"curs_id": curs_id, "title": title.strip(), "num": num})
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return
        messagebox.showinfo("Готово", "Модуль добавлен")

    def _new_lesson(curs_id):
        try:
            c = api.course_details(curs_id)
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return
        if not c["program"]:
            messagebox.showwarning("Внимание",
                                   "Сначала создайте хотя бы один модуль")
            return

        mods_list = c["program"]
        labels = [f"{m['num']} — {m['title']}" for m in mods_list]
        chosen = _ask_choice("Выберите модуль:", labels)
        if chosen is None:
            return
        module = mods_list[chosen]

        dlg = ctk.CTkInputDialog(text="Название урока:", title="Новый урок")
        title = dlg.get_input()
        if not title:
            return

        dlg2 = ctk.CTkInputDialog(text="Номер урока:", title="Новый урок")
        num_str = dlg2.get_input()
        if not num_str:
            return
        try:
            num = int(num_str)
        except ValueError:
            messagebox.showwarning("Ошибка", "Номер должен быть числом")
            return

        dlg3 = ctk.CTkInputDialog(text="Длительность (мин):", title="Новый урок")
        t_str = dlg3.get_input() or "0"
        try:
            t = int(t_str)
        except ValueError:
            t = 0

        dlg4 = ctk.CTkInputDialog(text="Контент урока (необязательно):",
                                  title="Новый урок")
        content = dlg4.get_input() or ""

        try:
            api.create_lesson({
                "module_id": module["id"],
                "title": title.strip(),
                "num": num,
                "time_minutes": t,
                "content": content,
            })
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return
        messagebox.showinfo("Готово", "Урок добавлен")

    load()


def _ask_choice(prompt: str, options: list[str]):
    win = ctk.CTkToplevel()
    win.title("Выбор")
    win.geometry("420x360")
    result = {"idx": None}

    ctk.CTkLabel(win, text=prompt, justify="left",
                 wraplength=380).pack(padx=12, pady=10)

    def pick(idx):
        result["idx"] = idx
        win.destroy()

    for i, opt in enumerate(options):
        ctk.CTkButton(win, text=opt,
                      command=lambda idx=i: pick(idx)
                      ).pack(fill="x", padx=12, pady=4)

    win.grab_set()
    win.wait_window()
    return result["idx"]


class CourseDialog(ctk.CTkToplevel):
    def __init__(self, parent, prof_id: int, on_ok):
        super().__init__(parent)
        self.prof_id = prof_id
        self.on_ok = on_ok
        self.title("Новый курс")
        self.geometry("520x520")
        self.grab_set()

        ctk.CTkLabel(self, text="Название курса").pack(anchor="w", padx=12, pady=(10, 0))
        self.name = ctk.CTkEntry(self)
        self.name.pack(fill="x", padx=12)

        ctk.CTkLabel(self, text="Категория").pack(anchor="w", padx=12, pady=(10, 0))
        try:
            cats = api.categories()
        except api.ApiError:
            cats = []
        self._cats = {c["title"]: c["id"] for c in cats}
        self.cat = ctk.CTkComboBox(self,
                                   values=list(self._cats.keys()) or ["—"],
                                   state="readonly")
        self.cat.pack(fill="x", padx=12)

        ctk.CTkLabel(self, text="Сложность (1–5)").pack(anchor="w", padx=12, pady=(10, 0))
        self.comp = ctk.CTkOptionMenu(self, values=["1", "2", "3", "4", "5"])
        self.comp.set("1")
        self.comp.pack(fill="x", padx=12)

        ctk.CTkLabel(self, text="Описание").pack(anchor="w", padx=12, pady=(10, 0))
        self.desc = ctk.CTkTextbox(self, height=100)
        self.desc.pack(fill="x", padx=12)

        ctk.CTkLabel(self, text="URL обложки").pack(anchor="w", padx=12, pady=(10, 0))
        self.img = ctk.CTkEntry(self)
        self.img.pack(fill="x", padx=12)

        ctk.CTkButton(self, text="Создать", command=self._create).pack(pady=14)

    def _create(self):
        name = self.name.get().strip()
        if not name:
            messagebox.showwarning("Ошибка", "Введите название")
            return
        cat_id = self._cats.get(self.cat.get())
        if not cat_id:
            messagebox.showwarning("Ошибка", "Выберите категорию")
            return
        data = {
            "prof_id": self.prof_id,
            "curs_name": name,
            "category_id": cat_id,
            "curs_complexity": int(self.comp.get()),
            "curs_desc": self.desc.get("1.0", "end").strip(),
            "curs_image": self.img.get().strip(),
        }
        try:
            api.create_course(data)
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return
        messagebox.showinfo("Готово", "Курс создан")
        self.destroy()
        self.on_ok()