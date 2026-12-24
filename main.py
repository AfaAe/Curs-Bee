from datetime import datetime
from typing import Optional
import bcrypt
from fastapi import FastAPI, HTTPException, Query
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel, EmailStr, Field
from sqlalchemy import func
from sqlalchemy.orm import sessionmaker

from db import (
    engine, roles, users, category, catalog, modules,
    lessons, texts, reviews, status, enrollments, progress
)

SessionLocal = sessionmaker(bind=engine, autoflush=False, autocommit=False)
app = FastAPI(title="Curs-Bee API")

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_methods=["*"],
    allow_headers=["*"],
)


class RegisterRequest(BaseModel):
    login: str = Field(..., min_length=3, max_length=30)
    name: str = Field(..., min_length=2)
    email: EmailStr
    password: str = Field(..., min_length=6)
    group_name: str = ""
    interests: Optional[str] = None
    user_image: Optional[str] = None



class LoginRequest(BaseModel):
    login_or_email: str
    password: str

class AvatarUpdate(BaseModel):
    user_image: Optional[str] = None



class CourseCreate(BaseModel):
    prof_id: int
    curs_name: str
    category_id: int
    curs_complexity: int = Field(1, ge=1, le=5)
    curs_desc: str = ""
    curs_image: str = ""


class ModuleCreate(BaseModel):
    curs_id: int
    title: str
    num: int


class LessonCreate(BaseModel):
    module_id: int
    title: str
    num: int
    time_minutes: int = 0
    content: str = ""


class EnrollRequest(BaseModel):
    stud_id: int
    curs_id: int


class CompleteLessonRequest(BaseModel):
    stud_id: int
    lesson_id: int


class ReviewCreate(BaseModel):
    curs_id: int
    stud_id: int
    mark: int = Field(..., ge=1, le=5)
    feedback_text: Optional[str] = None


class CategoryCreate(BaseModel):
    title: str
    category_desc: str = ""


class RoleUpdate(BaseModel):
    role_id: int


def hash_password(plain: str) -> str:
    return bcrypt.hashpw(plain.encode("utf-8"), bcrypt.gensalt()).decode("utf-8")


def verify_password(plain: str, hashed: str) -> bool:
    try:
        return bcrypt.checkpw(plain.encode("utf-8"), hashed.encode("utf-8"))
    except Exception:
        return False


def recalculate_course_rating(db, curs_id: int) -> float:
    avg = db.query(func.avg(reviews.mark)).filter(
        reviews.curs_id == curs_id, reviews.mod_status == 1
    ).scalar()
    new_rating = round(float(avg), 2) if avg else 0.0
    course = db.query(catalog).filter(catalog.id == curs_id).first()
    if course:
        course.rating = new_rating
        db.commit()
    return new_rating


def update_enrollment_progress(db, stud_id: int, curs_id: int) -> dict:
    mods = db.query(modules).filter(modules.curs_id == curs_id).order_by(modules.num).all()
    done_ids = {
        row[0] for row in db.query(progress.lesson_id).filter(progress.stud_id == stud_id).all()
    }

    total_lessons = 0
    completed_count = 0
    done_codes = []
    modules_breakdown = []

    for m in mods:
        m_lessons = db.query(lessons).filter(lessons.module_id == m.id).order_by(lessons.num).all()
        m_total = len(m_lessons)
        m_done = 0
        for l in m_lessons:
            total_lessons += 1
            if l.id in done_ids:
                completed_count += 1
                m_done += 1
                done_codes.append(f"{m.num}.{l.num}")
        modules_breakdown.append({
            "module_id": m.id,
            "num": m.num,
            "title": m.title,
            "completed": m_done,
            "total": m_total,
            "percent": round(m_done / m_total * 100, 1) if m_total else 0.0
        })

    percent = round(completed_count / total_lessons * 100, 2) if total_lessons else 0.0

    enr = db.query(enrollments).filter(
        enrollments.stud_id == stud_id, enrollments.curs_id == curs_id
    ).first()
    if enr:
        enr.complete_lessons = ";".join(done_codes) if done_codes else None
        enr.num_of_lessons = total_lessons
        enr.progress_lessons = percent
        if completed_count == total_lessons and total_lessons > 0:
            done_status = db.query(status).filter(status.title == "Завершён").first()
            if done_status:
                enr.status_id = done_status.id
        elif completed_count > 0:
            in_prog = db.query(status).filter(status.title == "В процессе").first()
            if in_prog:
                enr.status_id = in_prog.id
        db.commit()

    return {
        "completed_lessons": completed_count,
        "total_lessons": total_lessons,
        "percent": percent,
        "modules": modules_breakdown
    }


