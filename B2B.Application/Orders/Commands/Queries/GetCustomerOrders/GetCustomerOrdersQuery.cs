using B2B.Application.Orders.Commands.DTOs;
using MediatR;

namespace B2B.Application.Orders.Commands.Queries.GetCustomerOrders;

public sealed record GetCustomerOrdersQuery(string CustomerRef) : IRequest<List<OrderDto>>;
