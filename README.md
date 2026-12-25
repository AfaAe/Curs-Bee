🐝 Curs Bee

Учебная платформа для онлайн-курсов: преподаватели публикуют курсы, студенты записываются и проходят уроки. Python + SQLAlchemy.

🔗 Репозиторий: https://github.com/AfaAe/Curs-Bee

---

✨ Функциональность

· Гость — каталог курсов (поиск, сортировка, фильтрация), просмотр страниц курсов.
· Студент — запись на курсы, прохождение уроков, прогресс, отзывы, личный кабинет.
· Преподаватель — создание/редактирование/удаление своих курсов и уроков, список студентов.
· Администратор — CRUD курсов, уроков, категорий, пользователей; модерация отзывов; админ-панель.

---

🛠️ Технологии

· Python 3.11+
· Windows Forms (.NET 8) 
· SQLAlchemy

---

🚀 Запуск

```powershell
git clone -b backend https://github.com/AfaAe/Curs-Bee.git
cd Curs-Bee

python -m venv .venv
.\.venv\Scripts\Activate.ps1

pip install -r requirements.txt

uvicorn main:app --reload
```

Затем запустить CursBee.exe.

macOS / Linux:

```bash
git clone -b backend https://github.com/AfaAe/Curs-Bee.git
cd Curs-Bee

python3 -m venv .venv
source .venv/bin/activate

pip install -r requirements.txt

uvicorn main:app --reload
```

Если PowerShell блокирует активацию:

```powershell
Set-ExecutionPolicy -Scope CurrentUser -ExecutionPolicy RemoteSigned
```

Выход из venv:

```bash
deactivate
```

---
