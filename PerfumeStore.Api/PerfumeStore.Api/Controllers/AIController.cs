using BusinessLayerPerfume;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PerfumeStore.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AIController : ControllerBase
    {
        private readonly AIService _aiService;
        private readonly ProductService _productService;

        public AIController(ProductService productService, AIService aiService)
        {
            _productService = productService;
            _aiService = aiService;
        }

        [HttpPost("generate-description")]
        public async Task<ActionResult<string>> GenerateDescription([FromBody] GenerateDescriptionRequest request)
        {
            try
            {
                var description = await _aiService.GenerateProductDescription(request.ProductName, request.Keywords);
                return Ok(description);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"AI generation failed: {ex.Message}");
            }
        }
    }
    public class GenerateDescriptionRequest
    {
        public string ProductName { get; set; } = string.Empty;
        public string Keywords { get; set; } = string.Empty;
    }
}
