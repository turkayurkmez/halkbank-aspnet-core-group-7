using System;

namespace SolidDemo;

public class CreateProductScreenBefore
{
    //Soru: CreateProductScreen'ın sorumluluğu nedir?
    //Beklenen cevap: Kullanıcının girdiği değerleri almak ve yanıtlarını ekranda göstermek.
    //Şu an aldığınız yanıt: db'ye bağlanırım. Smtp'ye bağlanırım. Veritabanından da ben sorumluyum mail sunucusundan da...  

    public void AddNewProduct(string name, decimal price)
    {
        //bu satırlarda:
        /*
           1. db'ye bağlanılıyor.
           2. parametre değerleri Insert içerisine gömülüyor.
           3. Komut Execute ediliyor
           4. Db'den gelen sonuç denetleniyor.
           5. Her şey yolundaysa bilgi (email) gönderiliyor.
        */
    }

    public void SendEmail()
    {
        /*
          Bu satırlarda:
           1. SMTP ile mail sunucusuna bağlanıyor.
           2. Oturum açıyor.
           3. Mail gönderiyor...
        */
    }

    public void ChangeBackColor()
    {
        //Bu satırlar ise ekranın arka planını değiştiriyor!
    }
}

public class DbHelper
{
    public void ExecuteCommand()
    {

    }
}

public class EmailSender
{
    public void Send()
    {

    }
}

public class CreateProductScreenAfter
{
    public void Add(string name, decimal price)
    {
        //db'ye bekleme işi artık DbHelper nesnesinin sorumluluğu:
        DbHelper dbHelper = new DbHelper();
        dbHelper.ExecuteCommand();
    }

    public void SendEmail()
    {
        EmailSender emailSender = new EmailSender();
        emailSender.Send();
    }

    public void ChangeBackColor()
    {
        //Bu satırlar ise ekranın arka planını değiştiriyor!
    }

}
