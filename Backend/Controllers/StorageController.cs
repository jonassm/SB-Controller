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
    public void ChangeAmount(int changedAmount, string itemname)
    {
        sRepo.ChangeAmount(changedAmount, itemname);
    }
}