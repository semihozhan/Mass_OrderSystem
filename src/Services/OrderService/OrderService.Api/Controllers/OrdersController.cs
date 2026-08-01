using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderService.Api.Contracts.Orders;
using OrderService.Application.Orders.CreateOrder;

namespace OrderService.Api.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(
    ISender sender)
    : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(
        typeof(CreateOrderResponse),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreateOrderResponse>> Create(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        CreateOrderCommand command = new(
            request.CustomerId,
            request.Currency,
            request.Items
                .Select(item =>
                    new CreateOrderItemCommand(
                        item.ProductId,
                        item.ProductName,
                        item.UnitPrice,
                        item.Quantity))
                .ToArray());

        CreateOrderResult result = await sender.Send(
            command,
            cancellationToken);

        CreateOrderResponse response = new(
            result.OrderId,
            result.CustomerId,
            result.TotalAmount,
            result.Currency,
            result.Status,
            result.CreatedAtUtc);

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                orderId = response.OrderId
            },
            response);
    }

    [HttpGet("{orderId:guid}")]
    public IActionResult GetById(Guid orderId)
    {
        /*
         * Bir sonraki aşamada GetOrderByIdQuery yazacağız.
         * Şimdilik CreatedAtAction endpoint'i geçerli olsun.
         */
        return Ok(new
        {
            OrderId = orderId,
            Message = "GetOrderById query will be implemented next."
        });
    }
}