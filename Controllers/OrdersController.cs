using AngularDemoAPI.Services.Interfaces;
//using DevExtreme.AspNet.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AngularDemoAPI.Helpers;
using AngularDemoAPI.Services.Interfaces;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;

namespace AngularDemoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        /// <summary>
        /// Gets orders with full DevExtreme DataLoader support for server-side operations
        /// Supports: filtering, sorting, grouping, paging, and summaries
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetOrders([FromQuery] DataSourceLoadOptionsBase loadOptions)
        {
            try
            {
                // The DataSourceLoadOptions are automatically bound from query parameters
                // DevExtreme sends parameters like: skip, take, filter, sort, group, etc.
                var result = await _orderService.LoadOrdersAsync(loadOptions);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders");
                return StatusCode(500, new { message = "An error occurred while retrieving orders" });
            }
        }

        /// <summary>
        /// Alternative endpoint that returns IQueryable for direct DataLoader usage
        /// </summary>
        [HttpGet("queryable")]
        public IActionResult GetOrdersQueryable([FromQuery] DataSourceLoadOptionsBase loadOptions)
        {
            try
            {
                // Get IQueryable source
                var source = _orderService.GetOrdersQueryable();

                // Apply DevExtreme operations and return result
                var result = DataSourceLoader.Load(source, loadOptions);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders via IQueryable");
                return StatusCode(500, new { message = "An error occurred while retrieving orders" });
            }
        }
    }
}


