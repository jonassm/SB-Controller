using Core;
using System.Net;
namespace SB_Controller.Logic;

public class Calculation(HttpClient http)
{
    public DateTime? fromDate;

    // ? da en bruger måske ikke har valgt.
    public async Task<Dictionary<string, int>> DoCalculation(DateTime fromDate)
    {
        string date = fromDate.ToString("yyyy-MM-dd");
        //Få dato som streng med år, måned, dag.

        List<Item>? currentItems = await http.GetFromJsonAsync<List<Item>>( "api/item/getAll");
        //i vores getAll i Items laver vi jo faktisk et objekt af items hvor der også er alle stock tal i. Så nemt at benytte den i stedet.

        List<History>? pastList = await http.GetFromJsonAsync<List<History>>( $"api/storage/getImage?date={date}");
        //pastList er bare af få fat i history med datoen brugeren giver.

        Dictionary<string, int> differences = new Dictionary<string, int>();
        /*Vi laver en ordbog med et string og int. Det kunne altså være:
        / Tuborg Classic, 12. Hvor at 12 er forskellen mellem de to datoer.
        /Det populer vi nedeunder, med fks.
        / Hvis Tuborg er i current og også er i past, så må det være sådan at past currentStorage tal minus nuværende giver forskellen.
        /I retrospektiv giver det faktisk mening mange steder i vores kode at have lavet dictionary i stedet for klasser. Men lad det forblive usagt...
        */

        foreach (Item current in currentItems) //kig i currentItems som er en item liste.
        {
            foreach (Storage past in pastList[0].storages) 
/* getImage bruger ToList(), så svaret er en liste af History-objekter.
 Der er højst ét snapshot pr. dato. Hvis det findes, ligger det på pastList[0].
 Med pastList[0].storages får vi lagerdataene for den dato. */              
            {
                if (current.name == past.name)
                {
                    //denne kode siger nok nogenlunde sig selv
                    int currentAmount = current.curStore ?? 0; //null tjek til sidst.
                    differences[current.name] = past.CurrentStorage - currentAmount;
                    break;
                }
            }
        }

        return differences; //returnerer dicitonaryet overfor.
    }
}
