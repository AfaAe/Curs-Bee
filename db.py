from  sqlalchemy import *
from sqlalchemy.orm import *
import csv
from datetime import datetime

engine = create_engine("sqlite:///data.db", echo = True)

class Base(DeclarativeBase): pass

class roles(Base):
    __tablename__ = "roles"
    id = Column(Integer, primary_key=True,index=True,autoincrement=True)
    title = Column(Text,nullable=False)

class users(Base):
    __tablename__ = "users"
    id = Column(Integer, primary_key=True,index=True,autoincrement=True)
    login = Column(Text,nullable=False, unique=True)
    name = Column(Text,nullable=False)
    email = Column(Text,nullable=False, unique=True)
    password = Column(Text,nullable=False)
    role_id = Column(Integer, ForeignKey("roles.id"), nullable=False)
    date = Column(DateTime,nullable=False)
    group_name = Column(Text,nullable=False)
    interests = Column(Text,nullable=True)

class category(Base):
    __tablename__ = "category"
    id = Column(Integer, primary_key=True,index=True,autoincrement=True)
    title = Column(Text,nullable=False)
    category_desc = Column(Text,nullable=False)

class catalog(Base):
    __tablename__ = "catalog"
    id = Column(Integer, primary_key=True,index=True,autoincrement=True)
    prof_id = Column(Integer, ForeignKey("users.id"), nullable=False)
    curs_name = Column(Text,nullable=False)
    category_id = Column(Integer, ForeignKey("category.id"), nullable=False)
    curs_complexity = Column(Integer,nullable=False)
    curs_desc = Column(Text,nullable=False, default="Тут пока ничего нет")
    curs_image = Column(Text,nullable=False)
    rating = Column(Float,nullable=False, default=0.0)

class modules(Base):
    __tablename__ = "modules"
    id = Column(Integer, primary_key=True,index=True,autoincrement=True)
    curs_id = Column(Integer, ForeignKey("catalog.id"), nullable=False)
    title = Column(Text,nullable=False)
    num = Column(Integer,nullable=False)

class lessons(Base):
    __tablename__ = "lessons"
    id = Column(Integer, primary_key=True,index=True,autoincrement=True)
    module_id = Column(Integer, ForeignKey("modules.id"), nullable=False)
    title = Column(Text,nullable=False)
    num = Column(Integer,nullable=False)
    time_minutes = Column(Integer,nullable=False)

class texts(Base):
    __tablename__ = "texts"
    id = Column(Integer, primary_key=True,index=True,autoincrement=True)
    lesson_id = Column(Integer, ForeignKey("lessons.id"), nullable=False)
    content = Column(Text,nullable=False)

class images(Base):
    __tablename__ = "images"
    id = Column(Integer, primary_key=True,index=True,autoincrement=True)
    lesson_id = Column(Integer, ForeignKey("lessons.id"), nullable=False)
    image_url = Column(Text,nullable=True)
    image_size = Column(Text,nullable=True)

class reviews(Base):
    __tablename__ = "reviews"
    id = Column(Integer, primary_key=True,index=True,autoincrement=True)
    curs_id = Column(Integer, ForeignKey("catalog.id"), nullable=False)
    prof_id = Column(Integer, ForeignKey("users.id"), nullable=False)
    stud_id = Column(Integer, ForeignKey("users.id"), nullable=False)
    mark = Column(Integer,nullable=False, default=0)
    feedback_text = Column(Text,nullable=True)
    mod_status = Column(Integer,nullable=False)
    date = Column(DateTime,nullable=False)

class status(Base):
    __tablename__ = "status"
    id = Column(Integer, primary_key=True,index=True,autoincrement=True)
    title = Column(Text,nullable=False)

class enrollments(Base):
    __tablename__ = "enrollments"
    id = Column(Integer, primary_key=True,index=True,autoincrement=True)
    stud_id = Column(Integer, ForeignKey("users.id"), nullable=False)
    curs_id = Column(Integer, ForeignKey("catalog.id"), nullable=False)
    status_id = Column(Integer, ForeignKey("status.id"), nullable=False)
    date = Column(DateTime,nullable=False)
    complete_lessons = Column(Text,nullable=True)
    num_of_lessons = Column(Integer,nullable=False)
    progress_lessons = Column(Float,nullable=False)



class progress(Base):
    __tablename__ = "progress"
    id = Column(Integer, primary_key=True,index=True,autoincrement=True)
    stud_id = Column(Integer, ForeignKey("users.id"), nullable=False)
    lesson_id = Column(Integer, ForeignKey("lessons.id"), nullable=False)
    date = Column(DateTime,nullable=False)


Base.metadata.create_all(engine)

def parse_date(s):
    s = s.strip()
    for fmt in ("%Y-%m-%d %H:%M:%S", "%Y-%m-%d", "%d.%m.%Y"):
        try:
            return datetime.strptime(s, fmt)
        except ValueError:
            pass
    raise ValueError(f"Не правильная дата: {s!r}")

