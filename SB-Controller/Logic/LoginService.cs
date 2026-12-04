using System.Net;
using Blazored.LocalStorage;
using Core;
using Microsoft.JSInterop;

namespace SB_Controller.Logic;

public class LoginService(HttpClient http, ILocalStorageService LocStore, IJSRuntime JS) //servicen bruger Http. Her får vi det ind i constructor istedet for @inject da det er i en klasse.
//Vi kalder derfor også localstorage i konstruktøren. Vi benytter stadig JS til alerts.
{
    public async Task<bool> DoLogin(string username) //Svartype er http response message så vi kan tjekke om vi får fks. 200 ved login.
    {
        username = username.ToLower(); //lav altid til lower
        //Ligesom før benytter vi kun username,
        var response = await http.PostAsync($"api/user/login/{Uri.EscapeDataString(username)}", null);
        if (response.StatusCode == HttpStatusCode.OK) //hvis vi får status 200
        {
            // Når vi får 200 responsen, sender mongo hele user objektet til os (response.content)
            var user = await response.Content.ReadFromJsonAsync<Core.User>();

            // Onde tunger vil mene man skal lave if null statements her, men vi går ud fra det ikke er fucked op

            // I user objektet, som defineret i user.cs, ligger vores username
            await LocStore.SetItemAsync<string>("username", user.username);
            await LocStore.SetItemAsync<string>("role", user.role);
            return true;
        }

        return false; //Alt der ikke er 200 vil være false.
    }

    public async Task<bool> DoLogout(string username)
    {
        await LocStore.RemoveItemAsync("username");
        await LocStore.RemoveItemAsync("role");
        return true;
    }
}