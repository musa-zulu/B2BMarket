using B2B.Application.Orders.Commands.DTOs;
using MediatR;

namespace B2B.Application.Orders.Commands.SubmitOrder.SubmitOrderCommand;
public sealed record SubmitOrderCommand(
    string CustomerRef,
    IReadOnlyList<OrderLineItem> Items) : IRequest<Guid>;