using System;

internal class Director
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Country { get; set; }

    public Director()
    {
        Name = "";
        Country = "";
    }

    public Director(
        int id,
        string name,
        string country)
    {
        Id = id;
        Name = name ?? "";
        Country = country ?? "";
    }

    public override string ToString()
    {
        return $"{Id}: {Name} ({Country})";
    }
}
