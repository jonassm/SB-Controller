using Core;

namespace Backend.Interfaces;

public interface IStorRepo
{

    public void DoPurchase(List<PurchaseRequest> request);

    public List<History> GetImageData(DateTime date);

    public void MakeImage();
}