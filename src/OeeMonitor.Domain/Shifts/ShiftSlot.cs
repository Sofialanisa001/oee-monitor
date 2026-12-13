using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Domain.Shifts;

public sealed record ShiftSlot(Shift Shift, DateOnly ShiftDate);