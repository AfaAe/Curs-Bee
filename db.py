from sqlalchemy import *
from sqlalchemy.orm import *
import csv
from datetime import datetime
import re
import sys
import os


def _base_dir() -> str:
    if getattr(sys, "frozen", False):
        return os.path.dirname(sys.executable)
    return os.path.dirname(os.path.abspath(__file__))


BASE_DIR = _base_dir()
engine = create_engine(f"sqlite:///{os.path.join(BASE_DIR, 'data.db')}")


@event.listens_for(engine, "connect")
def set_sqlite_pragma(dbapi_connection, connection_record):
    cursor = dbapi_connection.cursor()
    cursor.execute("PRAGMA foreign_keys=ON;")
    cursor.close()


class Base(DeclarativeBase): pass


class roles(Base):
    __tablename__ = "roles"
    id = Column(Integer, primary_key=True, index=True, autoincrement=True)
    title = Column(Text, nullable=False)


class users(Base):
    __tablename__ = "users"
    id = Column(Integer, primary_key=True, index=True, autoincrement=True)
    login = Column(Text, nullable=False, unique=True)
    name = Column(Text, nullable=False)
    email = Column(Text, nullable=False, unique=True)
    password = Column(Text, nullable=False)
    role_id = Column(Integer, ForeignKey("roles.id"), nullable=False)
    date = Column(DateTime, nullable=False)
    group_name = Column(Text, nullable=False)
    interests = Column(Text, nullable=True)


class category(Base):
    __tablename__ = "category"
    id = Column(Integer, primary_key=True, index=True, autoincrement=True)
    title = Column(Text, nullable=False)
    category_desc = Column(Text, nullable=False)


class catalog(Base):
    __tablename__ = "catalog"
    id = Column(Integer, primary_key=True, index=True, autoincrement=True)
    prof_id = Column(Integer, ForeignKey("users.id"), nullable=False)
    curs_name = Column(Text, nullable=False)
    category_id = Column(Integer, ForeignKey("category.id"), nullable=False)
    curs_complexity = Column(Integer, nullable=False)
    curs_desc = Column(Text, nullable=False, default="Тут пока ничего нет")
    curs_image = Column(Text, nullable=False)
    rating = Column(Float, nullable=False, default=0.0)


class modules(Base):
    __tablename__ = "modules"
    id = Column(Integer, primary_key=True, index=True, autoincrement=True)
    curs_id = Column(Integer, ForeignKey("catalog.id"), nullable=False)
    title = Column(Text, nullable=False)
    num = Column(Integer, nullable=False)


class lessons(Base):
    __tablename__ = "lessons"
    id = Column(Integer, primary_key=True, index=True, autoincrement=True)
    module_id = Column(Integer, ForeignKey("modules.id"), nullable=False)
    title = Column(Text, nullable=False)
    num = Column(Integer, nullable=False)
    time_minutes = Column(Integer, nullable=False)


class texts(Base):
    __tablename__ = "texts"
    id = Column(Integer, primary_key=True, index=True, autoincrement=True)
    lesson_id = Column(Integer, ForeignKey("lessons.id"), nullable=False)
    content = Column(Text, nullable=False)


class images(Base):
    __tablename__ = "images"
    id = Column(Integer, primary_key=True, index=True, autoincrement=True)
    lesson_id = Column(Integer, ForeignKey("lessons.id"), nullable=False)
    image_url = Column(Text, nullable=True)
    image_size = Column(Text, nullable=True)


class reviews(Base):
    __tablename__ = "reviews"
    id = Column(Integer, primary_key=True, index=True, autoincrement=True)
    curs_id = Column(Integer, ForeignKey("catalog.id"), nullable=False)
    stud_id = Column(Integer, ForeignKey("users.id"), nullable=False)
    mark = Column(Integer, nullable=False, default=0)
    feedback_text = Column(Text, nullable=True)
    mod_status = Column(Integer, nullable=False)
    date = Column(DateTime, nullable=False)


class status(Base):
    __tablename__ = "status"
    id = Column(Integer, primary_key=True, index=True, autoincrement=True)
    title = Column(Text, nullable=False)


class enrollments(Base):
    __tablename__ = "enrollments"
    id = Column(Integer, primary_key=True, index=True, autoincrement=True)
    stud_id = Column(Integer, ForeignKey("users.id"), nullable=False)
    curs_id = Column(Integer, ForeignKey("catalog.id"), nullable=False)
    status_id = Column(Integer, ForeignKey("status.id"), nullable=False)
    date = Column(DateTime, nullable=False)
    complete_lessons = Column(Text, nullable=True)
    num_of_lessons = Column(Integer, nullable=False)
    progress_lessons = Column(Float, nullable=False)


class progress(Base):
    __tablename__ = "progress"
    id = Column(Integer, primary_key=True, index=True, autoincrement=True)
    stud_id = Column(Integer, ForeignKey("users.id"), nullable=False)
    lesson_id = Column(Integer, ForeignKey("lessons.id"), nullable=False)
    date = Column(DateTime, nullable=False)


