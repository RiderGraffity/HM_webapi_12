using HM_webapi_7.ModelDto;
using HM_webapi_7.ServicesInterfaces.Db;
using Microsoft.AspNetCore.Mvc;
using HM_webapi_7.ServicesInterfaces.ProductImages;
namespace HM_webapi_7.Controllers
{

    [ApiController]
    [Route("api")]
    public class ProductImagesController :ControllerBase
    {
        private readonly IDbServis _dbServis; 
        private readonly ILogger<ProductImagesController> _logger;
        private readonly IProductImages _productImagesService;

        public ProductImagesController(IDbServis _dbServis , IProductImages _productImagesService , ILogger<ProductImagesController> _logger )
        {
            this._dbServis = _dbServis;
            this._productImagesService = _productImagesService;
            this._logger = _logger;
        }


        [HttpPost("add-image")]
        public IActionResult AddImage([FromForm] Guid productId, IFormFile image)
        {
            if (image == null || image.Length == 0)
            {
                return BadRequest(new
                {
                    Status = 400,
                    message = "Image not provided"
                });
            }

            string folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "img"
            );

            Directory.CreateDirectory(folderPath);

            string fileName = $"{productId}.png";

            string filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                image.CopyTo(stream);
            }

            return Ok(new
            {
                Status = 200,
                message = "Image uploaded successfully",
                fileName = fileName
            });
        }




        [HttpDelete("delete-image/{productId}")]
        public IActionResult DeleteImage(Guid productId)
        {
            bool fileDeleted = _productImagesService
                .DeleteProductImageFromServer(productId);

            bool dbDeleted = _dbServis.DeleteProductImage(productId);

            if (fileDeleted)
            {
                return Ok(new
                {
                    Status = 200,
                    message = "Image record deleted successfully",
                    fileDeleted = fileDeleted
                });
            }

            return NotFound(new
            {
                Status = 404,
                message = "Image record not found",
                fileDeleted = fileDeleted
            });
        }

    }
}
