using System.IO;
using Microsoft.AspNetCore.Hosting;
using ZXing;
using ZXing.Common;

namespace DukaanEase.Services
{
    public class QRCodeFactory : IQRCodeFactory
    {
        private readonly IWebHostEnvironment _env;

        public QRCodeFactory(IWebHostEnvironment env)
        {
            _env = env;
        }

        public string CreateProductQR(int productId)
        {
            string content = $"PRODUCT:{productId}";
            string fileName = $"product_{productId}.png";
            return GenerateAndSaveQR(content, "products", fileName);
        }

        public string CreateReceiptQR(int saleId)
        {
            string content = $"RECEIPT:{saleId}";
            string fileName = $"receipt_{saleId}.png";
            return GenerateAndSaveQR(content, "receipts", fileName);
        }

        public string CreateRestockQR(int productId)
        {
            string content = $"RESTOCK:{productId}";
            string fileName = $"restock_{productId}.png";
            return GenerateAndSaveQR(content, "restocks", fileName);
        }

        private string GenerateAndSaveQR(string content, string subfolder, string fileName)
        {
            var writer = new ZXing.Windows.Compatibility.BarcodeWriter
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new EncodingOptions
                {
                    Height = 250,
                    Width = 250,
                    Margin = 1
                }
            };

            using (var bitmap = writer.Write(content))
            {
                string webRootPath = _env.WebRootPath;
                string dirPath = Path.Combine(webRootPath, "qrcodes", subfolder);
                if (!Directory.Exists(dirPath))
                {
                    Directory.CreateDirectory(dirPath);
                }

                string filePath = Path.Combine(dirPath, fileName);
                bitmap.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
                
                return $"/qrcodes/{subfolder}/{fileName}";
            }
        }
    }
}
