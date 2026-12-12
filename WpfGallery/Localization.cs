using System.ComponentModel;
using System.Globalization;
using System.Resources;

namespace WpfGallery;

public sealed class Localization : ObservableObject
{
    private static readonly ResourceManager Resources = new("WpfGallery.Strings", typeof(Localization).Assembly);
    private CultureInfo _culture = CultureInfo.GetCultureInfo("ru");

    public static Localization Instance { get; } = new();

    private Localization()
    {
        CultureInfo.CurrentUICulture = _culture;
    }

    public CultureInfo Culture => _culture;

    public string this[string key] =>
        Resources.GetString(key, _culture) ?? throw new InvalidOperationException($"Missing UI resource: {key}");

    public string Format(string key, params object[] arguments) => string.Format(_culture, this[key], arguments);

    public void SetEnglish(bool english)
    {
        var culture = CultureInfo.GetCultureInfo(english ? "en" : "ru");
        if (_culture.Equals(culture))
            return;

        _culture = culture;
        CultureInfo.CurrentUICulture = culture;
        Notify(nameof(Culture));
        Notify("Item[]");
    }
}

// Keeps the identity of a binding example (or palette label) while translating its display text.
public sealed class LocalizedText : ObservableObject
{
    private readonly Func<string> _getText;

    private LocalizedText(Func<string> getText, bool translate)
    {
        _getText = getText;
        if (translate)
            PropertyChangedEventManager.AddHandler(Localization.Instance, OnLanguageChanged, nameof(Localization.Culture));
    }

    public string Text => _getText();

    public static LocalizedText Literal(string text) => new(() => text, false);

    public static LocalizedText FromResource(string key, params object[] arguments) =>
        new(() => Localization.Instance.Format(key, arguments), true);

    public static LocalizedText Shade(string nameKey, int number) =>
        new(() => Localization.Instance.Format("ShadeName", Localization.Instance[nameKey], number), true);

    private void OnLanguageChanged(object? sender, PropertyChangedEventArgs args) => Notify(nameof(Text));
}