@app.post("/auth/register", tags=["Авторизация"])
def register(data: RegisterRequest):
    with SessionLocal() as db:
        exists = db.query(users).filter(
            (users.login == data.login) | (users.email == data.email)
        ).first()
        if exists:
            raise HTTPException(status_code=400, detail="Логин или email заняты")

        stud_role = db.query(roles).filter(roles.title == "Студент").first()
        role_id = stud_role.id if stud_role else 1

        new_user = users(
            login=data.login,
            name=data.name,
            email=data.email,
            password=hash_password(data.password),
            role_id=role_id,
            date=datetime.now(),
            group_name=data.group_name,
            interests=data.interests,
            user_image=data.user_image

        )
        db.add(new_user)
        db.commit()
        db.refresh(new_user)
        return {
            "id": new_user.id,
            "login": new_user.login,
            "name": new_user.name,
            "email": new_user.email,
            "role_id": new_user.role_id,
            "role_title": "Студент"
        }


@app.post("/auth/login", tags=["Авторизация"])
def login(data: LoginRequest):
    with SessionLocal() as db:
        user = db.query(users).filter(
            (users.login == data.login_or_email) | (users.email == data.login_or_email)
        ).first()
        if not user or not verify_password(data.password, user.password):
            raise HTTPException(status_code=401, detail="Неверный логин или пароль")

        role = db.query(roles).filter(roles.id == user.role_id).first()
        return {
            "id": user.id,
            "login": user.login,
            "name": user.name,
            "email": user.email,
            "role_id": user.role_id,
            "role_title": role.title if role else "Студент"
        }


@app.get("/categories", tags=["Каталог"])
def get_categories():
    with SessionLocal() as db:
        return db.query(category).all()


@app.get("/courses", tags=["Каталог"])
def get_courses(
    search: Optional[str] = Query(None),
    category_id: Optional[int] = Query(None),
    complexity: Optional[int] = Query(None),
    sort_by: str = Query("id"),
    order: str = Query("asc")
):
    with SessionLocal() as db:
        q = db.query(catalog).filter(catalog.mod_status == 1)  
        if search:
            pat = f"%{search}%"
            q = q.filter((catalog.curs_name.ilike(pat)) | (catalog.curs_desc.ilike(pat)))
        if category_id is not None:
            q = q.filter(catalog.category_id == category_id)
        if complexity is not None:
            q = q.filter(catalog.curs_complexity == complexity)

        result = []
        for c in q.all():
            prof = db.query(users).filter(users.id == c.prof_id).first()
            cat = db.query(category).filter(category.id == c.category_id).first()
            pop = db.query(enrollments).filter(enrollments.curs_id == c.id).count()
            result.append({
                "id": c.id,
                "curs_name": c.curs_name,
                "curs_desc": c.curs_desc,
                "curs_image": c.curs_image,
                "curs_complexity": c.curs_complexity,
                "category_id": c.category_id,
                "category_title": cat.title if cat else "",
                "prof_id": c.prof_id,
                "prof_name": prof.name if prof else "",
                "rating": c.rating,
                "popularity": pop
            })

        reverse = (order.lower() == "desc")
        if sort_by == "title":
            result.sort(key=lambda x: x["curs_name"].lower(), reverse=reverse)
        elif sort_by == "popularity":
            result.sort(key=lambda x: x["popularity"], reverse=reverse)
        elif sort_by == "rating":
            result.sort(key=lambda x: x["rating"], reverse=reverse)
        else:
            result.sort(key=lambda x: x["id"], reverse=reverse)

        return result


