using System;

namespace ECommerce.Application.Exceptions;

public class EntityNotFoundException : Exception
{
   public EntityNotFoundException(string message = "Belirttiğiniz id'de bir veri bulunamadı" ):base(message)
   {
 
   }

}
