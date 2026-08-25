using BusinessLayerPerfume;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PerfumeStore.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductController(ProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
        {
            return Ok(await _productService.GetAll());
        }

        [HttpGet("{id:int}", Name = "GetProductById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            if (id < 1)
                return BadRequest($"Not accepted id = {id}");

            var product = await _productService.GetByID(id);
            if (product == null)
                return NotFound($"Product with id = {id} not found");

            return Ok(product);
        }

        [HttpGet("by-name/{name}", Name = "GetProductByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductDto>> GetByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Not accepted name");

            var product = await _productService.Find(name);
            if (product == null)
                return NotFound($"Product with name = {name} not found");

            return Ok(product);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductDto>> Add(ProductDto productDto)
        {
            if (productDto == null || productDto.Category==null)
                return BadRequest("Not accepted product or category");

            var product = await _productService.Add(productDto.Name, productDto.Description, productDto.Category.CategoryId);
            if (product == null)
                return BadRequest("Failed to add product");

            return Ok(product);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductDto>> Update(int id, ProductDto productDto)
        {
            if(id < 1 || productDto ==null || productDto.Category==null)
                return BadRequest($"Failed to update product with id = {id}");

            var product = await _productService.Update(id, productDto.Name, productDto.Description, productDto.Category.CategoryId);
            if (product == null)
                return BadRequest($"Failed to update product with id = {id}");

            return Ok(product);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Deactivate(int id)
        {
            if (id < 1)
                return BadRequest($"Not accepted id = {id}");

            var result = await _productService.Deactivate(id);
            if (!result)
                return NotFound($"Product with id = {id} not found");

            return Ok($"Product with id = {id} deactivated successfully");
        }

        [HttpPut("{id:int}/reactivate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Reactivate(int id)
        {
            if (id < 1)
                return BadRequest($"Not accepted id = {id}");

            var result = await _productService.Deactivate(id);
            if (!result)
                return NotFound($"Product with id = {id} not found");

            return Ok($"Product with id = {id} reactivated successfully");
        }

        [HttpPost("{productId:int}/images")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductImageDto>> AddImage(int productId, ProductImageDto productImageDto)
        {
            if(productImageDto == null)
                return BadRequest("Failed to add image");

            var image = await _productService.AddImage(productId, productImageDto.Url, productImageDto.IsMain);
            if (image == null)
                return BadRequest("Failed to add image");

            return Ok(image);
        }

        [HttpDelete("images/{imageId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteImage(int imageId)
        {
            if(imageId < 1)
                return BadRequest($"Not Accepted id = {imageId}");
            var result = await _productService.DeleteImage(imageId);
            if (!result)
                return NotFound($"Image with id = {imageId} not found");

            return Ok("Image deleted successfully");
        }

        [HttpPost("{productId:int}/variants")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductVariantDto>> AddVariant(int productId, ProductVariantDto productVariantDto)
        {
            if (productId < 1 || productVariantDto==null)
                return BadRequest($"Not Accepted id = {productId}..");
            var variant = await _productService.AddVariant(productId, productVariantDto.AttributesJson, productVariantDto.Price, productVariantDto.StockQuantity);
            if (variant == null)
                return BadRequest("Failed to add variant");

            return Ok(variant);
        }

        [HttpPut("variants/{variantId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductVariantDto>> UpdateVariant(int variantId, ProductVariantDto productVariantDto)
        {
            if (variantId < 1 || productVariantDto == null)
                return BadRequest($"Not Accepted Id = {variantId}");

            var variant = await _productService.UpdateVariant(variantId, productVariantDto.Price, productVariantDto.StockQuantity);
            if (variant == null)
                return NotFound($"Variant with id = {variantId} not found");

            return Ok(variant);
        }

        [HttpPut("variants/{variantId:int}/deactivate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeactivateVariant(int variantId)
        {
            if(variantId < 1)
                return BadRequest($"Not Accepted Id = {variantId}");

            var result = await _productService.DeactivateVariant(variantId);
            if (!result)
                return NotFound($"Variant with id = {variantId} not found");

            return Ok("Variant deactivated successfully");
        }

        [HttpPut("variants/{variantId:int}/reactivate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> ReactivateVariant(int variantId)
        {
            if (variantId < 1)
                return BadRequest($"Not Accepted Id = {variantId}");

            var result = await _productService.ReactivateVariant(variantId);
            if (!result)
                return NotFound($"Variant with id = {variantId} not found");

            return Ok("Variant reactivated successfully");
        }

        [HttpPut("{id:int}/activate")]
        public async Task<ActionResult> Activate(int id)
        {
            var result = await _productService.Activate(id);
            if (!result) return NotFound($"Product with id = {id} not found");
            return Ok("Product activated successfully");
        }

        [HttpPut("variants/{variantId:int}/activate")]
        public async Task<ActionResult> ActivateVariant(int variantId)
        {
            var result = await _productService.ActivateVariant(variantId);
            if (!result) return NotFound($"Variant with id = {variantId} not found");
            return Ok("Variant activated successfully");
        }
    }


   
    
}
