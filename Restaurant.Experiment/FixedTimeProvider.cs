namespace Restaurant.Experiment;

// Uvek sreda 16.12.2026. u 12:00, da bi "petak" i "sutra" u svakom merenju značili isto.
// Zona je UTC, pa je lokalno vreme 12:00 na svakom računaru.
public class FixedTimeProvider : TimeProvider
{
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

    public override DateTimeOffset GetUtcNow()
    {
        return new DateTimeOffset(2026, 12, 16, 12, 0, 0, TimeSpan.Zero);
    }
}
