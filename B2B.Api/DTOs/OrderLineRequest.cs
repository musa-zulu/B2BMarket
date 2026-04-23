namespace B2B.Api.DTOs;

public sealed record OrderLineRequest(Guid ProductId, int Quantity);