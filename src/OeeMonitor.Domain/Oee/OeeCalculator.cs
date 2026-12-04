namespace OeeMonitor.Domain.Oee;

public static class OeeCalculator
{
    public static OeeResult Calculate(OeeInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentOutOfRangeException.ThrowIfNegative(input.PlannedMinutes);
        ArgumentOutOfRangeException.ThrowIfNegative(input.DowntimeMinutes);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(input.IdealCycleMinutes);
        ArgumentOutOfRangeException.ThrowIfNegative(input.BadCount);
        ArgumentOutOfRangeException.ThrowIfNegative(input.TotalCount);

        // caso no data: NO hubo tiempo planificado
        if(input.PlannedMinutes == 0) return OeeResult.NoData();

        // calculos -> Disp (tiempo operando / tiempo planificado), rendimiento((ciclo ideal * piezas totales) / tiempo operando, calidad piezas buenas / piezas totales)

        double runMinutes = input.PlannedMinutes - input.DowntimeMinutes;
        int goodCount = Math.Max(0, input.TotalCount - input.BadCount);
        
        double availability = runMinutes / input.PlannedMinutes;
        double? performance = runMinutes > 0 ? input.IdealCycleMinutes * input.TotalCount / runMinutes : null;
        double? quality = input.TotalCount > 0 ? (double)goodCount / input.TotalCount : null;

        /* OEE = Disponibilidad × Rendimiento × Calidad = (Piezas buenas × Ciclo ideal) ÷ Tiempo planificado */
        double oee = goodCount * input.IdealCycleMinutes / input.PlannedMinutes;

        bool isSuspicious = runMinutes < 0 || performance > 1 || input.BadCount > input.TotalCount;

        return new OeeResult(isSuspicious, availability, performance, quality, oee);
    }
}