namespace B2B.Domain.Exceptions;

public sealed class DuplicateSkuException(string sku) 
    : DomainException($"A product with SKU '{sku}' already exists.")
{   
}