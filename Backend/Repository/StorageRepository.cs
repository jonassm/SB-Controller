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
        string connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION");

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

            var result = _storageRepository.UpdateOne(filter3, update);
            
            
            //Implementering af salgs data
            
            if (result.ModifiedCount == 1) //ModifiedCount er noget mongodb giver os tilbage når vi laver et repo kald.
            {
                var today = DateTime.Today;

                _historyRepository.UpdateOne(h => h.date == today,
                    //Vi starter med at finde objektet for dagens dato. Da en History har en dato og en liste af sales.
                    Builders<History>.Update.Push(h => h.sales, new Sales
                    { //her pusher vi (placere i toppen af stakken) 
                        name = q.Name, //q kommer fra PurchaseRequest klassen.
                        salescount = q.Quantity
                        //Denne metode gør, at hvsi vi sælger 1 * 10 tuborg classic vil der være 10 linjer. Men det fint for nu.
                    }));
            }
        }
    }

    
    public List<History> GetImageData(DateTime date)
    {
        // Filtrerer Histories, som har den samme dato, vi søger efter
        var filter = Builders<History>.Filter.Eq(h => h.date, date.Date);

        // Her tilføjer vi alle dem, som passer med datoen, ind i en liste
        List<History> historyDate = _historyRepository.Find(filter).ToList();

        // Returnerer listen
        return historyDate;
    }
}