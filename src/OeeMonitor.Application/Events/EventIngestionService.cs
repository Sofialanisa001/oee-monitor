using Microsoft.Extensions.Logging;

using OeeMonitor.Domain.Entities;
using OeeMonitor.Domain.Enums;

namespace OeeMonitor.Application.Events;

public sealed class EventIngestionService
{
    public const int MaxBatchSize = 1000;

    private readonly IEventIngestionStore _store;
    private readonly ILogger<EventIngestionService> _logger;

    public EventIngestionService(IEventIngestionStore store, ILogger<EventIngestionService> logger)
    {
        _store = store;
        _logger = logger;
    }

    public async Task<IngestEventsResult> IngestAsync(IngestEventsRequest request, CancellationToken cancellationToken)
    {
        var events = request.Events;
        var receivedAt = DateTimeOffset.UtcNow;

        var machineCodes = events
            .Select(e => e.MachineCode)
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Distinct()
            .ToList();

        var skus = events
            .Select(e => e.ProductSku)
            .OfType<string>()
            .Where(sku => !string.IsNullOrWhiteSpace(sku))
            .Distinct()
            .ToList();

        var sourceEventIds = events
            .Select(e => e.SourceEventId)
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList();

        // 3 consultas por lote
        var machines = await _store.GetMachinesByCodeAsync(machineCodes, cancellationToken);
        var products = await _store.GetProductIdsBySkuAsync(skus, cancellationToken);
        var existingIds = await _store.GetExistingSourceEventIdsAsync(sourceEventIds, cancellationToken);

        var toInsert = new List<MachineEvent>();
        var rejected = new List<RejectedEvent>();
        var seenInBatch = new HashSet<Guid>();
        var duplicates = 0;

        for (int i = 0; i < events.Count; i++)
        {
            var dto = events[i];
            var error = Validate(dto);

            if (error is not null)
            {
                rejected.Add(new RejectedEvent(i, dto.SourceEventId, error));
                continue;
            }

            // duplicado contra la base o dentro del mismo lote
            if (existingIds.Contains(dto.SourceEventId) || !seenInBatch.Add(dto.SourceEventId))
            {
                duplicates++;
                continue;
            }

            if (!machines.TryGetValue(dto.MachineCode, out var machine))
            {
                rejected.Add(new RejectedEvent(i, dto.SourceEventId, $"Unknown machine code '{dto.MachineCode}'"));
                continue;
            }

            int? productId = null;
            if (dto.ProductSku is not null)
            {
                if (!products.TryGetValue(dto.ProductSku, out var foundProductId))
                {
                    rejected.Add(new RejectedEvent(i, dto.SourceEventId, $"Unknown product SKU '{dto.ProductSku}'"));
                    continue;
                }
                productId = foundProductId;
            }

            // se guarda igual
            if (!machine.IsActive)
            {
                _logger.LogWarning("Event {SourceEventId} received for inactive machine {MachineCode}", dto.SourceEventId, dto.MachineCode);
            }

            toInsert.Add(new MachineEvent
            {
                SourceEventId = dto.SourceEventId,
                MachineId = machine.Id,
                OccurredAt = dto.OccurredAt.ToUniversalTime(),
                Type = dto.Type,
                Quantity = dto.Quantity,
                ProductId = productId,
                ReceivedAt = receivedAt
            });
        }

        if (toInsert.Count > 0)
        {
            await _store.AddEventsAsync(toInsert, cancellationToken);
        }

        return new IngestEventsResult(events.Count, toInsert.Count, duplicates, rejected);
    }

    private static string? Validate(MachineEventDto dto)
    {
        if (dto.SourceEventId == Guid.Empty) return "SourceEventId is required";
        if (string.IsNullOrWhiteSpace(dto.MachineCode)) return "MachineCode is required";
        if (dto.OccurredAt == default) return "OccurredAt is required";

        var needsQuantity = dto.Type is MachineEventType.Produced or MachineEventType.Rejected;
        if (needsQuantity && dto.Quantity is null or <= 0) return $"Quantity must be greater than 0 for {dto.Type}";
        if (!needsQuantity && dto.Quantity is not null) return $"Quantity is not allowed for {dto.Type}";

        var needsProduct = dto.Type == MachineEventType.ProductChanged;
        if (needsProduct && string.IsNullOrWhiteSpace(dto.ProductSku)) return "ProductSku is required for ProductChanged";
        if (!needsProduct && dto.ProductSku is not null) return $"ProductSku is not allowed for {dto.Type}";

        return null;
    }

}