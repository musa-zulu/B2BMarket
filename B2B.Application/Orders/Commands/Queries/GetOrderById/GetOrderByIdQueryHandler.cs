using B2B.Application.Orders.Commands.DTOs;
using B2B.Domain.Exceptions;
using B2B.Domain.Orders;
using MediatR;

namespace B2B.Application.Orders.Commands.Queries.GetOrderById;

public sealed class GetOrderByIdQueryHandler(IOrderRepository _orderRepository) 
    : IRequestHandler<GetOrderByIdQuery, OrderDto>
{
    public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new OrderNotFoundException(request.OrderId);

        // Customers may only retrieve their own orders.
        if (!request.IsAdmin && order.CustomerRef != request.CallerCustomerRef)
            throw new UnauthorizedOrderAccessException(request.OrderId);

        var items = order.Items
            .Select(i => new OrderItemDto(
                i.ProductId,
                i.Quantity,
                i.UnitPrice.Amount,
                i.Quantity * i.UnitPrice.Amount))
            .ToList();

        return new OrderDto(
            order.Id,
            order.CustomerRef,
            order.CreatedDate,
            items,
            items.Sum(i => i.LineTotal));
    }
}