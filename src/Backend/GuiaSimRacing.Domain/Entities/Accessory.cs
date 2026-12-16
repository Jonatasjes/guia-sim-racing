using GuiaSimRacing.Domain.Enums;

namespace GuiaSimRacing.Domain.Entities;

public class Accessory : Component
{
    public Accessory() : base(ComponentType.Accessory)
    {
    }

    public AccessoryType AccessoryType { get; set; }
}
