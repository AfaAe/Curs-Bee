import requests
from typing import Any, Optional

BASE_URL = "http://127.0.0.1:8000"


class ApiError(Exception):
    def __init__(self, message: str, status: int = 0):
        super().__init__(message)
        self.status = status


def _req(method: str, path: str, *, params=None, json=None) -> Any:
    try:
        r = requests.request(method, f"{BASE_URL}{path}",
                             params=params, json=json, timeout=30)
    except requests.RequestException as e:
        raise ApiError(f"Сервер недоступен: {e}")
    if r.status_code >= 400:
        try:
            detail = r.json().get("detail", r.text)
        except Exception:
            detail = r.text
        raise ApiError(str(detail), r.status_code)
    return r.json() if r.content else None


def register(login, name, email, password, group_name="", interests=None):
    return _req("POST", "/auth/register", json={
        "login": login, "name": name, "email": email,
        "password": password, "group_name": group_name, "interests": interests,
    })


def login(login_or_email: str, password: str):
    return _req("POST", "/auth/login", json={
        "login_or_email": login_or_email, "password": password,
    })


def categories() -> list:
    return _req("GET", "/categories")


def courses(search=None, category_id=None, complexity=None,
            sort_by="id", order="asc") -> list:
    return _req("GET", "/courses", params={
        "search": search, "category_id": category_id,
        "complexity": complexity, "sort_by": sort_by, "order": order,
    })


def course_details(curs_id: int, stud_id: Optional[int] = None) -> dict:
    return _req("GET", f"/courses/{curs_id}",
                params={"stud_id": stud_id} if stud_id else None)


def enroll(stud_id: int, curs_id: int):
    return _req("POST", "/enrollments",
                json={"stud_id": stud_id, "curs_id": curs_id})


def complete_lesson(stud_id: int, lesson_id: int):
    return _req("POST", "/progress/complete",
                json={"stud_id": stud_id, "lesson_id": lesson_id})


def dashboard(stud_id: int) -> dict:
    return _req("GET", f"/student/{stud_id}/dashboard")


def create_review(curs_id, stud_id, mark, text=None):
    return _req("POST", "/reviews", json={
        "curs_id": curs_id, "stud_id": stud_id,
        "mark": mark, "feedback_text": text,
    })


def professor_courses(prof_id: int) -> list:
    return _req("GET", f"/professor/{prof_id}/courses")


def create_course(data: dict):
    return _req("POST", "/courses", json=data)


def delete_course(curs_id: int):
    return _req("DELETE", f"/courses/{curs_id}")


def create_module(data: dict):
    return _req("POST", "/modules", json=data)


def delete_module(mod_id: int):
    return _req("DELETE", f"/modules/{mod_id}")


def create_lesson(data: dict):
    return _req("POST", "/lessons", json=data)


def delete_lesson(lesson_id: int):
    return _req("DELETE", f"/lessons/{lesson_id}")


def admin_users(search=None) -> list:
    return _req("GET", "/admin/users",
                params={"search": search} if search else None)


def admin_change_role(user_id: int, role_id: int):
    return _req("PATCH", f"/admin/users/{user_id}/role",
                json={"role_id": role_id})


def admin_delete_user(user_id: int):
    return _req("DELETE", f"/admin/users/{user_id}")


def admin_create_category(title: str, desc: str = ""):
    return _req("POST", "/admin/categories",
                json={"title": title, "category_desc": desc})


def admin_delete_category(cat_id: int):
    return _req("DELETE", f"/admin/categories/{cat_id}")


def admin_reviews() -> list:
    return _req("GET", "/admin/reviews")


def admin_moderate(review_id: int, status: int):
    return _req("PATCH", f"/admin/reviews/{review_id}/moderate",
                params={"mod_status": status})