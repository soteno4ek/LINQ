using System;

internal class Film
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int DirectorId { get; set; }
    public int Year { get; set; }
    public int GenreId { get; set; }
    public int Duration { get; set; }
    public decimal Budget { get; set; }
    public decimal BoxOffice { get; set; }

    public Film()
    {
        Title = "";
    }
    
    public Film(
        int id,
        string title,
        int directorId,
        int year,
        int genreId,
        int duration,
        decimal budget,
        decimal boxOffice)
    {
        Id = id;
        Title = title ?? "";
        DirectorId = directorId;
        Year = year;
        GenreId = genreId;
        Duration = duration;
        Budget = budget;
        BoxOffice = boxOffice;
    }

    public override string ToString()
    {
        return $"{Id}: {Title} ({Year} г.)";
    }
}