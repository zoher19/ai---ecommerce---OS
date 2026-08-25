using BusinessLayerPerfume;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PerfumeStore.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly CartService _cartService;

        public CartController(CartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CartDto>>> GetAll()
        {
            return Ok(await _cartService.GetAll());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CartDto>> GetById(int id)
        {
            if (id < 1)
                return BadRequest($"Not accepted id = {id}");

            var cart = await _cartService.GetById(id);
            if (cart == null)
                return NotFound($"Cart with id = {id} not found");

            return Ok(cart);
        }

        [HttpGet("by-user/{userId:int}")]
        public async Task<ActionResult<CartDto>> GetByUserId(int userId)
        {
            if (userId < 1)
                return BadRequest($"Not accepted userId = {userId}");

            var cart = await _cartService.GetByUserId(userId);
            if (cart == null)
                return NotFound($"Cart for user id = {userId} not found");

            return Ok(cart);
        }

        [HttpPost("items")]
        public async Task<ActionResult<CartItemDto>> AddItem([FromBody] AddCartItemRequest request)
        {
            var item = await _cartService.AddItem(request.CartId, request.VariantId, request.Quantity);
            if (item == null)
                return BadRequest("Failed to add item to cart");

            return Ok(item);
        }

        [HttpPut("items/{cartItemId:int}")]
        public async Task<ActionResult<CartItemDto>> UpdateItemQuantity(int cartItemId, [FromBody] UpdateQuantityRequest request)
        {
            var item = await _cartService.UpdateItem(cartItemId, request.Quantity);
            if (item == null)
                return BadRequest($"Failed to update item id = {cartItemId}");

            return Ok(item);
        }

        [HttpDelete("items/{cartItemId:int}")]
        public async Task<ActionResult> DeleteItem(int cartItemId)
        {
            var result = await _cartService.DeleteItem(cartItemId);
            if (!result)
                return NotFound($"Cart item with id = {cartItemId} not found");

            return Ok("Item removed from cart successfully");
        }
    }

    public class AddCartItemRequest
    {
        public int CartId { get; set; }
        public int VariantId { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateQuantityRequest
    {
        public int Quantity { get; set; }
    }
}
