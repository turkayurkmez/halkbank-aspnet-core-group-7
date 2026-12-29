namespace ECommerce.Tests.IntegrationTests.Infrastructure;

public static class TestData
{
    public const int ToyCategoryId = 1;
    public const int ComputerCategoryId = 2;
    public const int EmptyCategoryId = 3; //ürünü olmayan kategori

    public const int ToyProductId = 1;
    public const int ComputerProductId = 2;
    public const int ProductCount = 2;

    public const int MissingId = 999;

    //InMemoryUserService içindeki hazır kullanıcı
    public const string AdminEmail = "admin@local.shop";
    public const string Password = "Pass!123";
}
