import customtkinter as ctk
from tkinter import messagebox
from .. import state
from .. import api_client as api

def render(parent, app):
    if not state.user:
        state.go("login")
        return

    scroll = ctk.CTkScrollableFrame(parent)
    scroll.pack(fill="both", expand=True)

    def load():
        for w in scroll.winfo_children():
            w.destroy()
        try:
            d = api.dashboard(state.user["id"])
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return

        ctk.CTkLabel(scroll, text="Мои курсы",
                     font=ctk.CTkFont(size=22, weight="bold")
                     ).pack(anchor="w", pady=(0, 10))

        if not d["courses"]:
            ctk.CTkLabel(scroll, text="Вы ещё не записаны на курсы",
                         text_color="gray").pack(anchor="w", pady=20)
            return

        for c in d["courses"]:
            p = c["progress"]
            card = ctk.CTkFrame(scroll, corner_radius=10)
            card.pack(fill="x", pady=6)

            top = ctk.CTkFrame(card, fg_color="transparent")
            top.pack(fill="x", padx=12, pady=(10, 4))
            ctk.CTkLabel(top, text=c["curs_name"],
                         font=ctk.CTkFont(size=16, weight="bold")).pack(side="left")
            ctk.CTkButton(top, text="Открыть", width=100, height=28,
                          command=lambda cid=c["curs_id"]: _open(cid)
                          ).pack(side="right")

            info = (f"Пройдено: {p['completed_lessons']} / {p['total_lessons']}  "
                    f"·  {p['percent']}%")
            ctk.CTkLabel(card, text=info, text_color="gray").pack(anchor="w", padx=12)

            bar = ctk.CTkProgressBar(card, width=600)
            bar.pack(anchor="w", padx=12, pady=6)
            bar.set(p["percent"] / 100)

            mods_line = "  ".join(
                f"М{m['num']}: {m['completed']}/{m['total']} ({m['percent']}%)"
                for m in p["modules"]
            )
            ctk.CTkLabel(card, text=mods_line, text_color="gray",
                         font=ctk.CTkFont(size=11)
                         ).pack(anchor="w", padx=12, pady=(0, 10))

    def _open(cid):
        state._current_course = cid
        state.go("course")

    ctk.CTkButton(parent, text="Обновить", width=120,
                  command=load).pack(side="bottom", pady=8)
    load()