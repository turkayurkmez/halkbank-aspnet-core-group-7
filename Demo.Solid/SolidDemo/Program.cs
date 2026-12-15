using SolidDemo;

Console.WriteLine("Hello, World!");
/*
   SOLID prensipleri, gelecekte yapılması olası değişiklikleri minimum çabayla ve sistemi en az etkileyecek biçimde yapılmasını sağlar.

   Single Responsibility Principle: Her nesnenin sadece bir sorumluluğu vardır. Yani bir sınıfta değişiklik
    yapabilmeniz için sadece bir sebebiniz olmalı.

   Open/Closed Principle:Yeni bir özellik için, bir nesne gelişime AÇIK değişime KAPALI olmalıdır.

   Liskov's Substution Principle: İki sınıf arasında miras ilişkisi varsa, miras veren ile miras alan birbirlerinin yerine kullanılabiliyor olmalı. 
   Başka bir deyişle miras alan (derived) miras veren sınıfın (base) davranışını değiştirmemeli. Yani miras alabilmen için bu prensibe uymalısın.


  Interface Segregation Principle: Bir sınıf, bir interface'i implemente ediyorsa; o interface'den gelen tüm üyeleri çalıştırmak zorundadır.
   Eğer çalıştırmayacağı fonksiyon varsa; o fonksiyonlar başka interface'e ayrılmalıdır

   Dependency Inversion Principle:  Büyük sistem (mouse) küçük sisteme (pil) bağlı olmamalı. Bunun yerine küçük sistem büyük sisteme entegre edilmeli.



*/

OrderManagerBefore before = new OrderManagerBefore
{
     Customer = new Customer{ Card = CardType.Gold}
};

System.Console.WriteLine(before.GetDiscountedPrice(1000));

OrderManagerAfter after = new OrderManagerAfter
{
     Customer = new CustomerAfter{ Card = new Premium()}
};

System.Console.WriteLine(after.GetDiscountedPrice(1000));

var rect = Geometry.GetShape(5,10);
Console.WriteLine(rect.GetArea());