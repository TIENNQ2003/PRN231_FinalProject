using AutoMapper;
using BusinessObject.DTO.Product;
using BusinessObject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Repositories.Products;

namespace TratieShopAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : BaseController
    {
        private readonly IMapper _mapper;
        private readonly IProductRepository _repository = new ProductRepository();

        public ProductsController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ProductViewModel>>> GetProducts()
        {
            var products = await _repository.GetProductsAsync();
            return Ok(products);
        }
        [HttpGet("GetNewestProducts")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ProductViewModel>>> GetNewestProducts()
        {
            var products = await _repository.GetNewestProduct();
            return Ok(products);
        }
        [HttpGet("GetSaleProducts")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ProductViewModel>>> GetSaleProducts()
        {
            var products = await _repository.GetSaleProduct();
            return Ok(products);
        }
        [HttpGet("GetRelatedProducts")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ProductViewModel>>> GetRelatedProducts(int productId)
        {
            var products = await _repository.GetRelatedProducts(productId);
            return Ok(products);
        }



        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<ProductViewModel>> GetProductById(int id)
        {
            var product = await _repository.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<int>> PostProduct(CreateProductRequest request)
        {
            var createProduct = _mapper.Map<Product>(request);
            var product =await _repository.SaveProductAsync(createProduct);
            return Ok(product);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _repository.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            await _repository.DeleteProductAsync(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateProduct(int id, UpdateProductRequest request)
        {
            var existingProduct = await _repository.GetProductByIdAsync(id);
            if (existingProduct == null) return NotFound();

            var updateProduct = _mapper.Map<Product>(request);
            await _repository.UpdateProductAsync(updateProduct);
            return NoContent();
        }
    }
}
