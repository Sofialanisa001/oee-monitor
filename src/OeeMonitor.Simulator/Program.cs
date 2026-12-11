using OeeMonitor.Simulator;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHttpClient("OeeApi", client =>
    client.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"] 
    ?? throw new InvalidOperationException("Falta la configuración de Api:BaseUrl."))
);

builder.Services.AddOptions<SimulatorOptions>()
    .Bind(builder.Configuration.GetSection(SimulatorOptions.SectionName))
    .Validate(o => o.Machines.Count > 0, "Simulator:Machines no puede estar vacío.")
    .Validate(o => o.SendEverySeconds > 0, "Simulator:SendEverySeconds debe ser mayor a 0.")
    .ValidateOnStart();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
