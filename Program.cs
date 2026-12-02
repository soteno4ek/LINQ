using System;
using System.Collections.Generic;

internal class Program
{
    private const string PathExcel = "LR5-var14.xls";

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Validator v = new Validator();
        Database db = new Database();
        bool running = true;

        do
        {
            PrintMenu();
            int choice = v.ReadRangeInt("Номер: ", 0, 9);

            try
            {
                switch (choice)
                {
                    case 1:
                        db.Load(PathExcel);
                        Console.WriteLine("База загружена!");
                        break;
                    case 2:
                        RunView(db);
                        break;
                    case 3:
                        RunDelete(db, v);
                        break;
                    case 4:
                        RunAdd(db, v);
                        break;
                    case 5:
                        RunQuery1(db);
                        break;
                    case 6:
                        RunQuery2(db);
                        break;
                    case 7:
                        RunQuery3(db);
                        break;
                    case 8:
                        RunQuery4(db);
                        break;
                    case 9:
                        db.Save(PathExcel);
                        Console.WriteLine("База сохранена!");
                        break;
                    case 0:
                        running = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОШИБКА: {ex.Message}");
            }

        } while (running);
    }

    private static void PrintMenu()
    {
        Console.WriteLine("\n--- ЛАБОРАТОРНАЯ №5 ---");
        Console.WriteLine("1. Загрузить БД из Excel");
        Console.WriteLine("2. Просмотр БД");
        Console.WriteLine("3. Удалить элемент");
        Console.WriteLine("4. Добавить элемент");
        Console.WriteLine("5. Выполнить первый запрос");
        Console.WriteLine("6. Выполнить второй запрос");
        Console.WriteLine("7. Выполнить третий запрос");
        Console.WriteLine("8. Выполнить четвёртый запрос");
        Console.WriteLine("9. Сохранить в Excel");
        Console.WriteLine("0. Выход");
    }

    private static void RunView(Database db)
    {
        Console.WriteLine($"\nФИЛЬМЫ ({db.Films.Count}):");
        foreach (Film f in db.Films)
        {
            Console.WriteLine(f);
        }

        Console.WriteLine($"\nРЕЖИССЁРЫ ({db.Directors.Count}):");
        foreach (Director d in db.Directors)
        {
            Console.WriteLine(d);
        }

        Console.WriteLine($"\nЖАНРЫ ({db.Genres.Count}):");
        foreach (Genre g in db.Genres)
        {
            Console.WriteLine(g);
        }
    }

    private static void RunDelete(Database db, Validator v)
    {
        Console.WriteLine("1. Удалить по ID");
        Console.WriteLine("2. Массовое удаление " +
            "(по стране и году)");
        int mode = v.ReadRangeInt("Режим: ", 1, 2);

        if (mode == 1)
        {
            Console.WriteLine("1. Фильм\n2. Режиссёр\n3. Жанр");
            int type = v.ReadRangeInt("Что удалить? ", 1, 3);
            int id = v.ReadPositiveInt("Введите ID: ");

            if (type == 1)
            {
                db.DeleteFilm(id);
            }
            else if (type == 2)
            {
                db.DeleteDirector(id);
            }
            else
            {
                db.DeleteGenre(id);
            }

            Console.WriteLine("Успешно удалено!");
        }
        else
        {
            string country = v.ReadNonEmptyString(
                "Страна режиссёра: ");
            int year = v.ReadPositiveInt("Год фильма: ");

            int count = db.DeleteFilmsByCountryAndYear(
                country, year);

            Console.WriteLine($"Удалено фильмов: {count}");
        }
    }

    private static void RunAdd(Database db, Validator v)
    {
        Console.WriteLine("1. Добавить вручную");
        Console.WriteLine("2. Массовое добавление " +
            "(всем из страны)");
        int mode = v.ReadRangeInt("Режим: ", 1, 2);

        if (mode == 1)
        {
            Console.WriteLine("1. Фильм\n2. Режиссёр\n3. Жанр");
            int type = v.ReadRangeInt("Что добавить? ", 1, 3);

            if (type == 1)
            {
                int id = v.ReadPositiveInt("ID фильма: ");
                string title = v.ReadNonEmptyString("Название: ");
                int dirId = v.ReadPositiveInt("ID режиссёра: ");
                int year = v.ReadPositiveInt("Год: ");
                int genId = v.ReadPositiveInt("ID жанра: ");
                int dur = v.ReadPositiveInt("Длит. (сек): ");

                Console.Write("Бюджет: ");
                decimal budget = v.ReadDecimal("");
                Console.Write("Сборы: ");
                decimal box = v.ReadDecimal("");

                Film f = new Film(id, title, dirId, year,
                    genId, dur, budget, box);
                db.AddFilm(f);
            }
            else if (type == 2)
            {
                int id = v.ReadPositiveInt("ID режиссёра: ");
                string name = v.ReadNonEmptyString("Имя: ");
                string country = v.ReadNonEmptyString("Страна: ");
                db.AddDirector(new Director(id, name, country));
            }
            else
            {
                int id = v.ReadPositiveInt("ID жанра: ");
                string name = v.ReadNonEmptyString(
                    "Название жанра: ");
                db.AddGenre(new Genre(id, name));
            }
            Console.WriteLine("Успешно добавлено!");
        }
        else
        {
            string country = v.ReadNonEmptyString(
                "Страна режиссёров: ");
            string title = v.ReadNonEmptyString(
                "Название фильма: ");
            int year = v.ReadPositiveInt("Год: ");
            int genId = v.ReadPositiveInt("ID жанра: ");
            int dur = v.ReadPositiveInt("Длит. (сек): ");

            Console.Write("Бюджет: ");
            decimal budget = v.ReadDecimal("");
            Console.Write("Сборы: ");
            decimal box = v.ReadDecimal("");

            int count = db.AddFilmToAllFromCountry(
                country, title, year, genId, dur, budget, box);

            Console.WriteLine($"Добавлено фильмов: {count}");
        }
    }

    private static void RunQuery1(Database db)
    {
        Console.WriteLine("\n1. Фильмы, где сборы > бюджета:");
        List<string> q1 = DbQueries.Query1(db);
        foreach (string s in q1)
        {
            Console.WriteLine(s);
        }
    }

    private static void RunQuery2(Database db)
    {
        Console.WriteLine("\n2. Фильмы режиссёров из США:");
        List<string> q2 = DbQueries.Query2(db);
        foreach (string s in q2)
        {
            Console.WriteLine(s);
        }
    }

    private static void RunQuery3(Database db)
    {
        Console.WriteLine("\n3. Доля (в %) фильмов СССР среди " +
            "исторических, снятых с 1920 по 1960 " +
            "с бюджетом < 500 000$");
        int percent = DbQueries.Query3(db);
        Console.WriteLine($"Ответ: {percent} %");
    }

    private static void RunQuery4(Database db)
    {
        Console.WriteLine("\n4. Средние сборы " +
            "фантастики у режиссёров США:");
        decimal avg = DbQueries.Query4(db);
        Console.WriteLine($"Ответ: {avg:F2} $");
    }
}