using Microsoft.AspNetCore.Mvc;
using CooperativeProcurement.Core.Services;
using CooperativeProcurement.WebAPI.Request;

namespace CooperativeProcurement.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PurchaseOrderController : ControllerBase
{
    private readonly PurchaseOrderService _service;

    public PurchaseOrderController(PurchaseOrderService service)
    {
        this._service = service;
    }

    [HttpGet]
    public IActionResult GetOrders() => Ok(this._service.GetOrders());

    [HttpGet("{id:guid}")]
    public IActionResult GetOrder(Guid id)
    {
        var order = this._service.GetOrder(id);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    public IActionResult PostOrder([FromBody] CreateOrderRequest request)
    {
        try
        {
            if (request.Items is null || request.Items.Any(item => item is null))
                return BadRequest(new { Message = "Укажите позиции заказа." });

            var items = request.Items.Select(i => new CreateOrderItem
            {
                Name = i.Name,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList();

            var id = this._service.CreateOrder(request.SupplierName, items);
            return Ok(new { Id = id });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpPatch("{id:guid}/status")]
    public IActionResult PatchStatus(Guid id, [FromBody] UpdateStatusRequest request)
    {
        try
        {
            this._service.UpdateStatus(id, request.Status);
            return Ok();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { Message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}
