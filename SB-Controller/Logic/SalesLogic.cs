using Core;

namespace SB_Controller.Logic;

public class SalesLogic(HttpClient http)
{
    public async Task<Dictionary<string, int>> GetSalesByItem(DateTime date, string name)
    {
        Dictionary<string, int> salesData = new Dictionary<string, int>();
        List<History> dateSales = await http.GetFromJsonAsync<List<History>>($"api/storage/getImage?date={date:yyyy-MM-dd}");

        /* getImage bruger ToList(), så svaret er en liste af History-objekter.
 Der er højst ét snapshot pr. dato. Hvis det findes, ligger det på pastList[0].
 Med pastList[0].storages får vi lagerdataene for den dato. */ 
        foreach (Sales sale in dateSales[0].sales)
        {
            if(sale.name == name)
                salesData[name] = salesData.GetValueOrDefault(name) + sale.salescount;
            // salesData[name] kigger i data for det navn, fks Tuborg.
            // Den siger det skal være lig med: enten det den er (hvis vi har mødt den før) eller default som er 0.
            //Så plusser vi sale count.
            //Det svarer altså til; sum = sum + ny.
        }
        return salesData;
    }

    
    // Tager alle salg på en dato og plusser dem sammen, ligemeget hvilken slags item det er.
    public async Task<int> GetAllSales(DateTime date)
    {
        List<History> dateSales = await http.GetFromJsonAsync<List<History>>($"api/storage/getImage?date={date:yyyy-MM-dd}");
        int sum = 0;
        
        foreach (Sales sale in dateSales[0].sales)
        {
            sum = sum + sale.salescount;
        }
        return sum;
    }
    
    // Tager alle salg, for et bestemt item, på en dato og plusser det sammen
    public async Task<Dictionary<string, int>> GetAllSalesByItem(DateTime date)
    {
        List<History>? dateSales = await http.GetFromJsonAsync<List<History>>($"api/storage/getImage?date={date:yyyy-MM-dd}");
        Dictionary<string, int> totals = new Dictionary<string, int>();

        foreach (Sales sale in dateSales[0].sales)
        {
            // salesData[name] kigger i data for det navn, fks Tuborg.
            // Den siger det skal være lig med: enten det den er (hvis vi har mødt den før) eller default som er 0.
            totals[sale.name] = totals.GetValueOrDefault(sale.name) + sale.salescount; //Det svarer altså til; sum = sum + ny.
        }
        return totals;
    }
}