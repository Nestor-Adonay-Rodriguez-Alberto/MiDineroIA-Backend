namespace MiDineroIA_Backend.CrossCutting.Helpers;

/// <summary>
/// Hora de El Salvador (UTC-6 todo el año, sin horario de verano).
/// Usar para decidir el día o mes de una transacción; las fechas de auditoría siguen en UTC.
/// </summary>
public static class LocalClock
{
    private static readonly TimeSpan ElSalvadorOffset = TimeSpan.FromHours(-6);

    public static DateTime Now => DateTimeOffset.UtcNow.ToOffset(ElSalvadorOffset).DateTime;
}
