using GuiaSimRacing.Domain.Enums;
using System.Globalization;
using System.Text;

namespace GuiaSimRacing.Application.UseCases.Catalog.Import.Spreadsheet;

/// <summary>
/// Converte os textos da planilha (em português) para os enums do domínio.
/// Também aceita o nome do próprio enum em inglês (ex.: "LoadCell").
/// </summary>
internal static class CatalogValueParser
{
    // Primeiro texto cadastrado para cada valor: é o que a exportação escreve na planilha.
    // Declarado antes de Aliases porque Map preenche este dicionário durante a inicialização.
    private static readonly Dictionary<Type, Dictionary<long, string>> Display = new();

    private static readonly Dictionary<Type, Dictionary<string, long>> Aliases = new()
    {
        [typeof(CatalogStatus)] = Map(("Ativo", CatalogStatus.Active), ("Descontinuado", CatalogStatus.Discontinued)),
        [typeof(WheelBaseDriveType)] = Map(
            ("Engrenagem", WheelBaseDriveType.Gear), ("Correia", WheelBaseDriveType.Belt),
            ("Direct Drive", WheelBaseDriveType.DirectDrive), ("Híbrido", WheelBaseDriveType.Hybrid)),
        [typeof(CoolingType)] = Map(("Ativo", CoolingType.Active), ("Passivo", CoolingType.Passive)),
        [typeof(MountType)] = Map(
            ("Grampo de mesa", MountType.DeskClamp), ("Inferior", MountType.Bottom),
            ("Frontal", MountType.Front), ("Lateral", MountType.Side)),
        [typeof(ConnectionType)] = Map(
            ("USB", ConnectionType.Usb), ("ViaWheelBase", ConnectionType.ViaWheelBase), ("Sem fio", ConnectionType.Wireless),
            ("Bluetooth", ConnectionType.Bluetooth), ("Via conjunto de pedais", ConnectionType.ViaPedalSet)),
        [typeof(SteeringWheelItemType)] = Map(
            ("Completo", SteeringWheelItemType.Complete), ("Somente aro", SteeringWheelItemType.RimOnly),
            ("Somente hub", SteeringWheelItemType.HubOnly)),
        [typeof(SteeringWheelShape)] = Map(
            ("Redondo", SteeringWheelShape.Round), ("Formato D", SteeringWheelShape.DShape),
            ("Fórmula", SteeringWheelShape.Formula), ("Borboleta (GT)", SteeringWheelShape.Butterfly), ("Borboleta", SteeringWheelShape.Butterfly)),
        [typeof(GripMaterial)] = Map(
            ("Couro", GripMaterial.Leather), ("Couro sintético", GripMaterial.SyntheticLeather), ("Camurça", GripMaterial.Suede),
            ("Silicone", GripMaterial.Silicone), ("Borracha", GripMaterial.Rubber)),
        [typeof(PaddleSensor)] = Map(
            ("Microswitch", PaddleSensor.Microswitch), ("Microinterruptor", PaddleSensor.Microswitch),
            ("Hall", PaddleSensor.Hall), ("Magnético", PaddleSensor.Magnetic)),
        [typeof(PedalComposition)] = Map(
            ("Acelerador/Freio/Embreagem", PedalComposition.ThrottleBrakeClutch), ("Acelerador/Freio", PedalComposition.ThrottleBrake),
            ("Acelerador", PedalComposition.Throttle), ("Freio", PedalComposition.Brake), ("Embreagem", PedalComposition.Clutch)),
        [typeof(PedalSensor)] = Map(
            ("Potenciômetro", PedalSensor.Potentiometer), ("Hall", PedalSensor.Hall), ("Célula de Carga", PedalSensor.LoadCell)),
        [typeof(ShifterType)] = Map(
            ("Câmbio H", ShifterType.HPattern), ("Sequencial", ShifterType.Sequential),
            ("Câmbio H/Sequencial", ShifterType.HPatternAndSequential)),
        [typeof(ShifterSensor)] = Map(
            ("Potenciômetro", ShifterSensor.Potentiometer), ("Hall", ShifterSensor.Hall), ("Magnético", ShifterSensor.Magnetic)),
        [typeof(ShifterMechanism)] = Map(("Mola", ShifterMechanism.Spring), ("Engrenagem planetária", ShifterMechanism.PlanetaryGear)),
        [typeof(HandbrakeSensor)] = Map(
            ("Potenciômetro", HandbrakeSensor.Potentiometer), ("Hall", HandbrakeSensor.Hall), ("Célula de Carga", HandbrakeSensor.LoadCell)),
        [typeof(HandbrakeOrientation)] = Map(
            ("Vertical", HandbrakeOrientation.Vertical), ("Horizontal", HandbrakeOrientation.Horizontal),
            ("Vertical/Horizontal", HandbrakeOrientation.VerticalAndHorizontal)),
        [typeof(AccessoryType)] = Map(
            ("Adaptador", AccessoryType.Adapter), ("Button box", AccessoryType.ButtonBox), ("Botão de emergência", AccessoryType.EmergencyStop),
            ("Placa de pedais", AccessoryType.PedalPlate), ("Painel", AccessoryType.Dashboard),
            ("Suporte de câmbio", AccessoryType.ShifterMount), ("Suporte de teclado", AccessoryType.KeyboardMount),
            ("Suporte de freio de mão", AccessoryType.HandbrakeMount), ("Suporte de banco", AccessoryType.SeatMount),
            ("Bandeja de PC/console", AccessoryType.PcConsoleTray), ("Expansão de telas", AccessoryType.ScreenExpansion),
            ("Suporte de fone e volante", AccessoryType.HeadsetWheelHolder), ("Porta-copo e celular", AccessoryType.CupPhoneHolder),
            ("Porta-fios", AccessoryType.CableOrganizer), ("Tablado", AccessoryType.Deck), ("Assoalho", AccessoryType.Floor),
            ("Upgrade de pedal", AccessoryType.PedalUpgrade), ("Suporte de base", AccessoryType.WheelBaseMount),
            ("Suporte de celular", AccessoryType.PhoneMount), ("Trava de cadeira", AccessoryType.ChairLock),
            ("Base de pedais", AccessoryType.PedalBase)),
        [typeof(ProductType)] = Map(
            ("Base de volante", ProductType.WheelBase), ("Volante", ProductType.SteeringWheel), ("Pedal", ProductType.Pedal),
            ("Câmbio", ProductType.Shifter), ("Freio de mão", ProductType.Handbrake), ("Acessório", ProductType.Accessory), ("Kit", ProductType.Kit),
            ("Cockpit", ProductType.Cockpit), ("Banco", ProductType.Seat), ("Suporte de monitor", ProductType.MonitorStand)),
        [typeof(TargetLevel)] = Map(
            ("Iniciante", TargetLevel.Beginner), ("Intermediário de entrada", TargetLevel.EntryIntermediate),
            ("Intermediário", TargetLevel.Intermediate), ("Avançado", TargetLevel.Advanced), ("Profissional", TargetLevel.Professional)),
        [typeof(Platform)] = Map(
            ("PC", Platform.Pc), ("PS3", Platform.Ps3), ("PS4", Platform.Ps4), ("PS4 Pro", Platform.Ps4), ("PS5", Platform.Ps5),
            ("Xbox One", Platform.XboxOne), ("Xbox Series X|S", Platform.XboxSeries), ("Xbox Series", Platform.XboxSeries)),
        [typeof(CompatibilityType)] = Map(
            ("Volante-Base", CompatibilityType.WheelToBase), ("Hub-Base", CompatibilityType.HubToBase), ("Aro-Hub", CompatibilityType.RimToHub),
            ("Pedal-Base", CompatibilityType.PedalToBase), ("Pedal-Pedal", CompatibilityType.PedalToPedal),
            ("Câmbio-Base", CompatibilityType.ShifterToBase), ("FreioDeMão-Base", CompatibilityType.HandbrakeToBase),
            ("Adaptador-Base", CompatibilityType.AdapterToBase), ("Acessório-Base", CompatibilityType.AccessoryToBase),
            ("Base-Cockpit", CompatibilityType.BaseToCockpit), ("Pedal-Cockpit", CompatibilityType.PedalToCockpit),
            ("Câmbio-Cockpit", CompatibilityType.ShifterToCockpit), ("FreioDeMão-Cockpit", CompatibilityType.HandbrakeToCockpit),
            ("Banco-Cockpit", CompatibilityType.SeatToCockpit), ("Monitor-Cockpit", CompatibilityType.MonitorStandToCockpit),
            ("Acessório-Cockpit", CompatibilityType.AccessoryToCockpit), ("Acessório-Monitor", CompatibilityType.AccessoryToMonitorStand),
            ("Acessório-Banco", CompatibilityType.AccessoryToSeat), ("Acessório-Pedal", CompatibilityType.AccessoryToPedal)),
        [typeof(CockpitType)] = Map(
            ("Suporte de volante", CockpitType.WheelStand), ("Tubular", CockpitType.Tubular),
            ("Perfil de alumínio", CockpitType.AluminumProfile), ("Chapa de aço", CockpitType.SteelSheet)),
        [typeof(FrameMaterial)] = Map(("Aço", FrameMaterial.Steel), ("Alumínio", FrameMaterial.Aluminum), ("Ferro", FrameMaterial.Iron)),
        [typeof(SeatType)] = Map(("Reclinável", SeatType.Reclining), ("Fixo", SeatType.Fixed)),
        [typeof(MonitorMountStyle)] = Map(("No cockpit", MonitorMountStyle.OnCockpit), ("De chão", MonitorMountStyle.FloorStanding)),
        [typeof(ConnectionMode)] = Map(
            ("Direto", ConnectionMode.Direct), ("ViaBase", ConnectionMode.ViaBase), ("Adaptador", ConnectionMode.Adapter), ("USB", ConnectionMode.Usb)),
    };

