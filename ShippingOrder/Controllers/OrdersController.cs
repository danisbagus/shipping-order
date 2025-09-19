using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShippingOrder.Data;
using ShippingOrder.Models.Dtos;
using ShippingOrder.Models.Entities;

namespace ShippingOrder.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDBContext dBContext;

        public OrdersController(ApplicationDBContext dBContext)
        {
            this.dBContext = dBContext;
        }
        [HttpGet]
        public IActionResult GetOrders()
        {
            var orders = dBContext.Orders
                .Include(o => o.OriginPort)
                .Include(o => o.DestinationPort)
                .ToList();

            return Ok(orders);
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetOrderById(Guid id)
        {
            var order = dBContext.Orders
                .Include(o => o.OriginPort)
                .Include(o => o.DestinationPort)
                .FirstOrDefault(o => o.Id == id);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }

        [HttpPost]
        public IActionResult CreateOrder(CreateOrderDto createOrderDto)
        {
            var orderEntity = new Order()
            {
                ReceiverName = createOrderDto.ReceiverName,
                SenderName = createOrderDto.SenderName,
                DestinationPortId = createOrderDto.DestinationPortId,
                OriginPortId = createOrderDto.OriginPortId,
                Status = Models.Enums.ShippingStatus.Pending,
            };
            
            var order = dBContext.Orders.Add(orderEntity).Entity;
            dBContext.SaveChanges();
           
            return Ok(order);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateOrder(Guid id, UpdateOrderDto updateOrderDto)
        {
            var existingOrder = dBContext.Orders.Find(id);
            if (existingOrder == null)
            {
                return NotFound();
            }
            existingOrder.ReceiverName = updateOrderDto.ReceiverName;
            existingOrder.SenderName = updateOrderDto.SenderName;
            existingOrder.DestinationPortId = updateOrderDto.DestinationPortId;
            existingOrder.OriginPortId = updateOrderDto.OriginPortId;
            dBContext.SaveChanges();
            return Ok(existingOrder);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteOrder(Guid id)
        {
            var existingOrder = dBContext.Orders.Find(id);
            if (existingOrder == null)
            {
                return NotFound();
            }
            dBContext.Orders.Remove(existingOrder);
            dBContext.SaveChanges();
            return Ok();
        }
    }
}
