namespace GuiaSimRacing.Domain.Enums;

[Flags]
public enum Platform
{
    None = 0,
    Pc = 1,
    Ps3 = 2,
    Ps4 = 4,
    Ps5 = 8,
    XboxOne = 16,
    XboxSeries = 32
}