    public static bool TryParse<TEnum>(string text, out TEnum value) where TEnum : struct, Enum
    {
        var key = Normalize(text);

        if (Aliases.TryGetValue(typeof(TEnum), out var aliases) && aliases.TryGetValue(key, out var number))
        {
            value = (TEnum)Enum.ToObject(typeof(TEnum), number);
            return true;
        }

        var compact = text.Replace(" ", string.Empty).Replace("-", string.Empty);

        if (compact.All(char.IsLetter) && Enum.TryParse(compact, ignoreCase: true, out value) && Enum.IsDefined(value))
            return true;

        value = default;
        return false;
    }

    /// <summary>Lê uma lista separada por ";" ou "," e junta os valores num enum [Flags].</summary>
    public static bool TryParseFlags<TEnum>(string text, out TEnum value, out string? invalidItem) where TEnum : struct, Enum
    {
        long combined = 0;

        foreach (var item in text.Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (TryParse<TEnum>(item, out var parsed) == false)
            {
                value = default;
                invalidItem = item;
                return false;
            }

            combined |= Convert.ToInt64(parsed);
        }

        value = (TEnum)Enum.ToObject(typeof(TEnum), combined);
        invalidItem = null;
        return true;
    }

    /// <summary>
    /// O valor como texto da planilha, em português (ex.: LoadCell vira "Célula de Carga").
    /// Sem texto cadastrado, usa o nome do enum, que a importação também aceita.
    /// </summary>
    public static string ToText<TEnum>(TEnum value) where TEnum : struct, Enum
    {
        return Display.TryGetValue(typeof(TEnum), out var texts) && texts.TryGetValue(Convert.ToInt64(value), out var text)
            ? text
            : value.ToString();
    }

    /// <summary>Um enum [Flags] como lista separada por vírgula (ex.: "PC, PS5"). Nenhum valor vira texto vazio.</summary>
    public static string FlagsToText<TEnum>(TEnum flags) where TEnum : struct, Enum
    {
        return string.Join(", ", Enum.GetValues<TEnum>()
            .Where(flag => Convert.ToInt64(flag) != 0 && flags.HasFlag(flag))
            .Select(ToText));
    }

    private static Dictionary<string, long> Map<TEnum>(params (string Text, TEnum Value)[] items) where TEnum : struct, Enum
    {
        var texts = new Dictionary<long, string>();

        foreach (var (text, value) in items)
            texts.TryAdd(Convert.ToInt64(value), text);

        Display[typeof(TEnum)] = texts;

        return items.ToDictionary(item => Normalize(item.Text), item => Convert.ToInt64(item.Value));
    }

    private static string Normalize(string text)
    {
        var decomposed = text.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        var previousWasSpace = false;

        foreach (var character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
                continue;

            if (char.IsWhiteSpace(character))
            {
                if (previousWasSpace == false)
                    builder.Append(' ');

                previousWasSpace = true;
                continue;
            }

            builder.Append(character);
            previousWasSpace = false;
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }
}
