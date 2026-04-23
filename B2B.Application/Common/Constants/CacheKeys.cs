namespace B2B.Application.Common.Constants;

public static class CacheKeys
{
    public static string Product(Guid id) => $"product:{id}";
    public static string ProductBrowse(string key) => $"products:browse:{key}";
    public const string ProductBrowsePrefix = "products:browse:";
}
