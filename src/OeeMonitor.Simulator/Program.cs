using OeeMonitor.Simulator;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddHttpClient("OeeApi", client =>
    client.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"] ?? throw new InvalidOperationException("Falta la configuracion de Api:BaseUrl."))
);

var host = builder.Build();
host.Run();
