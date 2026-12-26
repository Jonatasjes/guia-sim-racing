using GuiaSimRacing.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GuiaSimRacing.Infrastructure.DataAccess.Configurations;

internal class ComponentConfiguration : IEntityTypeConfiguration<Component>
{
    public void Configure(EntityTypeBuilder<Component> builder)
    {
        builder.ToTable("Components");
        builder.UseTptMappingStrategy();

        builder.Property(component => component.Sku).HasMaxLength(60);
        builder.HasIndex(component => component.Sku).IsUnique();
        builder.Property(component => component.ComponentType).HasConversion<string>().HasMaxLength(20);
        builder.Property(component => component.Brand).HasMaxLength(60);
        builder.Property(component => component.Model).HasMaxLength(120);
        builder.Property(component => component.Series).HasMaxLength(60);
        builder.Property(component => component.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(component => component.WeightKg).HasPrecision(6, 2);
        builder.Property(component => component.ImageUrls).HasColumnType("text[]");
    }
}

internal class WheelBaseConfiguration : IEntityTypeConfiguration<WheelBase>
{
    public void Configure(EntityTypeBuilder<WheelBase> builder)
    {
        builder.ToTable("WheelBases");

        builder.Property(wheelBase => wheelBase.DriveType).HasConversion<string>().HasMaxLength(15);
        builder.Property(wheelBase => wheelBase.PeakTorqueNm).HasPrecision(5, 2);
        builder.Property(wheelBase => wheelBase.HoldingTorqueNm).HasPrecision(5, 2);
        builder.Property(wheelBase => wheelBase.QuickReleaseStandard).HasMaxLength(100);
        builder.Property(wheelBase => wheelBase.Cooling).HasConversion<string>().HasMaxLength(10);
    }
}

internal class SteeringWheelConfiguration : IEntityTypeConfiguration<SteeringWheel>
{
    public void Configure(EntityTypeBuilder<SteeringWheel> builder)
    {
        builder.ToTable("SteeringWheels");

        builder.Property(steeringWheel => steeringWheel.ItemType).HasConversion<string>().HasMaxLength(15);
        builder.Property(steeringWheel => steeringWheel.Shape).HasConversion<string>().HasMaxLength(15);
        builder.Property(steeringWheel => steeringWheel.GripMaterial).HasConversion<string>().HasMaxLength(20);
        builder.Property(steeringWheel => steeringWheel.ShiftPaddleSensor).HasConversion<string>().HasMaxLength(15);
        builder.Property(steeringWheel => steeringWheel.QuickReleaseStandard).HasMaxLength(100);
    }
}

internal class PedalConfiguration : IEntityTypeConfiguration<Pedal>
{
    public void Configure(EntityTypeBuilder<Pedal> builder)
    {
        builder.ToTable("Pedals");

        builder.Property(pedal => pedal.Composition).HasConversion<string>().HasMaxLength(25);
        builder.Property(pedal => pedal.ThrottleSensor).HasConversion<string>().HasMaxLength(15);
        builder.Property(pedal => pedal.BrakeSensor).HasConversion<string>().HasMaxLength(15);
        builder.Property(pedal => pedal.ClutchSensor).HasConversion<string>().HasMaxLength(15);
        builder.Property(pedal => pedal.BrakeMaxForceKg).HasPrecision(5, 1);
        builder.Property(pedal => pedal.LoadCellCapacityKg).HasPrecision(5, 1);
    }
}

internal class ShifterConfiguration : IEntityTypeConfiguration<Shifter>
{
    public void Configure(EntityTypeBuilder<Shifter> builder)
    {
        builder.ToTable("Shifters");

        builder.Property(shifter => shifter.ShifterType).HasConversion<string>().HasMaxLength(25);
        builder.Property(shifter => shifter.HPatternGears).HasMaxLength(10);
        builder.Property(shifter => shifter.SensorType).HasConversion<string>().HasMaxLength(15);
        builder.Property(shifter => shifter.Mechanism).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(shifter => shifter.CombinedWith)
            .WithMany()
            .HasForeignKey(shifter => shifter.CombinedWithId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

internal class HandbrakeConfiguration : IEntityTypeConfiguration<Handbrake>
{
    public void Configure(EntityTypeBuilder<Handbrake> builder)
    {
        builder.ToTable("Handbrakes");

        builder.Property(handbrake => handbrake.SensorType).HasConversion<string>().HasMaxLength(15);
        builder.Property(handbrake => handbrake.Orientation).HasConversion<string>().HasMaxLength(25);
        builder.Property(handbrake => handbrake.MaxForceKg).HasPrecision(5, 1);

        builder.HasOne(handbrake => handbrake.CombinedWith)
            .WithMany()
            .HasForeignKey(handbrake => handbrake.CombinedWithId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

internal class AccessoryConfiguration : IEntityTypeConfiguration<Accessory>
{
    public void Configure(EntityTypeBuilder<Accessory> builder)
    {
        builder.ToTable("Accessories");

        builder.Property(accessory => accessory.AccessoryType).HasConversion<string>().HasMaxLength(30);
    }
}

internal class CockpitConfiguration : IEntityTypeConfiguration<Cockpit>
{
    public void Configure(EntityTypeBuilder<Cockpit> builder)
    {
        builder.ToTable("Cockpits");

        builder.Property(cockpit => cockpit.CockpitType).HasConversion<string>().HasMaxLength(20);
        builder.Property(cockpit => cockpit.FrameMaterial).HasConversion<string>().HasMaxLength(15);
        builder.Property(cockpit => cockpit.ProfileSize).HasMaxLength(20);
        builder.Property(cockpit => cockpit.MaxTorqueNm).HasPrecision(5, 2);
        builder.Property(cockpit => cockpit.SeatType).HasConversion<string>().HasMaxLength(15);
        builder.Property(cockpit => cockpit.MaxUserWeightKg).HasPrecision(5, 1);
        builder.Property(cockpit => cockpit.LengthCm).HasPrecision(6, 1);
        builder.Property(cockpit => cockpit.WidthCm).HasPrecision(6, 1);
        builder.Property(cockpit => cockpit.HeightCm).HasPrecision(6, 1);
    }
}

internal class SeatConfiguration : IEntityTypeConfiguration<Seat>
{
    public void Configure(EntityTypeBuilder<Seat> builder)
    {
        builder.ToTable("Seats");

        builder.Property(seat => seat.SeatType).HasConversion<string>().HasMaxLength(15);
        builder.Property(seat => seat.CoverMaterial).HasMaxLength(60);
        builder.Property(seat => seat.ShellMaterial).HasMaxLength(60);
        builder.Property(seat => seat.SeatWidthCm).HasPrecision(5, 1);
        builder.Property(seat => seat.MaxUserWeightKg).HasPrecision(5, 1);
    }
}

internal class MonitorStandConfiguration : IEntityTypeConfiguration<MonitorStand>
{
    public void Configure(EntityTypeBuilder<MonitorStand> builder)
    {
        builder.ToTable("MonitorStands");

        builder.Property(stand => stand.MountStyle).HasConversion<string>().HasMaxLength(15);
        builder.Property(stand => stand.MaxScreenSizeInch).HasPrecision(4, 1);
        builder.Property(stand => stand.MaxLoadPerMonitorKg).HasPrecision(5, 1);
        builder.Property(stand => stand.VesaPatterns).HasMaxLength(60);
    }
}
