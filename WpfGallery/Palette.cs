using System.Windows.Media;

namespace WpfGallery;

public sealed record Tone(string Name, string Rgb, SolidColorBrush Brush);

public sealed record ColorFamily(string Name, IReadOnlyList<Tone> Tones)
{
    public SolidColorBrush Brush => Tones[5].Brush;
}

public static class Palette
{
    public static IReadOnlyList<ColorFamily> Create() =>
    [
        Make("Основной", "#243B53"),
        Make("Акцентный", "#126D83"),
        Make("Успех", "#227548"),
        Make("Ошибка", "#A33843"),
        Make("Информация", "#3D5C9B")
    ];

    private static ColorFamily Make(string name, string hex)
    {
        var baseColor = (Color)ColorConverter.ConvertFromString(hex);
        var tones = new List<Tone>();
        for (int index = 0; index < 10; index++)
        {
            var endpoint = index < 5 ? Colors.White : Colors.Black;
            double fraction = index < 5 ? (5 - index) * 0.15 : (index - 5) * 0.14;
            var shade = Color.FromRgb(
                Mix(baseColor.R, endpoint.R, fraction),
                Mix(baseColor.G, endpoint.G, fraction),
                Mix(baseColor.B, endpoint.B, fraction));
            var brush = new SolidColorBrush(shade);
            brush.Freeze();
            tones.Add(new Tone($"{name} {index + 1:00}", $"#{shade.R:X2}{shade.G:X2}{shade.B:X2}", brush));
        }

        return new ColorFamily(name, tones);
    }

    private static byte Mix(byte start, byte end, double fraction) =>
        (byte)Math.Round(start + (end - start) * fraction);
}