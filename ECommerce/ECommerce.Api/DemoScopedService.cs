using System;

namespace ECommerce.Api;

public class DemoScopedService
{
   private readonly ILogger<DemoScopedService> logger;
   public DemoScopedService(ILogger<DemoScopedService> logger)
   {
      this.logger = logger;
   }

   public void SayImWorking() => this.logger.LogInformation("Çalışıyorum...");
}
