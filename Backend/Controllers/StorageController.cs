using Backend.Interfaces;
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

    [HttpPut] //put da ændring af flere ting, og meget
    [Route("doPurchase")]
    public void DoPurchase(List<PurchaseRequest> request)
    {
        sRepo.DoPurchase(request);
    }

    [HttpGet]
    [Route("getImage")]
    public List<History> GetImageData(DateTime date)
    {
        return sRepo.GetImageData(date);
    }

    [HttpPut]
    [Route("makeImage")]
    public void MakeImage()
    {
        sRepo.MakeImage();
    }
    
}