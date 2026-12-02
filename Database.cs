using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

internal class Database
{
    public List<Film> Films { get; private set; }
    public List<Director> Directors { get; private set; }
    public List<Genre> Genres { get; private set; }

    public Database()
    {
        Films = new List<Film>();
        Directors = new List<Director>();
        Genres = new List<Genre>();
    }

    public void Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                "Файл не найден.", path);
        }

        Films.Clear();
        Directors.Clear();
        Genres.Clear();

        using (FileStream stream = File.OpenRead(path))
        {
            IWorkbook workbook =
                WorkbookFactory.Create(stream);

            ISheet sheetFilms =
                workbook.GetSheet("Фильмы");
            ISheet sheetDirectors =
                workbook.GetSheet("Режиссёры");
            ISheet sheetGenres =
                workbook.GetSheet("Жанры");

            if (sheetFilms == null ||
                sheetDirectors == null ||
                sheetGenres == null)
            {
                throw new Exception(
                    "Один из листов не найден!");
            }

            ReadFilms(sheetFilms);
            ReadDirectors(sheetDirectors);
            ReadGenres(sheetGenres);
        }
    }

    private void ReadFilms(ISheet sheet)
    {
        int i;
        IRow row;
        int id;
        Film film;

        for (i = 1; i <= sheet.LastRowNum; i++)
        {
            row = sheet.GetRow(i);
            if (row == null)
            {
                continue;
            }

            id = GetInt(row, 0);
            if (id == 0)
            {
                continue;
            }

            film = new Film(
                id,
                GetString(row, 1),
                GetInt(row, 2),
                GetInt(row, 3),
                GetInt(row, 4),
                GetInt(row, 5),
                GetDecimal(row, 6),
                GetDecimal(row, 7)
            );
            Films.Add(film);
        }
    }

    private void ReadDirectors(ISheet sheet)
    {
        int i;
        IRow row;
        int id;
        Director director;

        for (i = 1; i <= sheet.LastRowNum; i++)
        {
            row = sheet.GetRow(i);
            if (row == null)
            {
                continue;
            }

            id = GetInt(row, 0);
            if (id == 0)
            {
                continue;
            }

            director = new Director(
                id,
                GetString(row, 1),
                GetString(row, 2)
            );
            Directors.Add(director);
        }
    }

    private void ReadGenres(ISheet sheet)
    {
        int i;
        IRow row;
        int id;
        Genre genre;

        for (i = 1; i <= sheet.LastRowNum; i++)
        {
            row = sheet.GetRow(i);
            if (row == null)
            {
                continue;
            }

            id = GetInt(row, 0);
            if (id == 0)
            {
                continue;
            }

            genre = new Genre(
                id,
                GetString(row, 1)
            );
            Genres.Add(genre);
        }
    }

    private static string GetString(IRow row, int col)
    {
        ICell cell = row.GetCell(col);
        if (cell == null)
        {
            return "";
        }
        return cell.ToString()?.Trim() ?? "";
    }

    private static int GetInt(IRow row, int col)
    {
        ICell cell = row.GetCell(col);
        if (cell == null)
        {
            return 0;
        }

        if (cell.CellType == CellType.Numeric)
        {
            return (int)cell.NumericCellValue;
        }

        int.TryParse(cell.ToString(), out int result);
        return result;
    }

    private static decimal GetDecimal(IRow row, int col)
    {
        ICell cell = row.GetCell(col);
        if (cell == null)
        {
            return 0m;
        }

        if (cell.CellType == CellType.Numeric)
        {
            return (decimal)cell.NumericCellValue;
        }

        decimal.TryParse(cell.ToString(), out decimal result);
        return result;
    }

    public void AddFilm(Film film)
    {
        bool hasId = Films.Any(f => f.Id == film.Id);
        if (hasId)
        {
            throw new Exception("ID фильма уже занят");
        }

        bool hasDir = Directors.Any
            (d => d.Id == film.DirectorId);
        if (!hasDir)
        {
            throw new Exception("Режисёр не найден!");
        }

        bool hasGen = Genres.Any(g => g.Id == film.GenreId);
        if (!hasGen)
        {
            throw new Exception("Жанр не найден!");
        }

        Films.Add(film);
    }

    public void AddDirector(Director director)
    {
        bool hasId = Directors.Any
            (d => d.Id == director.Id);
        if (hasId)
        {
            throw new Exception("ID режиссёра уже занят!");
        }
        Directors.Add(director);
    }

    public void AddGenre(Genre genre)
    {
        bool hasId = Genres.Any(g => g.Id == genre.Id);
        if (hasId)
        {
            throw new Exception("ID жанра уже занят");
        }

        Genres.Add(genre);
    }

    public void DeleteFilm(int id)
    {
        Film? film = Films.FirstOrDefault(f => f.Id == id);
        if (film == null)
        {
            throw new Exception("Фильм не найден.");
        }
        Films.Remove(film);
    }

    public void DeleteDirector(int id)
    {
        bool hasFilms = Films.Any(f => f.DirectorId == id);
        if (hasFilms)
        {
            throw new Exception("Нельзя удалить: есть фильмы.");
        }

        Director? dir = Directors
            .FirstOrDefault(d => d.Id == id);
        if (dir == null)
        {
            throw new Exception("Режиссёр не найден.");
        }
        Directors.Remove(dir);
    }

    public void DeleteGenre(int id)
    {
        bool hasFilms = Films.Any(f => f.GenreId == id);
        if (hasFilms)
        {
            throw new Exception("Нельзя удалить: есть фильмы.");
        }

        Genre? gen = Genres.FirstOrDefault(g => g.Id == id);
        if (gen == null)
        {
            throw new Exception("Жанр не найден.");
        }
        Genres.Remove(gen);
    }

    public void Save(string path)
    {
        IWorkbook workbook = new HSSFWorkbook();

        ISheet sheetF = workbook.CreateSheet("Фильмы");
        ISheet sheetD = workbook.CreateSheet("Режиссёры");
        ISheet sheetG = workbook.CreateSheet("Жанры");

        WriteFilms(sheetF);
        WriteDirectors(sheetD);
        WriteGenres(sheetG);

        using (FileStream stream = File.Create(path))
        {
            workbook.Write(stream);
        }
    }

    private void WriteFilms(ISheet sheet)
    {
        IRow header = sheet.CreateRow(0);
        header.CreateCell(0).SetCellValue("ID");
        header.CreateCell(1).SetCellValue("Название");
        header.CreateCell(2).SetCellValue("ID режиссёра");
        header.CreateCell(3).SetCellValue("Год выхода");
        header.CreateCell(4).SetCellValue("ID жанра");
        header.CreateCell(5).SetCellValue("Длительность");
        header.CreateCell(6).SetCellValue("Бюджет");
        header.CreateCell(7).SetCellValue("Сборы");

        int i = 1;
        IRow r;
        foreach (Film f in Films)
        {
            r = sheet.CreateRow(i);
            r.CreateCell(0).SetCellValue(f.Id);
            r.CreateCell(1).SetCellValue(f.Title);
            r.CreateCell(2).SetCellValue(f.DirectorId);
            r.CreateCell(3).SetCellValue(f.Year);
            r.CreateCell(4).SetCellValue(f.GenreId);
            r.CreateCell(5).SetCellValue(f.Duration);
            r.CreateCell(6).SetCellValue((double)f.Budget);
            r.CreateCell(7).SetCellValue((double)f.BoxOffice);
            i++;
        }
    }

    private void WriteDirectors(ISheet sheet)
    {
        IRow header = sheet.CreateRow(0);
        header.CreateCell(0).SetCellValue("ID режиссёра");
        header.CreateCell(1).SetCellValue("Имя режиссёра");
        header.CreateCell(2).SetCellValue("Страна");

        int i = 1;
        IRow r;
        foreach (Director d in Directors)
        {
            r = sheet.CreateRow(i);
            r.CreateCell(0).SetCellValue(d.Id);
            r.CreateCell(1).SetCellValue(d.Name);
            r.CreateCell(2).SetCellValue(d.Country);
            i++;
        }
    }

    private void WriteGenres(ISheet sheet)
    {
        IRow header = sheet.CreateRow(0);
        header.CreateCell(0).SetCellValue("ID жанра");
        header.CreateCell(1).SetCellValue("Жанры");

        int i = 1;
        IRow r;
        foreach (Genre g in Genres)
        {
            r = sheet.CreateRow(i);
            r.CreateCell(0).SetCellValue(g.Id);
            r.CreateCell(1).SetCellValue(g.Name);
            i++;
        }
    }

    public int DeleteFilmsByCountryAndYear(
        string country, int year)
    {
        List<int> dirIds = Directors
            .Where(d => d.Country == country)
            .Select(d => d.Id)
            .ToList();

        List<Film> toDelete = Films
            .Where(f => dirIds.Contains(f.DirectorId)
                     && f.Year == year)
            .ToList();

        foreach (Film f in toDelete)
        {
            Films.Remove(f);
        }

        return toDelete.Count;
    }

    public int AddFilmToAllFromCountry(
        string country, string title, int year,
        int genreId, int duration,
        decimal budget, decimal boxOffice)
    {
        List<int> dirIds = Directors
            .Where(d => d.Country == country)
            .Select(d => d.Id)
            .ToList();

        if (dirIds.Count == 0)
        {
            return 0;
        }

        bool hasGen = Genres.Any(g => g.Id == genreId);
        if (!hasGen)
        {
            throw new Exception("Жанр не найден!");
        }

        int maxId = Films.Any()
            ? Films.Max(f => f.Id)
            : 0;

        int addedCount = 0;
        Film newFilm;
        foreach (int dirId in dirIds)
        {
            maxId++;
            newFilm = new Film(
                maxId, title, dirId, year,
                genreId, duration, budget, boxOffice);

            Films.Add(newFilm);
            addedCount++;
        }

        return addedCount;
    }
}