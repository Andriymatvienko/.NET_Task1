var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Матвієнко Андрій, група ІПЗ22-1");

app.Run();