@app.get("/courses/{curs_id}", tags=["Каталог"])
def get_course_details(curs_id: int, stud_id: Optional[int] = None):
    with SessionLocal() as db:
        c = db.query(catalog).filter(catalog.id == curs_id).first()
        if not c:
            raise HTTPException(status_code=404, detail="Курс не найден")

        prof = db.query(users).filter(users.id == c.prof_id).first()
        cat = db.query(category).filter(category.id == c.category_id).first()
        mods = db.query(modules).filter(modules.curs_id == c.id).order_by(modules.num).all()

        is_enrolled = False
        done_ids = set()
        if stud_id:
            is_enrolled = db.query(enrollments).filter(
                enrollments.stud_id == stud_id, enrollments.curs_id == curs_id
            ).first() is not None
            done_ids = {r[0] for r in db.query(progress.lesson_id).filter(progress.stud_id == stud_id).all()}

        program = []
        for m in mods:
            les_list = db.query(lessons).filter(lessons.module_id == m.id).order_by(lessons.num).all()
            lessons_out = []
            for l in les_list:
                txt = db.query(texts).filter(texts.lesson_id == l.id).first()
                lessons_out.append({
                    "id": l.id,
                    "num": l.num,
                    "title": l.title,
                    "time_minutes": l.time_minutes,
                    "content": txt.content if txt else "",
                    "is_completed": l.id in done_ids
                })
            program.append({
                "id": m.id,
                "num": m.num,
                "title": m.title,
                "lessons": lessons_out
            })

        revs = db.query(reviews).filter(reviews.curs_id == c.id, reviews.mod_status == 1).all()
        reviews_out = list()
        for r in revs:
            st = db.query(users).filter(users.id == r.stud_id).first()
            reviews_out.append({
                "id": r.id,
                "stud_name": st.name if st else "Студент",
                "mark": r.mark,
                "feedback_text": r.feedback_text,
                "date": r.date
            })

        return {
            "id": c.id,
            "curs_name": c.curs_name,
            "curs_desc": c.curs_desc,
            "curs_image": c.curs_image,
            "curs_complexity": c.curs_complexity,
            "category_title": cat.title if cat else "",
            "prof_name": prof.name if prof else "",
            "rating": c.rating,
            "is_enrolled": is_enrolled,
            "program": program,
            "reviews": reviews_out
        }


@app.post("/enrollments", tags=["Студент"])
def enroll_course(data: EnrollRequest):
    with SessionLocal() as db:
        user = db.query(users).filter(users.id == data.stud_id).first()
        if not user:
            raise HTTPException(status_code=401, detail="Нужна авторизация")

        exists = db.query(enrollments).filter(
            enrollments.stud_id == data.stud_id, enrollments.curs_id == data.curs_id
        ).first()
        if exists:
            raise HTTPException(status_code=400, detail="Вы уже записаны")

        total_lessons = (
            db.query(lessons)
            .join(modules, lessons.module_id == modules.id)
            .filter(modules.curs_id == data.curs_id)
            .count()
        )
        start_status = db.query(status).filter(status.title == "Не начат").first()

        enr = enrollments(
            stud_id=data.stud_id,
            curs_id=data.curs_id,
            status_id=start_status.id if start_status else 1,
            date=datetime.now(),
            complete_lessons=None,
            num_of_lessons=total_lessons,
            progress_lessons=0.0
        )
        db.add(enr)
        db.commit()
        return {"message": "Запись выполнена"}


@app.post("/progress/complete", tags=["Студент"])
def complete_lesson(data: CompleteLessonRequest):
    with SessionLocal() as db:
        lesson = db.query(lessons).filter(lessons.id == data.lesson_id).first()
        if not lesson:
            raise HTTPException(status_code=404, detail="Урок не найден")

        exists = db.query(progress).filter(
            progress.stud_id == data.stud_id, progress.lesson_id == data.lesson_id
        ).first()
        if not exists:
            db.add(progress(stud_id=data.stud_id, lesson_id=data.lesson_id, date=datetime.now()))
            db.commit()

        mod = db.query(modules).filter(modules.id == lesson.module_id).first()
        prog_info = update_enrollment_progress(db, data.stud_id, mod.curs_id)
        return {"message": "Урок пройден", "progress": prog_info}