def read_csv(path, date_fields=(), int_fields=(), float_fields=(), defaults=None, rename=None):
    rename = rename or {}
    defaults = defaults or {}
    rows = []
    with open(path, encoding="utf-8-sig", newline="") as f:
        reader = csv.DictReader(f, delimiter=";")
        for r in reader:
            if not any((v or "").strip() for v in r.values()):
                continue
            row = {}
            for k, v in r.items():
                if k is None:
                    continue
                k = k.strip()
                k = rename.get(k, k)
                v = (v or "").strip()
                if v == "":
                    row[k] = defaults.get(k, None)
                elif k in date_fields:
                    row[k] = parse_date(v)
                elif k in int_fields:
                    row[k] = int(v)
                elif k in float_fields:
                    row[k] = float(v)
                else:
                    row[k] = v
            rows.append(row)
    return rows

def insert_rows(model, rows, label=""):
    if not rows:
        print(f"{label}: 0 строк")
        return
    with engine.begin() as conn:
        conn.execute(insert(model), rows)
    print(f"{label}: загружено {len(rows)} строк")

roles_rows = read_csv("data/roles.csv", defaults={"title": ""})
insert_rows(roles, roles_rows, "roles.csv")
status_rows = read_csv("data/status.csv", defaults={"title": ""})
insert_rows(status, status_rows, "status.csv")
category_rows = read_csv("data/category.csv", defaults={"title": "", "category_desc": ""})
insert_rows(category, category_rows, "category.csv")


users_rows = read_csv("data/users.csv", date_fields=("date",),
                      defaults={"group_name": "", "interests": None})
insert_rows(users, users_rows, "users.csv")


catalog_rows = read_csv("data/catalog.csv", rename={"curs_id": "id"},
                        int_fields=("id", "prof_id", "category_id", "curs_complexity"),
                        float_fields=("rating",),
                        defaults={"rating": 0.0, "curs_complexity": 1,
                                  "curs_desc": "", "curs_image": ""})
for c in catalog_rows:
    c["rating"] = 0.0
insert_rows(catalog, catalog_rows, "catalog.csv")

modules_rows = read_csv("data/modules.csv", rename={"module_id": "id"},
                        int_fields=("id", "curs_id", "num"),
                        defaults={"num": 0})
insert_rows(modules, modules_rows, "modules.csv")
lessons_rows = read_csv("data/lessons.csv", rename={"lesson_id": "id"},
                        int_fields=("id", "module_id", "num", "time_minutes"),
                        defaults={"num": 0, "time_minutes": 0})
insert_rows(lessons, lessons_rows, "lessons.csv")
texts_rows = read_csv("data/texts.csv", int_fields=("lesson_id",),
                      defaults={"content": ""})
insert_rows(texts, texts_rows, "texts.csv")

images_rows = read_csv("data/images.csv", int_fields=("lesson_id",),
                       defaults={"image_url": None, "image_size": None})
insert_rows(images, images_rows, "images.csv")

reviews_rows = read_csv("data/reviews.csv", date_fields=("date",),
                        int_fields=("curs_id", "stud_id", "mark", "mod_status"),
                        defaults={"mark": 0, "mod_status": 0, "feedback_text": None})

print("catalog_rows:", catalog_rows)

prof_by_curs = {c["id"]: c["prof_id"] for c in catalog_rows}
for r in reviews_rows:
    r["prof_id"] = prof_by_curs[r["curs_id"]]
insert_rows(reviews, reviews_rows, "reviews.csv")

progress_rows = read_csv("data/progress.csv", date_fields=("date",),
                         int_fields=("stud_id", "lesson_id"))
insert_rows(progress, progress_rows, "progress.csv")

enrollments_rows = read_csv("data/enrollments.csv", date_fields=("date",),
                            int_fields=("stud_id", "curs_id", "status_id"))

module_info = {m["id"]: (m["curs_id"], m["num"]) for m in modules_rows}
lessons_by_curs = {}
for l in lessons_rows:
    curs_id, module_num = module_info[l["module_id"]]
    lessons_by_curs.setdefault(curs_id, []).append((l["id"], module_num, l["num"]))

progress_date = {(p["stud_id"], p["lesson_id"]): p["date"] for p in progress_rows}

for e in enrollments_rows:
    course_lessons = lessons_by_curs.get(e["curs_id"], [])
    total = len(course_lessons)
    done_parts = []
    for lesson_id, module_num, lesson_num in course_lessons:
        d = progress_date.get((e["stud_id"], lesson_id))
        if d is not None and d <= e["date"]:
            done_parts.append(f"{module_num}.{lesson_num}")
    e["complete_lessons"] = ";".join(done_parts) if done_parts else None
    e["num_of_lessons"] = total
    e["progress_lessons"] = round(len(done_parts) / total * 100, 2) if total else 0.0

insert_rows(enrollments, enrollments_rows, "enrollments.csv")
rating_by_curs = {}
for r in reviews_rows:
    if r["mod_status"] == 1:
        rating_by_curs.setdefault(r["curs_id"], []).append(r["mark"])

with engine.begin() as conn:
    for curs_id, marks in rating_by_curs.items():
        avg = sum(marks) / len(marks)
        conn.execute(update(catalog).where(catalog.id == curs_id).values(rating=avg))
print("Готово")