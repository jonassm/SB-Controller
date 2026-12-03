using Backend.Repository.Interfaces;
using Core;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Backend.Repository;

public class ItemRepository : IItemRepo
{
    private readonly IMongoCollection<Item> _itemRepository;
    private readonly IMongoCollection<Storage> _storageRepository;
    public ItemRepository()
    {
        string connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION");

        var client = new MongoClient(connectionString);

        var database = client.GetDatabase("SB-Controller");
        
        _itemRepository = database.GetCollection<Item>("Item");
        
        _storageRepository = database.GetCollection<Storage>("Storage");
        //Når vi får fat i ting skal vi også kunne vide niveauet af storage, som vi kan binde items op på.
        
    }

    public List<Item> GetAllItems()
    {
        var allItems = _itemRepository.Find(_ => true).ToList();
 // grab alle items fra item repo. _ giver alt. smid det på en liste.
        var allStorage = _storageRepository.Find(_ => true).ToList(); //samme her for storage.

        foreach (Item i in allItems)
        {
            var storage = allStorage.FirstOrDefault(s => s.name == i.name);
            //comparer, så vi gør det hvor at navnet i begge steder er det samme.
            //nu itlføjer vi så viden fra storage på items:
            i.curStore = storage.CurrentStorage;
            i.minStore = storage.MinimumStorage;
            i.prefStore = storage.PreferredStorage;
        }
        
        return allItems; //returner nu hvor vi har storage med.
    }

    public List<Item> GetAllStock()
    {
        var names = _storageRepository.Find(s => s.CurrentStorage > 0)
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
        var createStoragePost = new Storage
        {
            //Vi skal også lave en storage post til item.
            name = item.name,
            CurrentStorage = item.curStore ?? 0, //Hvis ikke defineret, starter vi med nul.
            PreferredStorage = item.prefStore ?? 0,
            MinimumStorage = item.minStore ?? 0
        };
        _storageRepository.InsertOne(createStoragePost);
        _itemRepository.InsertOne(item);
    }
    
    public void DeleteItem(string name)
    {
        var filter = Builders<Item>.Filter.Eq(i => i.name, name); //find den specfikke item med det navn
        _itemRepository.DeleteOne(filter);
        _storageRepository.DeleteOne(s => s.name == name);
        //slet den
    }

    public void UpdateItem(Item changedItem, string name)
    {
        //slet gammel data først
        DeleteItem(name);
        _storageRepository.DeleteOne(s => s.name == name);
        //selveste opdateringen - vi smider det nye info ind.   
        AddItem(changedItem); //det her kan overwrite data(vi søger op på navne). ok risiko
    }
    
}
