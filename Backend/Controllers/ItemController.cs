using Backend.Repository;
using Backend.Repository.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Mvc;
using Core;

namespace Backend.Controllers;

[ApiController]
[Route("api/item/")]
public class ItemController : ControllerBase
{
    private IItemRepo iRepo;

    public ItemController(IItemRepo repo)
    {
        iRepo = repo;
    }

    [HttpPost]
    [Route("add")]
    public void AddItem(Item newItem)
    {
        iRepo.AddItem(newItem); //Add er også repo funktion

    }

    [HttpGet]
    [Route("getAll")]
    public List<Item> GetAllItems()
    {
        return iRepo.GetAllItems(); //kalder GetAll fra Repo.
        //Inde i item får vi kun dem der er registreret, og er ligeglad med stock mængder osv, det foregår i storage.
    }

    
    [HttpGet]
    [Route("getStock")]
    public List<Item> GetAllStock()
    {
        return iRepo.GetAllStock(); //kald til repo
    }
    
    [HttpDelete]
    [Route("delete/{name}")]
    public void DeleteItem(string name)
    {
        iRepo.DeleteItem(name);
    }

    [HttpPut]
    [Route("update/{name}")]
    public void UpdateItem(Item changedItem, string name)
    {
        iRepo.UpdateItem(changedItem, name);
    }
    
}
