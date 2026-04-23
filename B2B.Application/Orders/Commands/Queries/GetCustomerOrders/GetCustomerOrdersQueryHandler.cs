using B2B.Application.Orders.Commands.DTOs;
using B2B.Domain.Orders;
using MediatR;

namespace B2B.Application.Orders.Commands.Queries.GetCustomerOrders;

public sealed class GetCustomerOrdersQueryHandler(IOrderRepository orderRepository)
    : IRequestHandler<GetCustomerOrdersQuery, List<OrderDto>>
{
    public async Task<List<OrderDto>> Handle(
        GetCustomerOrdersQuery request,
        CancellationToken cancellationToken)
    {
        var orders = await orderRepository.GetByCustomerRefAsync(
            request.CustomerRef, cancellationToken);

        return orders.Select(o =>
        {
            var items = o.Items.Select(i => new OrderItemDto(
                i.ProductId,
                i.Quantity,
                i.UnitPrice.Amount,
                i.Quantity * i.UnitPrice.Amount)).ToList();

            return new OrderDto(
                o.Id,
                o.CustomerRef,
                o.CreatedDate,
                items,
                items.Sum(i => i.LineTotal));
        }).ToList();
    }
}
