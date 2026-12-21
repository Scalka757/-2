using System.Globalization;
using System.Text;
using Lab7Site.Models;

namespace Lab7Site.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext db)
    {
        db.Database.EnsureCreated();

        if (db.Categories.Any() || db.Posts.Any())
        {
            return;
        }

        var aspnet = new Category { Name = "ASP.NET Core", Description = "Веб-разработка на платформе .NET" };
        var csharp = new Category { Name = "Язык C#", Description = "Возможности языка и стандартная библиотека" };
        var efcore = new Category { Name = "Entity Framework Core", Description = "Работа с базами данных через EF Core" };
        var tools = new Category { Name = "Инструменты", Description = "Среда разработки, Git, отладка" };

        db.Categories.AddRange(aspnet, csharp, efcore, tools);
        db.SaveChanges();

        var now = DateTime.UtcNow;

        var posts = new List<Post>
        {
            new()
            {
                Title = "Как устроено приложение ASP.NET Core MVC",
                Summary = "Разбираем модель-представление-контроллер на примере простого сайта: маршрутизация, контроллеры, Razor-представления.",
                Content = "ASP.NET Core MVC разделяет приложение на три части. Модель описывает данные, представление отвечает за вывод, а контроллер принимает запрос и выбирает, что показать.\n\nЗапрос приходит по маршруту вида {controller}/{action}/{id}. Контроллер находит нужные данные через сервисы и возвращает View с моделью. Представление Razor превращает эту модель в HTML.\n\nТакое разделение упрощает поддержку: разметку можно менять, не трогая логику, а логику — не ломая разметку.",
                Author = "Редакция",
                CategoryId = aspnet.Id,
                CreatedAt = now.AddDays(-12),
                Views = 342
            },
            new()
            {
                Title = "Что нового в C#: краткий обзор возможностей",
                Summary = "Записи, сопоставление с образцом, nullable-ссылки и другие возможности современного C#.",
                Content = "Современный C# далеко ушёл от ранних версий. Записи (record) позволяют кратко описывать неизменяемые типы данных, а сопоставление с образцом (pattern matching) делает разбор условий нагляднее.\n\nСсылочные типы, допускающие null, помогают компилятору ловить ошибки ещё до запуска программы. Интерполяция строк и выражения switch упрощают повседневный код.\n\nГлавное — применять возможности языка там, где они действительно делают код понятнее.",
                Author = "Редакция",
                CategoryId = csharp.Id,
                CreatedAt = now.AddDays(-9),
                Views = 511
            },
            new()
            {
                Title = "EF Core: первый DbContext и миграции",
                Summary = "Создаём контекст базы данных, описываем сущности и переходим к работе с данными.",
                Content = "Entity Framework Core — это ORM для .NET. Вы описываете классы-сущности и контекст, унаследованный от DbContext, а EF Core берёт на себя работу с базой данных.\n\nСвойства-наборы DbSet<T> соответствуют таблицам. Связи между сущностями настраиваются в методе OnModelCreating.\n\nДля учебного проекта удобно использовать SQLite: база хранится в одном файле и не требует отдельного сервера.",
                Author = "Редакция",
                CategoryId = efcore.Id,
                CreatedAt = now.AddDays(-6),
                Views = 289
            },
            new()
            {
                Title = "LINQ на практике: сортировка, фильтрация, проекция",
                Summary = "Несколько приёмов LINQ, которые пригодятся в каждом проекте.",
                Content = "LINQ позволяет описывать выборку данных прямо в коде на C#. Метод Where отвечает за фильтрацию, OrderBy — за сортировку, Select — за проекцию.\n\nЗапросы LINQ ленивы: они выполняются в момент перебора. Для баз данных провайдер EF Core переводит их в SQL.\n\nСочетание Where, OrderByDescending и Take — основа постраничного вывода в блоге или каталоге.",
                Author = "Редакция",
                CategoryId = csharp.Id,
                CreatedAt = now.AddDays(-4),
                Views = 198
            },
            new()
            {
                Title = "Валидация данных на стороне сервера",
                Summary = "Атрибуты DataAnnotations и проверка ModelState в контроллере.",
                Content = "Проверять введённые данные нужно на сервере, даже если есть проверка на клиенте. В ASP.NET Core для этого служат атрибуты DataAnnotations: Required, StringLength, EmailAddress и другие.\n\nПри отправке формы контроллер проверяет ModelState.IsValid. Если данные некорректны, форма показывается снова вместе с сообщениями об ошибках.\n\nТакой подход защищает приложение от неверных данных независимо от браузера пользователя.",
                Author = "Редакция",
                CategoryId = aspnet.Id,
                CreatedAt = now.AddDays(-2),
                Views = 154
            },
            new()
            {
                Title = "Зачем нужен контроль версий в учебном проекте",
                Summary = "Git помогает не потерять работу и показывает историю изменений.",
                Content = "Даже небольшой учебный проект стоит держать в системе контроля версий. Git позволяет фиксировать состояние кода, возвращаться к рабочим версиям и экспериментировать без страха.\n\nБазовые команды просты: git init, git add, git commit, git log. Ветки помогают пробовать новые идеи отдельно от основной версии.\n\nПривычка делать осмысленные коммиты пригодится и в командной работе.",
                Author = "Редакция",
                CategoryId = tools.Id,
                CreatedAt = now.AddHours(-20),
                Views = 87
            }
        };

        foreach (var post in posts)
        {
            post.Slug = Slugify(post.Title);
        }

        db.Posts.AddRange(posts);
        db.SaveChanges();

        db.Comments.AddRange(
            new Comment { PostId = posts[0].Id, AuthorName = "Иван", Text = "Понятно объяснено, спасибо!", CreatedAt = now.AddDays(-10) },
            new Comment { PostId = posts[0].Id, AuthorName = "Мария", Text = "Пригодилось на лабораторной.", CreatedAt = now.AddDays(-8) },
            new Comment { PostId = posts[2].Id, AuthorName = "Пётр", Text = "Жду продолжение про миграции.", CreatedAt = now.AddDays(-5) }
        );

        db.ContactMessages.Add(
            new ContactMessage
            {
                Name = "Тестовый пользователь",
                Email = "student@example.com",
                Message = "Здравствуйте! Проверка формы обратной связи.",
                CreatedAt = now.AddDays(-1)
            });

        db.SaveChanges();
    }

    public static string Slugify(string value)
    {
        var map = new Dictionary<char, string>
        {
            ['а'] = "a", ['б'] = "b", ['в'] = "v", ['г'] = "g", ['д'] = "d", ['е'] = "e", ['ё'] = "e",
            ['ж'] = "zh", ['з'] = "z", ['и'] = "i", ['й'] = "y", ['к'] = "k", ['л'] = "l", ['м'] = "m",
            ['н'] = "n", ['о'] = "o", ['п'] = "p", ['р'] = "r", ['с'] = "s", ['т'] = "t", ['у'] = "u",
            ['ф'] = "f", ['х'] = "h", ['ц'] = "c", ['ч'] = "ch", ['ш'] = "sh", ['щ'] = "sch", ['ъ'] = "",
            ['ы'] = "y", ['ь'] = "", ['э'] = "e", ['ю'] = "yu", ['я'] = "ya"
        };

        var sb = new StringBuilder();
        foreach (var ch in value.ToLowerInvariant())
        {
            var lower = char.ToLowerInvariant(ch);
            if (map.TryGetValue(lower, out var repl))
            {
                sb.Append(repl);
            }
            else if (char.IsLetterOrDigit(lower))
            {
                sb.Append(lower);
            }
            else
            {
                sb.Append('-');
            }
        }

        var slug = sb.ToString();
        while (slug.Contains("--"))
        {
            slug = slug.Replace("--", "-");
        }

        slug = slug.Trim('-');
        if (slug.Length > 70)
        {
            slug = slug[..70].Trim('-');
        }

        return string.IsNullOrEmpty(slug)
            ? "post-" + Guid.NewGuid().ToString("N")[..8]
            : slug;
    }
}
