using System;
using System.Collections.Generic;
using System.Linq;

namespace Curs_Bee
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            AppData.LoadData();
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginCreate());
        }
    }

    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; } = "";
        public string Name { get; set; } = "Нет имени";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string RoleName { get; set; } = "Студент";
        public DateTime Date { get; set; } = DateTime.Now;
        public string GroupName { get; set; } = "Нет группы";
        public string Interests { get; set; } = "Пока нет интересов";
        public string AvatarUrl { get; set; } = "";
        public bool IsAuthorized { get; set; } = false;
    }

    public class CourseCard
    {
        public int Id { get; set; }
        public string Title { get; set; } = "Название";
        public string Description { get; set; } = "Тут пока ничего нет";
        public string CoverUrl { get; set; } = "";
        public string CategoryTitle { get; set; } = "";
        public int Complexity { get; set; } = 1;
        public double Rating { get; set; } = 0.0;
        public string AuthorName { get; set; } = "";
        public string StatusTitle { get; set; } = "На модерации";
        public List<Module> Lessons { get; set; } = new List<Module>();
    }

    public class TeacherCourse
    {
        public int Id { get; set; }
        public int ProfId { get; set; }
        public string Title { get; set; } = "Название";
        public string CategoryTitle { get; set; } = "";
        public int Complexity { get; set; } = 1;
        public string CoverUrl { get; set; } = "";
        public int StudentsCount { get; set; } = 0;
    }

    public class StudentCourse
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string Title { get; set; } = "Название";
        public string CategoryTitle { get; set; } = "";
        public int Complexity { get; set; } = 1;
        public string CoverUrl { get; set; } = "";
        public double ProgressPercent { get; set; } = 0.0;
        public string StatusTitle { get; set; } = "Не начат";
    }

    public class Review
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string CourseTitle { get; set; } = "";
        public string StudentName { get; set; } = "";
        public int Mark { get; set; } = 0;
        public string Text { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Now;
        public string StatusTitle { get; set; } = "На модерации";
    }

    public class StudentProgress
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public string Name { get; set; } = "";
        public string AvatarUrl { get; set; } = "";
        public double ProgressPercent { get; set; } = 0.0;
    }

    public class Lesson
    {
        public int Id { get; set; }
        public int Num { get; set; }
        public string Title { get; set; } = "";
        public int TimeMinutes { get; set; }
        public string TextContent { get; set; } = "";
    }

    public class TextContent
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
    }

    public class ImageContent
    {
        public int Id { get; set; }
        public string Url { get; set; } = "";
    }

    public class Content
    {
        public int Id { get; set; }
        public List<TextContent> Texts { get; set; } = new List<TextContent>();
        public List<ImageContent> Images { get; set; } = new List<ImageContent>();
    }

    public class Module
    {
        public int Id { get; set; }
        public int Num { get; set; }
        public string Title { get; set; } = "";
        public List<Lesson> Lessons { get; set; } = new List<Lesson>();
    }

    public class NotificationItem
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = "";
        public string Text { get; set; } = "";
    }

    public static class AppData
    {
        public static List<User> Users = new List<User>();
        public static List<CourseCard> Catalog = new List<CourseCard>();
        public static List<TeacherCourse> TeacherCourses = new List<TeacherCourse>();
        public static List<StudentCourse> StudentCourses = new List<StudentCourse>();
        public static List<Review> Reviews = new List<Review>();
        public static List<StudentProgress> Students = new List<StudentProgress>();
        public static List<string> Categories = new List<string>();
        public static List<int> Levels = new List<int> { 1, 2, 3, 4, 5 };
        public static List<NotificationItem> Notifications = new List<NotificationItem>();

        public static List<(int StudentId, int LessonId)> CompletedLessons = new List<(int, int)>();

        public static User Guest { get; } = new User
        {
            Id = 0,
            Name = "Гость",
            Email = "",
            RoleName = "Гость",
            GroupName = "",
            Interests = "",
            AvatarUrl = "https://i.pinimg.com/736x/ab/5a/77/ab5a77432bc4ccf5b4cf13529f4594d1.jpg",
            IsAuthorized = false
        };

        public static User CurrentUser { get; set; } = Guest;

        public static bool IsAuthorized => CurrentUser != null && CurrentUser.IsAuthorized;

        public static void LoadData()
        {
            Users.Clear();
            Users.AddRange(new[]
            {
                new User
                {
                    Id = 1, Login = "prof1", Name = "Иван Преподавателей",
                    Email = "prof1@mail.ru", Password = "1234",
                    RoleName = "Преподаватель", GroupName = "IT",
                    Interests = "C#, SQL",
                    AvatarUrl = "https://i.pinimg.com/736x/ab/5a/77/ab5a77432bc4ccf5b4cf13529f4594d1.jpg"
                },
                new User
                {
                    Id = 2, Login = "stud1", Name = "Анна Студентова",
                    Email = "stud1@mail.ru", Password = "1234",
                    RoleName = "Студент", GroupName = "ПИ-21",
                    Interests = "Дизайн",
                    AvatarUrl = "https://i.pinimg.com/736x/ff/f1/c7/fff1c763c2b17d11187268cb7e542dec.jpg"
                },
                new User
                {
                    Id = 3, Login = "admin", Name = "Администратор",
                    Email = "admin@mail.ru", Password = "1234",
                    RoleName = "Администратор", GroupName = "",
                    Interests = "",
                    AvatarUrl = "https://i.pinimg.com/736x/ab/5a/77/ab5a77432bc4ccf5b4cf13529f4594d1.jpg"
                }
            });

            Categories.Clear();
            Categories.AddRange(new[] { "Программирование", "Дизайн", "Эксель" });

            Catalog.Clear();
            Catalog.AddRange(new[]
            {
                new CourseCard
                {
                    Id = 1, Title = "Основы C#", Description = "Базовый курс по C#",
                    CoverUrl = "https://i.pinimg.com/736x/11/d2/74/11d2745b0f6744462c6a401fae444b7b.jpg",
                    CategoryTitle = "Программирование", Complexity = 1,
                    Rating = 4.5, AuthorName = "Иван Преподавателей",
                    StatusTitle = "Одобрен",
                    Lessons = new List<Module>
                    {
                        new Module
                        {
                            Id = 1, Num = 1, Title = "Введение",
                            Lessons = new List<Lesson>
                            {
                                new Lesson
                                {
                                    Id = 101, Num = 1, Title = "Что такое C#", TimeMinutes = 10,
                                    TextContent = "C# - современный объектно-ориентированный язык программирования от Microsoft. Он используется для создания приложений Windows, игр (Unity), веб-сервисов и многого другого."
                                },
                                new Lesson
                                {
                                    Id = 102, Num = 2, Title = "Установка среды", TimeMinutes = 15,
                                    TextContent = "Для работы с C# установите Visual Studio. Скачайте Community-версию с официального сайта Microsoft и выберите рабочую нагрузку \"Разработка классических приложений .NET\"."
                                }
                            }
                        },
                        new Module
                        {
                            Id = 2, Num = 2, Title = "Основы синтаксиса",
                            Lessons = new List<Lesson>
                            {
                                new Lesson
                                {
                                    Id = 103, Num = 1, Title = "Переменные", TimeMinutes = 12,
                                    TextContent = "Переменная - это именованная область памяти для хранения данных. В C# переменные объявляются с указанием типа: int x = 10; string name = \"Иван\";"
                                },
                                new Lesson
                                {
                                    Id = 104, Num = 2, Title = "Условия", TimeMinutes = 14,
                                    TextContent = ""
                                }
                            }
                        }
                    }
                },
                new CourseCard
                {
                    Id = 2, Title = "Figma с нуля", Description = "Интерфейсы в Figma",
                    CoverUrl = "https://i.pinimg.com/736x/11/d2/74/11d2745b0f6744462c6a401fae444b7b.jpg",
                    CategoryTitle = "Дизайн", Complexity = 2,
                    Rating = 4.8, AuthorName = "Иван Преподавателей",
                    StatusTitle = "Одобрен",
                    Lessons = new List<Module>
                    {
                        new Module
                        {
                            Id = 3, Num = 1, Title = "Знакомство",
                            Lessons = new List<Lesson>
                            {
                                new Lesson
                                {
                                    Id = 201, Num = 1, Title = "Интерфейс", TimeMinutes = 8,
                                    TextContent = "Figma - облачный редактор интерфейсов. Слева расположены слои и страницы, в центре - холст, справа - свойства выбранного объекта."
                                },
                                new Lesson
                                {
                                    Id = 202, Num = 2, Title = "Фреймы", TimeMinutes = 12,
                                    TextContent = "Фрейм - это контейнер для элементов интерфейса. Создайте фрейм под размер экрана (например, 1440x1024) и размещайте внутри него компоненты."
                                }
                            }
                        }
                    }
                },
                new CourseCard
                {
                    Id = 3, Title = "Python для начинающих", Description = "Синтаксис и основы Python",
                    CoverUrl = "https://i.pinimg.com/736x/ab/5a/77/ab5a77432bc4ccf5b4cf13529f4594d1.jpg",
                    CategoryTitle = "Программирование", Complexity = 1,
                    Rating = 4.2, AuthorName = "Иван Преподавателей",
                    StatusTitle = "На модерации"
                },
                new CourseCard
                {
                    Id = 4, Title = "Excel: формулы и таблицы", Description = "Практика работы с таблицами",
                    CoverUrl = "https://i.pinimg.com/736x/ab/5a/77/ab5a77432bc4ccf5b4cf13529f4594d1.jpg",
                    CategoryTitle = "Эксель", Complexity = 2,
                    Rating = 4.0, AuthorName = "Иван Преподавателей",
                    StatusTitle = "На модерации"
                },
                new CourseCard
                {
                    Id = 5, Title = "SQL и базы данных", Description = "Запросы и проектирование",
                    CoverUrl = "https://i.pinimg.com/736x/11/d2/74/11d2745b0f6744462c6a401fae444b7b.jpg",
                    CategoryTitle = "Программирование", Complexity = 3,
                    Rating = 4.6, AuthorName = "Иван Преподавателей",
                    StatusTitle = "На модерации"
                },
                new CourseCard
                {
                    Id = 6, Title = "UX/UI дизайн", Description = "Проектирование интерфейсов",
                    CoverUrl = "https://i.pinimg.com/736x/ff/f1/c7/fff1c763c2b17d11187268cb7e542dec.jpg",
                    CategoryTitle = "Дизайн", Complexity = 2,
                    Rating = 4.7, AuthorName = "Иван Преподавателей",
                    StatusTitle = "Одобрен"
                }
            });

            TeacherCourses.Clear();
            TeacherCourses.AddRange(new[]
            {
                new TeacherCourse
                {
                    Id = 1, ProfId = 1,
                    Title = "Основы C#",
                    CategoryTitle = "Программирование",
                    Complexity = 1,
                    CoverUrl = "https://i.pinimg.com/736x/11/d2/74/11d2745b0f6744462c6a401fae444b7b.jpg",
                    StudentsCount = 4
                },
                new TeacherCourse
                {
                    Id = 2, ProfId = 1,
                    Title = "Figma с нуля",
                    CategoryTitle = "Дизайн",
                    Complexity = 2,
                    CoverUrl = "https://i.pinimg.com/736x/ab/5a/77/ab5a77432bc4ccf5b4cf13529f4594d1.jpg",
                    StudentsCount = 3
                },
                new TeacherCourse
                {
                    Id = 3, ProfId = 1,
                    Title = "Python для начинающих",
                    CategoryTitle = "Программирование",
                    Complexity = 1,
                    CoverUrl = "https://i.pinimg.com/736x/ab/5a/77/ab5a77432bc4ccf5b4cf13529f4594d1.jpg",
                    StudentsCount = 3
                },
                new TeacherCourse
                {
                    Id = 4, ProfId = 1,
                    Title = "SQL и базы данных",
                    CategoryTitle = "Программирование",
                    Complexity = 3,
                    CoverUrl = "https://i.pinimg.com/736x/11/d2/74/11d2745b0f6744462c6a401fae444b7b.jpg",
                    StudentsCount = 2
                },
                new TeacherCourse
                {
                    Id = 5, ProfId = 1,
                    Title = "Excel: формулы и таблицы",
                    CategoryTitle = "Эксель",
                    Complexity = 2,
                    CoverUrl = "https://i.pinimg.com/736x/ff/f1/c7/fff1c763c2b17d11187268cb7e542dec.jpg",
                    StudentsCount = 2
                }
            });

            StudentCourses.Clear();
            StudentCourses.AddRange(new[]
            {
                new StudentCourse
                {
                    Id = 1, StudentId = 2,
                    Title = "Основы C#",
                    CategoryTitle = "Программирование",
                    Complexity = 1,
                    CoverUrl = "https://i.pinimg.com/736x/11/d2/74/11d2745b0f6744462c6a401fae444b7b.jpg",
                    ProgressPercent = 50,
                    StatusTitle = "В процессе"
                },
                new StudentCourse
                {
                    Id = 2, StudentId = 2,
                    Title = "Figma с нуля",
                    CategoryTitle = "Дизайн",
                    Complexity = 2,
                    CoverUrl = "https://i.pinimg.com/736x/11/d2/74/11d2745b0f6744462c6a401fae444b7b.jpg",
                    ProgressPercent = 20,
                    StatusTitle = "В процессе"
                }
            });

            Reviews.Clear();
            Reviews.AddRange(new[]
            {
                new Review
                {
                    Id = 1, StudentId = 2,
                    CourseTitle = "Основы C#",
                    StudentName = "Анна Студентова",
                    Mark = 9,
                    Text = "Отличный курс, всё понятно и по делу. Особенно понравились примеры с кодом.",
                    Date = new DateTime(2025, 5, 1),
                    StatusTitle = "Одобрен"
                },
                new Review
                {
                    Id = 2, StudentId = 2,
                    CourseTitle = "Figma с нуля",
                    StudentName = "Анна Студентова",
                    Mark = 8,
                    Text = "Хорошо, но маловато практики. Хотелось бы больше заданий по прототипам.",
                    Date = new DateTime(2025, 5, 2),
                    StatusTitle = "На модерации"
                },
                new Review
                {
                    Id = 3, StudentId = 2,
                    CourseTitle = "Python для начинающих",
                    StudentName = "Анна Студентова",
                    Mark = 10,
                    Text = "Идеально для старта. Всё разложено по полочкам, много примеров.",
                    Date = new DateTime(2025, 5, 3),
                    StatusTitle = "На модерации"
                }
            });

            Students.Clear();
            Students.AddRange(new[]
            {
                new StudentProgress
                {
                    StudentId = 2, CourseId = 1, Name = "Анна Студентова",
                    AvatarUrl = "https://i.pinimg.com/736x/ff/f1/c7/fff1c763c2b17d11187268cb7e542dec.jpg",
                    ProgressPercent = 50
                },
                new StudentProgress
                {
                    StudentId = 3, CourseId = 1, Name = "Иван Иванов",
                    AvatarUrl = "https://i.pinimg.com/736x/ab/5a/77/ab5a77432bc4ccf5b4cf13529f4594d1.jpg",
                    ProgressPercent = 70
                },
                new StudentProgress
                {
                    StudentId = 2, CourseId = 2, Name = "Анна Студентова",
                    AvatarUrl = "https://i.pinimg.com/736x/ff/f1/c7/fff1c763c2b17d11187268cb7e542dec.jpg",
                    ProgressPercent = 20
                }
            });

            CompletedLessons.Clear();
            CurrentUser = Guest;
        }

        public static User Authenticate(string loginOrEmail, string password)
        {
            return Users.FirstOrDefault(u =>
                (u.Email == loginOrEmail || u.Login == loginOrEmail) &&
                u.Password == password);
        }

        public static void Login(User user)
        {
            if (user == null) return;
            user.IsAuthorized = true;
            CurrentUser = user;
        }

        public static void Logout()
        {
            if (CurrentUser != null)
                CurrentUser.IsAuthorized = false;
            CurrentUser = Guest;
        }

        public static List<CourseCard> GetCourses(
            string search = null,
            List<string> categories = null,
            List<int> complexities = null)
        {
            var q = Catalog.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(c => c.Title.Contains(search, StringComparison.OrdinalIgnoreCase));

            if (categories != null && categories.Count > 0)
                q = q.Where(c => categories.Contains(c.CategoryTitle));

            if (complexities != null && complexities.Count > 0)
                q = q.Where(c => complexities.Contains(c.Complexity));

            return q.ToList();
        }

        public static CourseCard GetCourseById(int id)
        {
            return Catalog.FirstOrDefault(c => c.Id == id);
        }

        public static List<NotificationItem> GetNotificationsForCurrentUser()
        {
            var result = new List<NotificationItem>();

            if (!IsAuthorized || CurrentUser == null)
                return result;

            foreach (var sc in StudentCourses.Where(c => c.StudentId == CurrentUser.Id))
            {
                var card = Catalog.FirstOrDefault(c => c.Id == sc.Id);
                if (card == null) continue;

                int totalLessons = card.Lessons.Sum(m => m.Lessons.Count);
                if (totalLessons == 0) continue;

                if (sc.ProgressPercent < 100)
                {
                    result.Add(new NotificationItem
                    {
                        Id = sc.Id,
                        CourseId = sc.Id,
                        CourseTitle = sc.Title,
                        Text = $"Обновление в {sc.Title}"
                    });
                }
            }

            return result;
        }

        public static List<StudentCourse> GetMyCourses()
        {
            if (CurrentUser == null) return new List<StudentCourse>();
            return StudentCourses.Where(c => c.StudentId == CurrentUser.Id).ToList();
        }

        public static List<Review> GetMyReviews()
        {
            if (CurrentUser == null) return new List<Review>();
            return Reviews.Where(r => r.StudentId == CurrentUser.Id).ToList();
        }

        public static List<TeacherCourse> GetMyTeacherCourses()
        {
            if (CurrentUser == null) return new List<TeacherCourse>();
            return TeacherCourses.Where(c => c.ProfId == CurrentUser.Id).ToList();
        }

        public static List<StudentProgress> GetMyStudents()
        {
            if (CurrentUser == null) return new List<StudentProgress>();
            return Students.ToList();
        }

        public static List<StudentProgress> GetStudentsByCourse(int courseId)
        {
            return Students.Where(s => s.CourseId == courseId).ToList();
        }

        public static List<CourseCard> GetPendingCourses()
        {
            return Catalog.Where(c => c.StatusTitle == "На модерации").ToList();
        }

        public static List<Review> GetPendingReviews()
        {
            return Reviews.Where(r => r.StatusTitle == "На модерации").ToList();
        }

        public static List<Review> GetApprovedReviewsForCourse(string courseTitle)
        {
            return Reviews.Where(r => r.CourseTitle == courseTitle && r.StatusTitle == "Одобрен").ToList();
        }

        public static bool IsLessonCompleted(int studentId, int lessonId)
        {
            return CompletedLessons.Any(x => x.StudentId == studentId && x.LessonId == lessonId);
        }

        public static void MarkLessonCompleted(int studentId, int lessonId)
        {
            if (!IsLessonCompleted(studentId, lessonId))
                CompletedLessons.Add((studentId, lessonId));
        }
    }
}