@app.get("/student/{stud_id}/dashboard", tags=["Студент"])
def student_dashboard(stud_id: int):
    with SessionLocal() as db:
        enrolls = db.query(enrollments).filter(enrollments.stud_id == stud_id).all()
        my_courses = list()
        for e in enrolls:
            c = db.query(catalog).filter(catalog.id == e.curs_id).first()
            if c:
                my_courses.append({
                    "curs_id": c.id,
                    "curs_name": c.curs_name,
                    "curs_image": c.curs_image,
                    "enrolled_date": e.date,
                    "progress": update_enrollment_progress(db, stud_id, c.id)
                })

        my_reviews = db.query(reviews).filter(reviews.stud_id == stud_id).all()
        return {"courses": my_courses, "reviews": my_reviews}


@app.post("/reviews", tags=["Студент"])
def create_review(data: ReviewCreate):
    with SessionLocal() as db:
        rev = reviews(
            curs_id=data.curs_id,
            stud_id=data.stud_id,
            mark=data.mark,
            feedback_text=data.feedback_text,
            mod_status=0,
            date=datetime.now()
        )
        db.add(rev)
        db.commit()
        return {"message": "Отзыв отправлен"}


@app.get("/professor/{prof_id}/courses", tags=["Преподаватель"])
def professor_courses(prof_id: int):
    with SessionLocal() as db:
        result = list()
        for c in db.query(catalog).filter(catalog.prof_id == prof_id).all():
            students = list()
            for e in db.query(enrollments).filter(enrollments.curs_id == c.id).all():
                st = db.query(users).filter(users.id == e.stud_id).first()
                if st:
                    students.append({
                        "stud_id": st.id,
                        "name": st.name,
                        "email": st.email,
                        "progress_percent": e.progress_lessons
                    })
            result.append({
                "id": c.id,
                "curs_name": c.curs_name,
                "curs_desc": c.curs_desc,
                "rating": c.rating,
                "students": students
            })
        return result


@app.post("/courses", tags=["Преподаватель"])
def create_course(data: CourseCreate):
    with SessionLocal() as db:
        c = catalog(**data.model_dump(), rating=0.0, mod_status=0)
        db.add(c)
        db.commit()
        db.refresh(c)
        return c


@app.put("/courses/{curs_id}", tags=["Преподаватель"])
def update_course(curs_id: int, data: CourseCreate):
    with SessionLocal() as db:
        c = db.query(catalog).filter(catalog.id == curs_id).first()
        if not c:
            raise HTTPException(status_code=404, detail="Курс не найден")
        for k, v in data.model_dump().items():
            setattr(c, k, v)
        db.commit()
        return {"message": "Курс обновлён"}


@app.delete("/courses/{curs_id}", tags=["Преподаватель"])
def delete_course(curs_id: int):
    with SessionLocal() as db:
        c = db.query(catalog).filter(catalog.id == curs_id).first()
        if not c:
            raise HTTPException(status_code=404, detail="Курс не найден")
        db.delete(c)
        db.commit()
        return {"message": "Курс удалён"}


@app.post("/modules", tags=["Преподаватель"])
def create_module(data: ModuleCreate):
    with SessionLocal() as db:
        m = modules(**data.model_dump())
        db.add(m)
        db.commit()
        db.refresh(m)
        return m


@app.put("/modules/{mod_id}", tags=["Преподаватель"])
def update_module(mod_id: int, data: ModuleCreate):
    with SessionLocal() as db:
        m = db.query(modules).filter(modules.id == mod_id).first()
        if not m:
            raise HTTPException(status_code=404, detail="Модуль не найден")
        for k, v in data.model_dump().items():
            setattr(m, k, v)
        db.commit()
        return {"message": "Модуль обновлён"}


@app.delete("/modules/{mod_id}", tags=["Преподаватель"])
def delete_module(mod_id: int):
    with SessionLocal() as db:
        m = db.query(modules).filter(modules.id == mod_id).first()
        if not m:
            raise HTTPException(status_code=404, detail="Модуль не найден")
        db.delete(m)
        db.commit()
        return {"message": "Модуль удалён"}


@app.post("/lessons", tags=["Преподаватель"])
def create_lesson(data: LessonCreate):
    with SessionLocal() as db:
        l = lessons(
            module_id=data.module_id,
            title=data.title,
            num=data.num,
            time_minutes=data.time_minutes
        )
        db.add(l)
        db.commit()
        db.refresh(l)
        if data.content:
            db.add(texts(lesson_id=l.id, content=data.content))
            db.commit()
        return l


