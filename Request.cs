using System;

public class Request
{
    public int Id { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }

    public Request(int id, string description, string category)
    {
        Id = id;
        Description = description;
        Category = category;
    }

    public override string ToString()
    {
        return $"#{Id} [{Category}] {Description}";
    }
}