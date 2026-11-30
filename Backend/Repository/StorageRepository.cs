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
        /* RETTET (til gruppen):
         * Før stod der "storage" med lille s her, mens ItemRepository bruger "Storage" med stort S.
         * MongoDB skelner mellem store og små bogstaver, så det var to forskellige collections.
         * Det gav ingen fejl, fordi Mongo selv opretter en collection, første gang man skriver til den.
         * Resultat: ChangeAmount skrev til "storage", men GetAllStock læste fra "Storage",
         * så ændringer i lageret blev aldrig vist.
         *
         * Nu bruger begge repositories "Storage", så navnet passer med "Item" og "User".
         *
         * TJEK: Se i Atlas/Compass, om der ligger data i en collection med navnet "storage" (lille s).
         * Hvis ja, skal den omdøbes til "Storage", ellers kan appen ikke se de data.
         */
    }
    
    
    public void ChangeAmount(int changedAmount, string itemname)
    {
        var filter = Builders<Storage>.Filter.Eq(i => i.name, itemname);
        var update = Builders<Storage>.Update
            .Set(s => s.CurrentStorage, changedAmount);

        _storageRepository.UpdateOne(filter, update);
    }

    
    
}