using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

using Microsoft.Extensions.Options;

using OeeMonitor.Simulator.Contracts;

namespace OeeMonitor.Simulator;

public sealed class Worker : BackgroundService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly ILogger<Worker> _logger;
    private readonly SimulatorOptions _options;
    private readonly IHttpClientFactory _httpClientFactory;

    public Worker(ILogger<Worker> logger, IHttpClientFactory httpClientFactory, IOptions<SimulatorOptions> options)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var client = _httpClientFactory.CreateClient("OeeApi");
        var machines = _options.Machines.Select(code => new SimulatedMachine(code)).ToList();
        // si la API no responde los eventos se quedan aquí y se reintentan en el siguiente envío
        var pending = new List<MachineEventDto>();
        var seconds = 0;

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTimeOffset.UtcNow;
            foreach (var machine in machines)
            {
                pending.AddRange(machine.Tick(now, Random.Shared));
            }

            seconds++;
            if (seconds % _options.SendEverySeconds == 0 && pending.Count > 0)
            {
                var sent = await TrySendAsync(client, pending, stoppingToken);
                if (sent)
                {
                    pending.Clear();
                }
            }

            await Task.Delay(1000, stoppingToken);
        }
    }

    private async Task<bool> TrySendAsync(HttpClient client, List<MachineEventDto> events, CancellationToken ct)
    {
        try
        {
            var response = await client.PostAsJsonAsync("api/events/batch", new IngestEventsRequest(events), JsonOptions, ct);
            var body = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("La API respondió {Status}: {Body}", (int)response.StatusCode, body);
                return false;
            }

            _logger.LogInformation("Lote enviado ({Count} eventos): {Body}", events.Count, body);
            return true;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning("No se pudo contactar la API, se reintenta en el siguiente envío: {Message}", ex.Message);
            return false;
        }
    }
}