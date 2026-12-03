using Core;

namespace SB_Controller.Logic;


//Samme kode som vi før havde i både main og admin. Da filtereret er 1:1 giver det god mening at have det som en klasse.
public static class ItemFilter
{
    public static List<Item> Apply( //apply er det vi kalder i frontend når vi bruger funktionen / filtrer.
        List<Item> items, string category, string? search) //den får listen ind (fks CurrentItems) kategorien, og det vi søger på, som kan være null hvis vi kun søger kategori.
    {
        return items.Where(item =>
                (category == "alle" || item.category == category) 
                //filter efter kategori først
                && // AND statement til strings.
                (string.IsNullOrEmpty(search) 
                 || //tjek om den er tom, eller kig i det vi søger efter.
                 item.name.Contains(search, StringComparison.CurrentCultureIgnoreCase)))
            
            .ToList();//lav listen.
    }
}
