using BusinessLayerPerfume;
using DataLayerPerfume.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PerfumeStore.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrderController(OrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll()
        {
            return Ok(await _orderService.GetAll());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderDto>> GetById(int id)
        {
            if (id < 1)
                return BadRequest($"Not accepted id = {id}");

            var order = await _orderService.GetById(id);
            if (order == null)
                return NotFound($"Order with id = {id} not found");

            return Ok(order);
        }

        [HttpPost("checkout")]
        public async Task<ActionResult<OrderDto>> CheckOut([FromBody] CheckOutRequest request)
        {
            if (request == null || request.CartId < 1)
                return BadRequest("Not accepted cart id");

            var order = await _orderService.CheckOut(request.CartId);
            if (order == null)
                return BadRequest("Checkout failed — cart may be empty or stock insufficient");

            return Ok(order);
        }

        [HttpPut("{id:int}/status")]
        public async Task<ActionResult<OrderDto>> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest request)
        {
            var order = await _orderService.UpdateStatus(id, request.Status);
            if (order == null)
                return NotFound($"Order with id = {id} not found");

            return Ok(order);
        }
    }

    public class UpdateOrderStatusRequest
    {
        public enOrderStatus Status { get; set; }
    }
    public class CheckOutRequest
    {
        public int CartId { get; set; }
    }
}
