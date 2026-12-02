using System.ComponentModel.DataAnnotations;
namespace HM_webapi_7.ModelDto
{
    public class ProductImageEntityDto
    {
        [Required]
        public Guid ProductId { get; set; }
        
        [Required]
        [MaxLength(200)]
        [MinLength(2)]
        public string ImageUrl { get; set; }

        public ProductImageEntityDto(Guid productId, string imageUrl)
        {

            ProductId = productId;
            ImageUrl = imageUrl;
        }
    }
}
