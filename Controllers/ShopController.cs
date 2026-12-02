using HM_webapi_7.ServicesInterfaces.Db;
using Microsoft.AspNetCore.Mvc;
using HM_webapi_7.Model;
using AutoMapper;
using HM_webapi_7.ModelDto;
namespace HM_webapi_7.Controllers
{
    [ApiController]
    [Route("api")] 
    public class ShopController : ControllerBase
    {
        private readonly IDbServis _dbServis; 

        public ShopController(IDbServis dbServis)
        {
            _dbServis = dbServis;
        }

        [HttpGet("get-products")]
        public IActionResult GetProducts()
        {
                return Ok(new
                {
                    Status = 200,
                    data = _dbServis.GetProducts(),
                    message = "All is ok"
                }); 
        }

        [HttpPost("add-product")]
        public IActionResult AddProduct([FromBody] ProductEntityDto product)
        {
                if(_dbServis.AddProduct(product))
                {
                    return Ok(new
                    {
                        Status = 200,  
                        message = "Product added successfully"
                    }); 
                }else
                {
                    return BadRequest(new
                    {
                        Status = 400,
                        message = "Failed to add product"
                    }); 
                }
        }

        [HttpPost("update-product")]
        public IActionResult UpdateProduct([FromBody] ProductEntity product)
        {
                if (_dbServis.UpdateProduct(product))
                {
                    return Ok(new
                    {
                        Status = 200,
                        message = "Product updated successfully"
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        Status = 400,
                        message = "Failed to update product"
                    });
                }
        }

        [HttpDelete("delete-product/{productId}")]
        public IActionResult DeleteProduct( Guid productId)
        {
                if (_dbServis.DeleteProduct(productId))
                {
                    return Ok(new
                    {
                        Status = 200,
                        message = "Product deleted successfully"
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        Status = 400,
                        message = "Failed to delete product"
                    });
            }
        }
    }
}
