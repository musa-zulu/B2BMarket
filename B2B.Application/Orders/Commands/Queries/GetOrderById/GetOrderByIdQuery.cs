using B2B.Application.Orders.Commands.DTOs;
using MediatR;

namespace B2B.Application.Orders.Commands.Queries.GetOrderById;

public sealed record GetOrderByIdQuery(
    Guid OrderId,
    string CallerCustomerRef,
    bool IsAdmin) : IRequest<OrderDto>;
