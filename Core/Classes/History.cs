using MongoDB.Bson.Serialization.Attributes;

namespace Core;

public class History 
{
    [BsonId]
    public DateTime date { get; set; }
    
    public List<Sales> sales { get; set; }
}

public class Sales
{
    public string name { get; set; }
    public int salescount { get; set; }
}