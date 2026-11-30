using Backend.Repository.Interfaces;
using Core;
using MongoDB.Driver;

namespace Backend.Repository;

public class StorageReporitory : IStorage
{
    private readonly IMongoCollection<Item> _stroageRepository;
    
    public List<Item> GetAllStock()
    {
        // i står for Item
        return _stroageRepository.Find(i => i.CurrentAmount > 0).ToList();
        // _ er en expression der gør at alle items vil returner true, dvs. vi får alt ud.
        //det svarer til db.items.find({}) i mongo shell
    }

    public void ChangeAmount(Item item)
    {
        throw new NotImplementedException();
    }

    
    
}