using Backend.Interfaces;
using Backend.Repository.Interfaces;
using Core;
using MongoDB.Driver;

namespace Backend.Repository;

public class StorageRepository : IStorRepo
{
    private readonly IMongoCollection<Storage> _storageRepository;
    
    private readonly IMongoCollection<History> _historyRepository;
    public StorageRepository()
    {
        string connectionString = Environment.GetEnvironmentVariable("DB_Connection");

        var client = new MongoClient(connectionString);

        var database = client.GetDatabase("SB-Controller");
        
        _storageRepository = database.GetCollection<Storage>("Storage");
        
        _historyRepository = database.GetCollection<History>("History");
    }

    public void DoPurchase(List<PurchaseRequest> request)
    {
        foreach (PurchaseRequest q in request)
        {
            var filter1 = Builders<Storage>.Filter.Eq(i => i.name, q.Name);

            // Minus vender fortegnet: changedAmount er negativ ved salg (fx -5),
            // men filteret skal spørge "er der mindst 5 på lager?".
            // Ved påfyldning (fx +30) bliver betingelsen ">= -30", som altid er sand.
            // Så kan lageret aldrig gå under 0, og påfyldning virker stadig.
            var filter2 = Builders<Storage>.Filter.Gte(s => s.CurrentStorage, q.Quantity);

            // for at kombinere vores to filtre bruger vi Filter.And, så begge betingelser skal være sande
            var filter3 = Builders<Storage>.Filter.And(filter1, filter2);

            // vi bruger Inc, da det Incramere så vi kan få tallet til at stige eller falde
            var update = Builders<Storage>.Update.Inc(s => s.CurrentStorage, -q.Quantity);

            _storageRepository.UpdateOne(filter3, update);
        }
    }

    
    public List<History> GetImageData(DateTime date)
    {
        // Filtrerer Histories, som har den samme dato, vi søger efter
        var filter = Builders<History>.Filter.Eq(i => i.date, date.Date);

        // Her tilføjer vi alle dem, som passer med datoen, ind i en liste
        List<History> historyDate = _historyRepository.Find(filter).ToList();

        // Returnerer listen
        return historyDate;
    }


    public void MakeImage()
    {
        // Vi henter alle Storages og tilføjer dem til listen "allItems"
        var allItems = _storageRepository.Find(_ => true).ToList();
        
        // Skaber en ny liste, som vi bruger til vores nye history objekt
        List<Storage> StorageHistory = new List<Storage>();
        
        // Tager hvert storage fra allItems og tilføjer det i StorageHistory listen (vi bruger kun name og currentStorage)
        foreach(var data in allItems){
            StorageHistory.Add(new Storage()
            {
                name = data.name,
                CurrentStorage = data.CurrentStorage
            });       
        }

        // Skaber et nyt History objekt med date og StorageHistory listen
        History history = new History()
        {
            date = DateTime.Today,
            storages = StorageHistory
        };
        
        // Tilføjer det skabte history objekt til vores Database
        _historyRepository.InsertOne(history);
    }




}