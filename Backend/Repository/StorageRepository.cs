using Backend.Interfaces;
using Backend.Repository.Interfaces;
using Core;
using MongoDB.Driver;

namespace Backend.Repository;

public class StorageRepository : IStorRepo
{
    private readonly IMongoCollection<Storage> _storageRepository;
    public StorageRepository()
    {
        string connectionString = Environment.GetEnvironmentVariable("DB_Connection");

        var client = new MongoClient(connectionString);

        var database = client.GetDatabase("SB-Controller");
        
        _storageRepository = database.GetCollection<Storage>("Storage");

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




}