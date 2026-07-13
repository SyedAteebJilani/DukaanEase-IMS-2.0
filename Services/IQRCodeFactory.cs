namespace DukaanEase.Services
{
    public interface IQRCodeFactory
    {
        string CreateProductQR(int productId);
        string CreateReceiptQR(int saleId);
        string CreateRestockQR(int productId);
    }
}
