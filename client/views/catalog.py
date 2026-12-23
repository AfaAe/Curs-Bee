import customtkinter as ctk
from tkinter import messagebox
from .. import state
from .. import api_client as api


def render(parent, app):
    if state.is_guest:
        banner = ctk.CTkFrame(parent, fg_color="#fef3c7", corner_radius=8)
        banner.pack(fill="x", pady=(0, 10))
        ctk.CTkLabel(
            banner,
            text="👤 Вы просматриваете каталог как гость. "
                 "Войдите, чтобы записываться на курсы.",
            text_color="#92400e",
        ).pack(side="left", padx=12, pady=8)
        ctk.CTkButton(banner, text="Войти", width=90,
                      command=lambda: state.go("login")).pack(side="right", padx=6)
        ctk.CTkButton(banner, text="Регистрация", width=110,
                      fg_color="#e5e7eb", text_color="black",
                      command=lambda: state.go("register")).pack(side="right")

    bar = ctk.CTkFrame(parent)
    bar.pack(fill="x", pady=(0, 12))

    search = ctk.CTkEntry(bar, placeholder_text="Поиск...", width=220)
    search.pack(side="left", padx=6, pady=8)

    try:
        cats = api.categories()
    except api.ApiError:
        cats = []

    cat_titles = ["Все категории"] + [c["title"] for c in cats]
    _cats = {c["title"]: c["id"] for c in cats}

    cat = ctk.CTkComboBox(bar, width=180, values=cat_titles, state="readonly")
    cat.set("Все категории")
    cat.pack(side="left", padx=6)

    comp = ctk.CTkComboBox(bar, width=150,
                           values=["Любая сложность", "1", "2", "3", "4", "5"],
                           state="readonly")
    comp.set("Любая сложность")
    comp.pack(side="left", padx=6)

    sort = ctk.CTkComboBox(bar, width=180,
                           values=["По умолчанию", "По названию",
                                   "По рейтингу", "По популярности"],
                           state="readonly")
    sort.set("По умолчанию")
    sort.pack(side="left", padx=6)

    list_frame = ctk.CTkScrollableFrame(parent)
    list_frame.pack(fill="both", expand=True)

    def load():
        for w in list_frame.winfo_children():
            w.destroy()

        cat_val = cat.get()
        cat_id = _cats.get(cat_val) if cat_val != "Все категории" else None

        comp_val_str = comp.get()
        try:
            comp_val = int(comp_val_str) if comp_val_str and comp_val_str != "Любая сложность" else None
        except ValueError:
            comp_val = None

        sort_map = {
            "По умолчанию": ("id", "asc"),
            "По названию": ("title", "asc"),
            "По рейтингу": ("rating", "desc"),
            "По популярности": ("popularity", "desc"),
        }
        sort_by, order = sort_map.get(sort.get(), ("id", "asc"))

        try:
            courses = api.courses(
                search=search.get().strip() or None,
                category_id=cat_id,
                complexity=comp_val,
                sort_by=sort_by,
                order=order,
            )
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return

        if not courses:
            ctk.CTkLabel(list_frame, text="Курсы не найдены",
                         text_color="gray").pack(pady=30)
            return

        for c in courses:
            card = ctk.CTkFrame(list_frame, corner_radius=10)
            card.pack(fill="x", pady=6, padx=4)

            top = ctk.CTkFrame(card, fg_color="transparent")
            top.pack(fill="x", padx=12, pady=(10, 4))
            ctk.CTkLabel(top, text=c["curs_name"],
                         font=ctk.CTkFont(size=16, weight="bold")).pack(side="left")

            meta = (f"{c['category_title']} · сложность {c['curs_complexity']} · "
                    f"★ {c['rating']} · 👥 {c['popularity']} · преп.: {c['prof_name']}")
            ctk.CTkLabel(card, text=meta, text_color="gray",
                         font=ctk.CTkFont(size=12)).pack(anchor="w", padx=12)

            if c["curs_desc"]:
                ctk.CTkLabel(card, text=c["curs_desc"][:200], wraplength=900,
                             justify="left").pack(anchor="w", padx=12, pady=(2, 6))

            ctk.CTkButton(card, text="Подробнее", width=130, height=30,
                          command=lambda cid=c["id"]: _open(cid)
                          ).pack(anchor="e", padx=12, pady=(0, 10))

    def _open(cid):
        state._current_course = cid
        state.go("course")

    ctk.CTkButton(bar, text="Найти", width=90, command=load).pack(side="left", padx=6)

    def _reset():
        search.delete(0, "end")
        cat.set("Все категории")
        comp.set("Любая сложность")
        sort.set("По умолчанию")
        load()

    ctk.CTkButton(bar, text="Сброс", width=90, fg_color="gray",
                  command=_reset).pack(side="left", padx=6)
    load()