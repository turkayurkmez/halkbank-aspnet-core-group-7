using System;

namespace ECommerce.Api.Options;

public class ShopSettingsOption
{
  /*
     "ShopSettings":{
      "Currency": "EUR",
      "MaxOrderItems":50
     }
  */
  //Dikkat: appsettings içindeki isimler ve tipler ile aynı. Yani burada bir type binding yapılacak!
  public string Currency { get; set; } = string.Empty;
  public int MaxOrderItems { get; set; }

  public const string ShopSettings = "ShopSettings";
}
