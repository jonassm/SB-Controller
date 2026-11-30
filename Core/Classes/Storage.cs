using MongoDB.Bson.Serialization.Attributes;

namespace Core;

[BsonIgnoreExtraElements] //vi skal ikke bruge mongodbs indbyggede ID.

public class Storage
{
    public string name { get; set; } = null!; // item ID 

    public int Amount { get; set; }
    public int MinimumStorage { get; set; }
    public int PreferredStorage { get; set; }
    public int CurrentAmount { get; set; }
    
    // Kan være vi måske kan bruge dette til at lave udregningen af minimum
    // public bool IsBelowMinimum => CurrentStorage < MinimumStorage;
}