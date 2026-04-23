namespace B2B.Api.DTOs;

public sealed record SubmitOrderRequest(IReadOnlyList<OrderLineRequest> Items);
