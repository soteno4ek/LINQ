using System;

internal class Genre
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Genre()
    {
        Name = "";
    }

    public Genre(int id, string name)
    {
        Id = id;
        Name = name ?? "";
    }

    public override string ToString()
    {
        return $"{Id}: {Name}";
    }
}