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

    public long ChangeAmount(int changedAmount, string itemname)
    {
        var filter1 = Builders<Storage>.Filter.Eq(i => i.name, itemname);
        
        // Minus vender fortegnet: changedAmount er negativ ved salg (fx -5),
        // men filteret skal spørge "er der mindst 5 på lager?".
        // Ved påfyldning (fx +30) bliver betingelsen ">= -30", som altid er sand.
        // Så kan lageret aldrig gå under 0, og påfyldning virker stadig.
        var filter2 = Builders<Storage>.Filter.Gte(s => s.CurrentStorage,  -changedAmount);

        // for at kombinere vores to filtre bruger vi Filter.And, så begge betingelser skal være sande
        var filter3 = Builders<Storage>.Filter.And(filter1,filter2);

        // vi bruger Inc, da det Incramere så vi kan få tallet til at stige eller falde
        var update = Builders<Storage>.Update.Inc(s => s.CurrentStorage, changedAmount);
        
        var result = _storageRepository.UpdateOne(filter3, update);

        // UpdateOne returnerer et UpdateResult. ModifiedCount er antallet af dokumenter, der blev ændret.
        // 1 = lageret blev opdateret.
        // 0 = intet blev ændret: varen findes ikke, eller der er ikke nok på lager (filter2 afviste).
        // Typen er long, fordi MongoDB-driveren bruger long til at tælle dokumenter.
        // Controlleren bruger tallet til at vælge, hvilket svar frontend får.
        return result.ModifiedCount;
    }




}