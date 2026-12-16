namespace GuiaSimRacing.Domain.Enums;

[Flags]
public enum ConnectionType
{
    None = 0,
    Usb = 1,
    ViaWheelBase = 2,
    Wireless = 4,
    Bluetooth = 8,
    ViaPedalSet = 16
}
