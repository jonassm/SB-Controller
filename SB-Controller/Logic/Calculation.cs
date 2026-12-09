using Core;
using System.Net;
namespace SB_Controller.Logic;

public class Calculation(HttpClient http)
{
    
    private Dictionary<string, Dictionary<string, int>> sales = new();
    
    private DateTime fromDate = DateTime.Today.AddDays(-7);
    
    private DateTime toDate = DateTime.Today;
    
    
    // Det ser vi lige lidt mere på
    public async Task Difference(DateTime past, DateTime present)
    {
        List<History>? pastList = await http.GetFromJsonAsync<List<History>>($"api/storage/getImage?date={fromDate.AddDays(-1)}");

        for (DateTime date = fromDate; date <= toDate; date = date.AddDays(1))
        {
            List<History>? presentList = await http.GetFromJsonAsync<List<History>>($"api/storage/getImage?date={date}");
             
            
        }
    }

    // returnerer difference
    public int DifferenceAmount(int differenceAmount)
    {
        return differenceAmount;
    }
    
}