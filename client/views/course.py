import customtkinter as ctk
from tkinter import messagebox
from .. import state
from .. import api_client as api


def render(parent, app):
    cid = getattr(state, "_current_course", None)
    if not cid:
        state.go("catalog")
        return

    scroll = ctk.CTkScrollableFrame(parent)
    scroll.pack(fill="both", expand=True)

    def load():
        for w in scroll.winfo_children():
            w.destroy()
        try:
            c = api.course_details(cid, state.user["id"] if state.user else None)
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return

        ctk.CTkButton(scroll, text="← Назад в каталог", width=160, height=30,
                      fg_color="gray", command=lambda: state.go("catalog")
                      ).pack(anchor="w", pady=(0, 10))

        ctk.CTkLabel(scroll, text=c["curs_name"],
                     font=ctk.CTkFont(size=24, weight="bold")).pack(anchor="w")
        ctk.CTkLabel(scroll,
                     text=(f"{c['category_title']} · сложность {c['curs_complexity']} · "
                           f"преп.: {c['prof_name']} · ★ {c['rating']}"),
                     text_color="gray").pack(anchor="w")

        if c["curs_desc"]:
            ctk.CTkLabel(scroll, text=c["curs_desc"], wraplength=950,
                         justify="left").pack(anchor="w", pady=(8, 12))

        if not state.user:
            if state.is_guest:
                info = ctk.CTkFrame(scroll, fg_color="#fef3c7", corner_radius=8)
                info.pack(fill="x", pady=(0, 12))
                ctk.CTkLabel(info,
                             text="👤 Вы в режиме гостя. Запись и прохождение уроков недоступны.",
                             text_color="#92400e").pack(padx=12, pady=10, anchor="w")
                ctk.CTkButton(info, text="Войти", width=120,
                              command=lambda: state.go("login")
                              ).pack(padx=12, pady=(0, 10), anchor="w")
            else:
                ctk.CTkLabel(scroll, text="Войдите, чтобы записаться на курс",
                             text_color="gray").pack(anchor="w", pady=(0, 12))
        elif not c["is_enrolled"]:
            ctk.CTkButton(scroll, text="Записаться на курс", width=200,
                          command=lambda: _enroll(load)).pack(anchor="w", pady=(0, 12))
        else:
            ctk.CTkLabel(scroll, text="✓ Вы записаны на курс",
                         text_color="#10b981").pack(anchor="w", pady=(0, 12))

        ctk.CTkLabel(scroll, text="Программа курса",
                     font=ctk.CTkFont(size=18, weight="bold")).pack(anchor="w", pady=(8, 4))

        for m in c["program"]:
            m_card = ctk.CTkFrame(scroll, corner_radius=8)
            m_card.pack(fill="x", pady=4)
            ctk.CTkLabel(m_card, text=f"Модуль {m['num']}. {m['title']}",
                         font=ctk.CTkFont(size=14, weight="bold")
                         ).pack(anchor="w", padx=12, pady=(8, 4))

            for l in m["lessons"]:
                row = ctk.CTkFrame(m_card, fg_color="transparent")
                row.pack(fill="x", padx=12, pady=2)
                mark = "✓" if l["is_completed"] else " "
                ctk.CTkLabel(row,
                             text=f"  {mark} {m['num']}.{l['num']} {l['title']} · {l['time_minutes']} мин",
                             anchor="w").pack(side="left", fill="x", expand=True)
                if state.user and c["is_enrolled"] and not l["is_completed"]:
                    ctk.CTkButton(row, text="Пройден", width=90, height=26,
                                  command=lambda lid=l["id"]: _complete(lid, load)
                                  ).pack(side="right", padx=4)
                if l.get("content"):
                    ctk.CTkButton(row, text="📄", width=34, height=26,
                                  fg_color="gray",
                                  command=lambda t=l["content"], title=l["title"]:
                                  _show_lesson(title, t)).pack(side="right", padx=4)

        ctk.CTkLabel(scroll, text="Отзывы",
                     font=ctk.CTkFont(size=18, weight="bold")).pack(anchor="w", pady=(16, 4))
        if not c["reviews"]:
            ctk.CTkLabel(scroll, text="Пока нет отзывов",
                         text_color="gray").pack(anchor="w")
        else:
            for r in c["reviews"]:
                rc = ctk.CTkFrame(scroll, corner_radius=8)
                rc.pack(fill="x", pady=4)
                ctk.CTkLabel(rc, text=f"{'★' * r['mark']} ({r['mark']}/5) — {r['stud_name']}",
                             font=ctk.CTkFont(weight="bold")).pack(anchor="w", padx=12, pady=(8, 2))
                if r["feedback_text"]:
                    ctk.CTkLabel(rc, text=r["feedback_text"], wraplength=900,
                                 justify="left").pack(anchor="w", padx=12)
                ctk.CTkLabel(rc, text=str(r["date"])[:16], text_color="gray",
                             font=ctk.CTkFont(size=11)).pack(anchor="w", padx=12, pady=(0, 8))

        if state.user and c["is_enrolled"]:
            ctk.CTkLabel(scroll, text="Оставить отзыв",
                         font=ctk.CTkFont(size=16, weight="bold")
                         ).pack(anchor="w", pady=(16, 4))
            form = ctk.CTkFrame(scroll, corner_radius=8)
            form.pack(fill="x", pady=4)
            mark_var = ctk.StringVar(value="5")
            ctk.CTkLabel(form, text="Оценка:").pack(anchor="w", padx=12, pady=(8, 2))
            ctk.CTkOptionMenu(form, values=["1", "2", "3", "4", "5"],
                              variable=mark_var, width=100).pack(anchor="w", padx=12)
            ctk.CTkLabel(form, text="Комментарий:").pack(anchor="w", padx=12, pady=(8, 2))
            text = ctk.CTkTextbox(form, height=80, width=700)
            text.pack(padx=12, pady=(0, 8))

            def send():
                try:
                    api.create_review(cid, state.user["id"], int(mark_var.get()),
                                      text.get("1.0", "end").strip() or None)
                except api.ApiError as e:
                    messagebox.showerror("Ошибка", str(e))
                    return
                messagebox.showinfo("Спасибо", "Отзыв отправлен на модерацию")
                load()

            ctk.CTkButton(form, text="Отправить отзыв", width=200,
                          command=send).pack(anchor="w", padx=12, pady=(0, 10))

    def _enroll(reload_fn):
        try:
            api.enroll(state.user["id"], cid)
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return
        messagebox.showinfo("Готово", "Вы записаны на курс")
        reload_fn()

    def _complete(lesson_id, reload_fn):
        try:
            api.complete_lesson(state.user["id"], lesson_id)
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return
        reload_fn()

    def _show_lesson(title, content):
        win = ctk.CTkToplevel(app)
        win.title(title)
        win.geometry("700x500")
        tb = ctk.CTkTextbox(win, wrap="word")
        tb.pack(fill="both", expand=True, padx=12, pady=12)
        tb.insert("1.0", content)
        tb.configure(state="disabled")

    load()