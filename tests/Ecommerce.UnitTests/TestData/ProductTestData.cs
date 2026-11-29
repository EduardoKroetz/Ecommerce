namespace Ecommerce.UnitTests.TestData;

public static class ProductTestData
{
    public static Product Create(
        int sellerId = 1,
        string name = "Test Product",
        string description = "Test description",
        decimal price = 10.0m,
        int stockBalance = 100,
        DateTime createdAt = default) => new(sellerId, name, description, price, stockBalance, createdAt);
}
