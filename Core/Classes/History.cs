using MongoDB.Bson.Serialization.Attributes;

namespace Core;

public class History 
{
    [BsonId]
    public DateTime date { get; set; }
    
    public List<Storage> storages { get; set; }
}