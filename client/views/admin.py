import customtkinter as ctk
from tkinter import messagebox
from .. import state
from .. import api_client as api

ROLE_NAMES = {1: "Студент", 2: "Преподаватель", 3: "Администратор"}


def render(parent, app):
    if not state.user or state.user["role_title"] != "Администратор":
        ctk.CTkLabel(parent, text="Доступно только администраторам",
                     text_color="gray").pack(pady=30)
        return

    tabs = ctk.CTkTabview(parent)
    tabs.pack(fill="both", expand=True)
    tab_users = tabs.add("Пользователи")
    tab_cats = tabs.add("Категории")
    tab_revs = tabs.add("Отзывы")
    tab_role_reqs = tabs.add("Заявки на роль")

    def load_users(search_text=""):
        for w in tab_users.winfo_children():
            w.destroy()

        bar = ctk.CTkFrame(tab_users, fg_color="transparent")
        bar.pack(fill="x", pady=(0, 8))
        search = ctk.CTkEntry(bar,
                              placeholder_text="Поиск: логин / имя / email",
                              width=280)
        search.pack(side="left", padx=(0, 8))
        ctk.CTkButton(bar, text="Найти", width=90,
                      command=lambda: load_users(search.get().strip())
                      ).pack(side="left")
        ctk.CTkButton(bar, text="Сброс", fg_color="gray", width=90,
                      command=lambda: load_users("")).pack(side="left", padx=6)

        try:
            users = api.admin_users(search_text or None)
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return

        scroll = ctk.CTkScrollableFrame(tab_users)
        scroll.pack(fill="both", expand=True)

        if not users:
            ctk.CTkLabel(scroll, text="Пользователи не найдены",
                         text_color="gray").pack(pady=20)
            return

        for u in users:
            row = ctk.CTkFrame(scroll, corner_radius=8)
            row.pack(fill="x", pady=4, padx=4)

            role_title = ROLE_NAMES.get(u["role_id"], f"роль {u['role_id']}")
            text = (f"#{u['id']}  {u['login']} — {u['name']}  "
                    f"({u['email']})  ·  {role_title}")
            ctk.CTkLabel(row, text=text, anchor="w").pack(
                side="left", padx=12, pady=8, fill="x", expand=True)

            ctk.CTkButton(row, text="Роль", width=80, height=28,
                          command=lambda u=u: _change_role(u, load_users)
                          ).pack(side="right", padx=4, pady=6)
            ctk.CTkButton(row, text="Удалить", width=90, height=28,
                          fg_color="#ef4444",
                          command=lambda u=u: _delete_user(u, load_users)
                          ).pack(side="right", padx=4, pady=6)

    def _change_role(u, reload_fn):
        win = ctk.CTkToplevel(app)
        win.title(f"Роль: {u['login']}")
        win.geometry("300x260")
        win.grab_set()

        selected = {"id": u["role_id"]}

        def pick(rid):
            selected["id"] = rid
            win.destroy()

        for rid, rname in ROLE_NAMES.items():
            ctk.CTkButton(win, text=rname,
                          command=lambda rid=rid: pick(rid)
                          ).pack(fill="x", padx=16, pady=8)

        win.wait_window()
        if selected["id"] != u["role_id"]:
            try:
                api.admin_change_role(u["id"], selected["id"])
            except api.ApiError as e:
                messagebox.showerror("Ошибка", str(e))
                return
            messagebox.showinfo("Готово", "Роль обновлена")
            reload_fn()

    def _delete_user(u, reload_fn):
        if not messagebox.askyesno("Удалить пользователя",
                                   f"Удалить {u['login']} ({u['name']})?"):
            return
        try:
            api.admin_delete_user(u["id"])
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return
        reload_fn()

    def load_cats():
        for w in tab_cats.winfo_children():
            w.destroy()

        bar = ctk.CTkFrame(tab_cats, fg_color="transparent")
        bar.pack(fill="x", pady=(0, 8))
        ctk.CTkButton(bar, text="+ Новая категория",
                      command=lambda: _new_cat(load_cats)).pack(side="left")
        ctk.CTkButton(bar, text="Обновить", fg_color="gray",
                      command=load_cats).pack(side="left", padx=6)

        try:
            cats = api.categories()
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return

        scroll = ctk.CTkScrollableFrame(tab_cats)
        scroll.pack(fill="both", expand=True)

        if not cats:
            ctk.CTkLabel(scroll, text="Категорий нет",
                         text_color="gray").pack(pady=20)
            return

        for c in cats:
            row = ctk.CTkFrame(scroll, corner_radius=8)
            row.pack(fill="x", pady=4, padx=4)

            ctk.CTkLabel(row, text=f"#{c['id']}  {c['title']}",
                         anchor="w",
                         font=ctk.CTkFont(weight="bold")
                         ).pack(side="left", padx=12, pady=8)
            if c.get("category_desc"):
                ctk.CTkLabel(row, text=c["category_desc"],
                             text_color="gray").pack(side="left", padx=8)

            ctk.CTkButton(row, text="Удалить", width=90, height=28,
                          fg_color="#ef4444",
                          command=lambda c=c: _del_cat(c, load_cats)
                          ).pack(side="right", padx=6, pady=6)

    def load_role_requests():
        for w in tab_role_reqs.winfo_children():
            w.destroy()

        bar = ctk.CTkFrame(tab_role_reqs, fg_color="transparent")
        bar.pack(fill="x", pady=(0, 8))
        ctk.CTkButton(bar, text="Обновить", fg_color="gray",
                      command=load_role_requests).pack(side="left")

        try:
            all_users = api.admin_users()
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return

        requests = [
            u for u in all_users
            if (u.get("interests") or "").startswith("ЗАЯВКА НА РОЛЬ:")
               and u["role_id"] == 1
        ]

        scroll = ctk.CTkScrollableFrame(tab_role_reqs)
        scroll.pack(fill="both", expand=True)

        if not requests:
            ctk.CTkLabel(scroll, text="Новых заявок нет",
                         text_color="gray").pack(pady=20)
            return

        for u in requests:
            row = ctk.CTkFrame(scroll, corner_radius=8)
            row.pack(fill="x", pady=4, padx=4)

            ctk.CTkLabel(
                row,
                text=f"#{u['id']} {u['login']} — {u['name']} ({u['email']}) · {u['interests']}",
                anchor="w"
            ).pack(side="left", padx=12, pady=8, fill="x", expand=True)

            ctk.CTkButton(row, text="Дать преподавателя", width=170, height=28,
                          fg_color="#10b981",
                          command=lambda u=u: _approve_role(u, load_role_requests)
                          ).pack(side="right", padx=4, pady=6)

    def _approve_role(u, reload_fn):
        try:
            api.admin_change_role(u["id"], 2)
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return
        messagebox.showinfo("Готово", f"{u['login']} теперь Преподаватель")
        reload_fn()

    def _new_cat(reload_fn):
        dlg = ctk.CTkInputDialog(text="Название категории:",
                                 title="Новая категория")
        title = dlg.get_input()
        if not title:
            return
        dlg2 = ctk.CTkInputDialog(text="Описание категории:",
                                  title="Новая категория")
        desc = dlg2.get_input() or ""
        try:
            api.admin_create_category(title.strip(), desc.strip())
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return
        messagebox.showinfo("Готово", "Категория добавлена")
        reload_fn()

    def _del_cat(c, reload_fn):
        if not messagebox.askyesno("Удалить категорию",
                                   f"Удалить «{c['title']}»?"):
            return
        try:
            api.admin_delete_category(c["id"])
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return
        reload_fn()

    def load_revs():
        for w in tab_revs.winfo_children():
            w.destroy()

        bar = ctk.CTkFrame(tab_revs, fg_color="transparent")
        bar.pack(fill="x", pady=(0, 8))
        ctk.CTkButton(bar, text="Обновить", fg_color="gray",
                      command=load_revs).pack(side="left")

        try:
            revs = api.admin_reviews()
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return

        scroll = ctk.CTkScrollableFrame(tab_revs)
        scroll.pack(fill="both", expand=True)

        if not revs:
            ctk.CTkLabel(scroll, text="Отзывов нет",
                         text_color="gray").pack(pady=20)
            return

        status_map = {0: "На модерации", 1: "Одобрен", 2: "Отклонён"}
        status_color = {0: "#f59e0b", 1: "#10b981", 2: "#ef4444"}

        for r in revs:
            card = ctk.CTkFrame(scroll, corner_radius=8)
            card.pack(fill="x", pady=4, padx=4)

            top = ctk.CTkFrame(card, fg_color="transparent")
            top.pack(fill="x", padx=12, pady=(8, 2))
            ctk.CTkLabel(top,
                         text=f"Отзыв #{r['id']} — курс {r['curs_id']}, "
                              f"студент {r['stud_id']}",
                         font=ctk.CTkFont(weight="bold")).pack(side="left")
            ctk.CTkLabel(top, text=status_map.get(r["mod_status"], "?"),
                         text_color=status_color.get(r["mod_status"], "gray")
                         ).pack(side="right")

            ctk.CTkLabel(card, text=f"{'★' * r['mark']}  ({r['mark']}/5)",
                         text_color="#fb8500").pack(anchor="w", padx=12)

            if r.get("feedback_text"):
                ctk.CTkLabel(card, text=r["feedback_text"],
                             wraplength=900, justify="left"
                             ).pack(anchor="w", padx=12, pady=(0, 4))

            btn_row = ctk.CTkFrame(card, fg_color="transparent")
            btn_row.pack(fill="x", padx=12, pady=(4, 10))
            ctk.CTkButton(btn_row, text="Одобрить", width=110, height=28,
                          fg_color="#10b981",
                          command=lambda rid=r["id"]: _moderate(rid, 1, load_revs)
                          ).pack(side="left")
            ctk.CTkButton(btn_row, text="Отклонить", width=110, height=28,
                          fg_color="#ef4444",
                          command=lambda rid=r["id"]: _moderate(rid, 2, load_revs)
                          ).pack(side="left", padx=6)
            ctk.CTkButton(btn_row, text="На модерацию", width=130, height=28,
                          fg_color="gray",
                          command=lambda rid=r["id"]: _moderate(rid, 0, load_revs)
                          ).pack(side="left")

    def _moderate(rid, new_status, reload_fn):
        try:
            api.admin_moderate(rid, new_status)
        except api.ApiError as e:
            messagebox.showerror("Ошибка", str(e))
            return
        reload_fn()

    load_users()
    load_cats()
    load_revs()
    load_role_requests()