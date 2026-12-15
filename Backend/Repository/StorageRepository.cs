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
            //Filter efter navnet i storage hvor navnet er det samme i cart. Ændr storage med quantity i cart.
            //Dette giver mulighed for minus storage, men det gør man faktisk også i virkeligheden i butikker. Det sikrer at du ikke har et mærkeligt stop
            //i driften, og i en bar må vi formode en bartender kan se om man har de konkrete varer. Det er også kutyme man skænker før man betaler i DK.
            var filter = Builders<Storage>.Filter.Eq(s => s.name, q.Name);
            var update = Builders<Storage>.Update.Inc(s => s.CurrentStorage, -q.Quantity);
            var result = _storageRepository.UpdateOne(filter, update);
            
            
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
