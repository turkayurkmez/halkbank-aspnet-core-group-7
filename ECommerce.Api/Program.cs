var builder = WebApplication.CreateBuilder(args);

//builder nesnesinin amacı, request, response vs gibi bileşenleri konfigüre edip bir context oluşturmak.


var app = builder.Build();

app.Run();

