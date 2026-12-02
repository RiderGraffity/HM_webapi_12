using HM_webapi_7.Model;
using HM_webapi_7.ModelDto;

namespace HM_webapi_7.ServicesInterfaces.Db
{
    public interface IDbServis
    {
        public List<ProductEntity> GetProducts();
        public bool AddProduct(ProductEntityDto product);
        public bool UpdateProduct(ProductEntity product);
        public bool DeleteProduct(Guid productId); 
        public bool AddProductImage(ProductImageEntityDto productImage);
        public bool DeleteProductImage(Guid productImageId); 


    }
}
