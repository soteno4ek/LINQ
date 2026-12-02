using System;
using System.Collections.Generic;
using System.Linq;

internal class DbQueries
{
    public static List<string> Query1(Database db)
    {
        List<string> result = (
            from f in db.Films
            where f.BoxOffice > f.Budget
            orderby f.Title
            select $"{f.Title} (Сборы: {f.BoxOffice}, " +
                   $"Бюджет: {f.Budget})"
        ).ToList();

        return result;
    }

    public static List<string> Query2(Database db)
    {
        List<string> result = (
            from f in db.Films
            join d in db.Directors
                on f.DirectorId equals d.Id
            where d.Country == "США"
            orderby f.Title
            select $"{f.Title} (Реж: {d.Name})"
        ).ToList();

        return result;
    }

    public static int Query3(Database db)
    {
        var baseQuery = from f in db.Films
                        join d in db.Directors
                            on f.DirectorId equals d.Id
                        join g in db.Genres
                            on f.GenreId equals g.Id
                        where f.Year >= 1920 && f.Year <= 1960
                           && f.Budget < 500000
                           && g.Name == "Исторический"
                        select new { f, d, g };

        int total = baseQuery.Count();
        if (total == 0)
        {
            return 0;
        }

        int ussr = baseQuery
            .Count(x => x.d.Country == "СССР");

        return (int)(ussr * 100.0 / total);
    }

    public static decimal Query4(Database db)
    {
        var query = from f in db.Films
                    join d in db.Directors
                        on f.DirectorId equals d.Id
                    join g in db.Genres
                        on f.GenreId equals g.Id
                    where g.Name == "Фантастика"
                       && d.Country == "США"
                    select f.BoxOffice;

        if (query.Count() == 0)
        {
            return 0m;
        }

        return query.Average();
    }
}