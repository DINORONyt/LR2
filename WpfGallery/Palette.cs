using System.Windows.Media;

namespace WpfGallery;

public sealed record Tone(LocalizedText Label, string Rgb, SolidColorBrush Brush);

public sealed record ColorFamily(LocalizedText Label, IReadOnlyList<Tone> Tones)
{
    public SolidColorBrush Brush => Tones[5].Brush;
}

public static class Palette
{
    public static IReadOnlyList<ColorFamily> Create() =>
    [
        Make("PrimaryColor", "#243B53"),
        Make("AccentColor", "#126D83"),
        Make("SuccessColor", "#227548"),
        Make("ErrorColor", "#A33843"),
        Make("InfoColor", "#3D5C9B")
    ];

    private static ColorFamily Make(string nameKey, string hex)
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
            tones.Add(new Tone(LocalizedText.Shade(nameKey, index + 1), $"#{shade.R:X2}{shade.G:X2}{shade.B:X2}", brush));
        }

        return new ColorFamily(LocalizedText.FromResource(nameKey), tones);
    }

    private static byte Mix(byte start, byte end, double fraction) =>
        (byte)Math.Round(start + (end - start) * fraction);
}