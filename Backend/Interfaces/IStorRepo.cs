using Core;

namespace Backend.Repository.Interfaces;

public interface IStorRepo
{  

    // Her får vi lavet Change amount, Det bruger vi til at få ændret.
    // det bliver brugt til at ændre vores storage efter der bliver købt 
    public long ChangeAmount(int changedAmount, string itemname);

    



}