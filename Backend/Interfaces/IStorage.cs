using Core;

namespace Backend.Repository.Interfaces;

public interface IStorage
{  
    
    // Vi laver en liste med alle vores Items fra Items inden i storage 
    public List<Item> GetAllStock();

    // Her får vi lavet Change amount, Det bruger vi til at få ændret.
    // det bliver brugt til at ændre vores storage efter der bliver købt 
    public void ChangeAmount(Item item);

    



}