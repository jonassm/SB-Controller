using Core;
using System.Net;
namespace SB_Controller.Logic;

public class Calculation(HttpClient http)
{
    
    public async Task Difference(DateTime past, DateTime present)
    {
        var pastAmount = await http.GetAsync($"api/storage/GetImageData/{past}");
        
        var presentAmount = await http.GetAsync($"api/storage/GetImageData/{present}");

        if (pastAmount.StatusCode == HttpStatusCode.OK && presentAmount.StatusCode == HttpStatusCode.OK)
        {
            int differenceAmount = pastAmount.StatusCode - presentAmount.StatusCode;
            
            DifferenceAmount(differenceAmount);
        }
    }

    public int DifferenceAmount(int differenceAmount)
    {
        return differenceAmount;
    }
    
}