Base.metadata.create_all(engine)


def read_csv(path):
    rows = []
    full = os.path.join(BASE_DIR, "data", path)
    with open(full, encoding="utf-8-sig", newline="") as f:
        reader = csv.DictReader(f, delimiter=";")
        for r in reader:
            if not any((v or "").strip() for v in r.values()):
                continue
            rows.append({(k or "").strip(): (v or "").strip() for k, v in r.items()})
    return rows


def parse_date(s):
    s = s.strip()
    for fmt in ("%d.%m.%Y %H:%M", "%d.%m.%Y", "%Y-%m-%d %H:%M:%S", "%Y-%m-%d"):
        try:
            return datetime.strptime(s, fmt)
        except ValueError:
            pass
    raise ValueError(f"Не правильная дата: {s!r}")


def login_from(s):
    return s.split("(")[0].strip()


COMPLEXITY = {
    "Начальный": 1,
    "Нормальный": 2,
    "Средний": 2,
    "Сложный": 4,
    "Продвинутый": 4,
}
MOD_STATUS = {"Одобрен": 1, "На модерации": 0, "Отклонён": 2}
ROLE_MAP = {
    "авторизованный студент": "Студент",
    "преподаватель": "Преподаватель",
    "администратор": "Администратор",
}


def load_data():
    with engine.begin() as conn:
        conn.execute(insert(status), [
            {"title": "Не начат"},
            {"title": "В процессе"},
            {"title": "Завершён"},
        ])
        conn.execute(insert(roles), [
            {"title": "Студент"},
            {"title": "Преподаватель"},
            {"title": "Администратор"},
        ])

    users_rows = read_csv("Courses_Users_import.csv")
    user_by_login = {}
    with engine.begin() as conn:
        for r in users_rows:
            login = r["Логин"].strip()
            if not login:
                continue
            role_title = ROLE_MAP.get(r["Роль"].strip(), "Студент")
            role_id = conn.execute(select(roles.id).where(roles.title == role_title)).scalar_one()
            row = {
                "login": login,
                "name": r["ФИО"].strip(),
                "email": r["Email"].strip(),
                "password": r["Пароль (хэш)"].strip(),
                "role_id": role_id,
                "date": parse_date(r["Дата регистрации"]),
                "group_name": r["Специализация/Учебная группа"].strip(),
                "interests": r["Интересы/Навыки (через ;)"].strip() or None,
            }
            res = conn.execute(insert(users).values(**row).returning(users.id))
            user_by_login[login] = res.scalar_one()

    print(f"users: {len(user_by_login)}")

    catalog_rows = read_csv("Courses_Catalog_import.csv")
    category_by_title = {}
    with engine.begin() as conn:
        for r in catalog_rows:
            title = r["Категория"].strip()
            if title and title not in category_by_title:
                res = conn.execute(insert(category).values(
                    title=title, category_desc=r["Описание категории"].strip()
                ).returning(category.id))
                category_by_title[title] = res.scalar_one()

    print(f"category: {len(category_by_title)}")

    catalog_by_name = {}
    module_by_key = {}
    lesson_by_key = {}

    with engine.begin() as conn:
        for r in catalog_rows:
            curs_name = r["Название курса"].strip()
            if curs_name in catalog_by_name:
                curs_id = catalog_by_name[curs_name]
            else:
                prof_login = login_from(r["Преподаватель (логин / ФИО)"])
                prof_id = user_by_login[prof_login]
                cat_id = category_by_title[r["Категория"].strip()]
                res = conn.execute(insert(catalog).values(
                    prof_id=prof_id,
                    curs_name=curs_name,
                    category_id=cat_id,
                    curs_complexity=COMPLEXITY.get(r["Уровень сложности"].strip(), 1),
                    curs_desc=r["Описание курса"].strip() or "Тут пока ничего нет",
                    curs_image=r["Ссылка на обложку"].strip() or "",
                    rating=0.0,
                ).returning(catalog.id))
                curs_id = res.scalar_one()
                catalog_by_name[curs_name] = curs_id

            mod_str = r["Модуль (№ и название)"].strip()
            m = re.match(r"Модуль\s+(\d+)\s*:\s*(.+)", mod_str)
            if not m:
                continue
            mod_num = int(m.group(1))
            mod_title = m.group(2).strip()
            key = (curs_id, mod_num)
            if key not in module_by_key:
                res = conn.execute(insert(modules).values(
                    curs_id=curs_id, title=mod_title, num=mod_num
                ).returning(modules.id))
                module_by_key[key] = res.scalar_one()
            module_id = module_by_key[key]

            lessons_str = r["Уроки модуля (№: название-длительность мин)"].strip()
            for part in lessons_str.split(";"):
                part = part.strip()
                if not part:
                    continue
                m2 = re.match(r"(\d+)\.(\d+)\s*:?\s*(.+?)\s*-\s*(\d+)\s*$", part)
                if not m2:
                    continue
                lesson_num = int(m2.group(2))
                lesson_title = m2.group(3).strip()
                time_min = int(m2.group(4))
                lkey = (module_id, lesson_num)
                if lkey not in lesson_by_key:
                    res = conn.execute(insert(lessons).values(
                        module_id=module_id, title=lesson_title,
                        num=lesson_num, time_minutes=time_min
                    ).returning(lessons.id))
                    lesson_by_key[lkey] = res.scalar_one()

    print(f"catalog: {len(catalog_by_name)}, modules: {len(module_by_key)}, lessons: {len(lesson_by_key)}")

    enr_rows = read_csv("Courses_Enrollments_Progress_import.csv")
    status_by_title = {}
    with engine.begin() as conn:
        for s in conn.execute(select(status.id, status.title)).all():
            status_by_title[s.title] = s.id

    module_id_info = {}
    for (curs_id, mod_num), mid in module_by_key.items():
        module_id_info[mid] = (curs_id, mod_num)

    lessons_by_curs = {}
    for (mid, les_num), lid in lesson_by_key.items():
        curs_id, mod_num = module_id_info[mid]
        lessons_by_curs.setdefault(curs_id, []).append((lid, mod_num, les_num))

    raw_enr = []
    for r in enr_rows:
        login = login_from(r["Студент (логин / ФИО)"])
        if not login or login not in user_by_login:
            continue
        stud_id = user_by_login[login]
        curs_name = r["Курс"].strip()
        if curs_name not in catalog_by_name:
            continue
        curs_id = catalog_by_name[curs_name]
        status_id = status_by_title[r["Статус обучения"].strip()]
        enr_date = parse_date(r["Дата записи"])
        raw_enr.append({
            "stud_id": stud_id,
            "curs_id": curs_id,
            "status_id": status_id,
            "date": enr_date,
            "complete_raw": r["Пройденные уроки (номера через ;)"].strip(),
        })

    progress_date = {}
    for raw in raw_enr:
        complete_raw = raw["complete_raw"]
        if not complete_raw:
            continue
        for token in complete_raw.split(";"):
            token = token.strip()
            if not token:
                continue
            mm = re.match(r"(\d+)\.(\d+)", token)
            if not mm:
                continue
            mod_num, les_num = int(mm.group(1)), int(mm.group(2))
            mid = module_by_key.get((raw["curs_id"], mod_num))
            if mid is None:
                continue
            lid = lesson_by_key.get((mid, les_num))
            if lid is None:
                continue
            key = (raw["stud_id"], lid)
            if key not in progress_date:
                progress_date[key] = raw["date"]

    with engine.begin() as conn:
        for (stud_id, lid), d in progress_date.items():
            conn.execute(insert(progress).values(
                stud_id=stud_id, lesson_id=lid, date=d
            ))

    with engine.begin() as conn:
        for raw in raw_enr:
            course_lessons = lessons_by_curs.get(raw["curs_id"], [])
            total = len(course_lessons)
            done_parts = []
            for lid, mod_num, les_num in course_lessons:
                d = progress_date.get((raw["stud_id"], lid))
                if d is not None:
                    done_parts.append(f"{mod_num}.{les_num}")
            complete_str = ";".join(done_parts) if done_parts else None
            progress_val = round(len(done_parts) / total * 100, 2) if total else 0.0

            conn.execute(insert(enrollments).values(
                stud_id=raw["stud_id"],
                curs_id=raw["curs_id"],
                status_id=raw["status_id"],
                date=raw["date"],
                complete_lessons=complete_str,
                num_of_lessons=total,
                progress_lessons=progress_val,
            ))

    print(f"enrollments: {len(raw_enr)}, progress: {len(progress_date)}")

    rev_rows = read_csv("Courses_Reviews_import.csv")

    with engine.begin() as conn:
        for r in rev_rows:
            login = r["Автор отзыва(логин)"].strip()
            if not login or login not in user_by_login:
                continue
            stud_id = user_by_login[login]

            curs_name = r["Курс"].strip()
            if curs_name not in catalog_by_name:
                continue
            curs_id = catalog_by_name[curs_name]

            conn.execute(insert(reviews).values(
                curs_id=curs_id,
                stud_id=stud_id,
                mark=int(r["Оценка(1-5)"] or 0),
                feedback_text=r["Текст отзыва"].strip() or None,
                mod_status=MOD_STATUS.get(r["Статус модерации"].strip(), 0),
                date=parse_date(r["Дата отзыва"]),
            ))

    print("reviews загружены")

    with engine.begin() as conn:
        for curs_id in catalog_by_name.values():
            marks = [m for (m,) in conn.execute(
                select(reviews.mark).where(reviews.curs_id == curs_id, reviews.mod_status == 1)
            ).all()]
            avg = sum(marks) / len(marks) if marks else 0.0
            conn.execute(update(catalog).where(catalog.id == curs_id).values(rating=avg))

    print("Готово")


if __name__ == "__main__":
    load_data()