@app.put("/lessons/{lesson_id}", tags=["Преподаватель"])
def update_lesson(lesson_id: int, data: LessonCreate):
    with SessionLocal() as db:
        l = db.query(lessons).filter(lessons.id == lesson_id).first()
        if not l:
            raise HTTPException(status_code=404, detail="Урок не найден")
        l.module_id = data.module_id
        l.title = data.title
        l.num = data.num
        l.time_minutes = data.time_minutes
        txt = db.query(texts).filter(texts.lesson_id == lesson_id).first()
        if txt:
            txt.content = data.content
        elif data.content:
            db.add(texts(lesson_id=lesson_id, content=data.content))
        db.commit()
        return {"message": "Урок обновлён"}


@app.delete("/lessons/{lesson_id}", tags=["Преподаватель"])
def delete_lesson(lesson_id: int):
    with SessionLocal() as db:
        l = db.query(lessons).filter(lessons.id == lesson_id).first()
        if not l:
            raise HTTPException(status_code=404, detail="Урок не найден")
        db.delete(l)
        db.commit()
        return {"message": "Урок удалён"}


@app.get("/admin/users", tags=["Администратор"])
def admin_get_users(search: Optional[str] = None):
    with SessionLocal() as db:
        q = db.query(users)
        if search:
            pat = f"%{search}%"
            q = q.filter((users.login.ilike(pat)) | (users.name.ilike(pat)) | (users.email.ilike(pat)))
        return [
            {
                "id": u.id, "login": u.login, "name": u.name,
                "email": u.email, "role_id": u.role_id, "group_name": u.group_name
            }
            for u in q.all()
        ]


@app.patch("/admin/users/{user_id}/role", tags=["Администратор"])
def admin_change_role(user_id: int, data: RoleUpdate):
    with SessionLocal() as db:
        u = db.query(users).filter(users.id == user_id).first()
        if not u:
            raise HTTPException(status_code=404, detail="Пользователь не найден")
        u.role_id = data.role_id
        db.commit()
        return {"message": "Роль обновлена"}


@app.delete("/admin/users/{user_id}", tags=["Администратор"])
def admin_delete_user(user_id: int):
    with SessionLocal() as db:
        u = db.query(users).filter(users.id == user_id).first()
        if not u:
            raise HTTPException(status_code=404, detail="Пользователь не найден")
        db.delete(u)
        db.commit()
        return {"message": "Пользователь удалён"}


@app.post("/admin/categories", tags=["Администратор"])
def admin_create_category(data: CategoryCreate):
    with SessionLocal() as db:
        cat = category(**data.model_dump())
        db.add(cat)
        db.commit()
        db.refresh(cat)
        return cat


@app.delete("/admin/categories/{cat_id}", tags=["Администратор"])
def admin_delete_category(cat_id: int):
    with SessionLocal() as db:
        cat = db.query(category).filter(category.id == cat_id).first()
        if not cat:
            raise HTTPException(status_code=404, detail="Категория не найдена")
        db.delete(cat)
        db.commit()
        return {"message": "Категория удалена"}

@app.get("/admin/courses", tags=["Администратор"])
def admin_get_courses():
    with SessionLocal() as db:
        return db.query(catalog).all()

@app.patch("/admin/courses/{curs_id}/moderate", tags=["Администратор"])
def admin_moderate_course(curs_id: int, mod_status: int = Query(..., ge=0, le=2)):
    with SessionLocal() as db:
        c = db.query(catalog).filter(catalog.id == curs_id).first()
        if not c:
            raise HTTPException(status_code=404, detail="Курс не найден")
        c.mod_status = mod_status
        db.commit()
        return {"message": "Статус курса обновлён"}

@app.get("/admin/reviews", tags=["Администратор"])
def admin_get_reviews():
    with SessionLocal() as db:
        return db.query(reviews).all()


@app.patch("/admin/reviews/{review_id}/moderate", tags=["Администратор"])
def admin_moderate_review(review_id: int, mod_status: int = Query(..., ge=0, le=2)):
    with SessionLocal() as db:
        rev = db.query(reviews).filter(reviews.id == review_id).first()
        if not rev:
            raise HTTPException(status_code=404, detail="Отзыв не найден")
        rev.mod_status = mod_status
        db.commit()
        recalculate_course_rating(db, rev.curs_id)
        return {"message": "Статус обновлён"}
