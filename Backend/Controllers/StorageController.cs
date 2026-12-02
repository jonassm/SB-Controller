using Backend.Repository;
using Backend.Repository.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Mvc;
using Core;

namespace Backend.Controllers;


[ApiController]
[Route("api/storage")]
public class StorageController : ControllerBase
{
    private IStorRepo sRepo;

    public StorageController(IStorRepo repo)
    {
        sRepo = repo;
    }

    [HttpPatch] //patch da lille ændring et sted
    [Route("changeAmount")]
    public IActionResult ChangeAmount(int changedAmount, string itemname)
    {
        var changed = sRepo.ChangeAmount(changedAmount, itemname);
        // changed er ModifiedCount fra repo: antallet af dokumenter, MongoDB ændrede.
        // 1 = lageret blev opdateret, så vi svarer 200 OK.
        // 0 = intet blev ændret, fordi varen ikke findes, eller der ikke er nok på lager.
        // Så svarer vi 400 BadRequest med en besked, frontend kan vise.
        if (changed == 1)
        {
            return Ok();
        }

        return BadRequest("Varen findes ikke, eller der er ikke nok på lager.");
    }
}