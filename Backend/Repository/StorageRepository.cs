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
        
        _storageRepository = database.GetCollection<Storage>("storage");
    }
    
    
    public void ChangeAmount(int changedAmount, string itemname)
    {
        var filter = Builders<Storage>.Filter.Eq(i => i.name, itemname);
        var update = Builders<Storage>.Update
            .Set(s => s.CurrentStorage, changedAmount);

        _storageRepository.UpdateOne(filter, update);
    }

    
    
}