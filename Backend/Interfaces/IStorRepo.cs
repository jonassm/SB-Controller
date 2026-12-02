using Core;

namespace Backend.Interfaces;

public interface IStorRepo
{

    public void DoPurchase(List<PurchaseRequest> request);

}