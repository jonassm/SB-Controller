using Backend.Repository.Interfaces;
using Core;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Backend.Repository;

public class ItemRepository : IItemRepo
{
    private readonly IMongoCollection<Item> _itemRepository;
    private readonly IMongoCollection<Storage> _storage;
    public ItemRepository()
    {
        string connectionString = Environment.GetEnvironmentVariable("DB_Connection");

        var client = new MongoClient(connectionString);

        var database = client.GetDatabase("SB-Controller");
        
        _itemRepository = database.GetCollection<Item>("Item");
        
        _storage = database.GetCollection<Storage>("Storage");
        //Når vi får fat i ting skal vi også kunne vide niveauet af storage, som vi kan binde items op på.
        
    }

    public List<Item> GetAllItems()
    {
        return _itemRepository.Find(_ => true).ToList();
        // _ er en expression der gør at alle items vil returner true, dvs. vi får alt ud.
        //det svarer til db.items.find({}) i mongo shell
    }

    public List<Item> GetAllStock()
    {
        var names = _storage.Find(s => s.CurrentStorage > 0)
            //find først alt i storage hvor stock er over 0.
            .Project(s => s.name)
            //i project definere vi, at vi kun er interesseret i at bruge navnet.
            .ToList();
        //navnene kommer ind i en liste. Det vil altså sige at:
        //                                                     var names er nu en liste fra Storage hvor at navnene er items hvor at storage er over nul.
        //Den liste skal vi nu benytte ovre i vores item collection, så vi kun får fat i dem der er på begge lister.
        var filter = Builders<Item>.Filter.In(item => item.name, names); //her comparer vi

        return _itemRepository.Find(filter).ToList(); //selve kaldet.
    }
    public void AddItem(Item item)
    {
        _itemRepository.InsertOne(item);
    }
    
    public void DeleteItem(string name)
    {
        var filter = Builders<Item>.Filter.Eq(i => i.name, name); //find den specfikke item med det navn
        _itemRepository.DeleteOne(filter);
        //slet den
    }
    
}
