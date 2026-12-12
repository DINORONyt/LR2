using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;

namespace WpfGallery;

public sealed class GalleryViewModel : ObservableObject
{
    private static readonly string[] ThemeNames = ["Светлая", "Песочная", "Серая"];
    private static readonly Brush[] Surfaces = [Brushes.WhiteSmoke, Brushes.OldLace, Brushes.Gainsboro];
    private static readonly FontFamily[] Fonts = [new("Segoe UI"), new("Arial"), new("Times New Roman")];

    private int _themeIndex;
    private int _languageIndex;
    private int _fontIndex;
    private double _textSize = 13;
    private int _tableIndex;
    private GalleryRow? _selectedPrimary;
    private GalleryRow? _selectedSecondary;
    private (string Name, int Count)? _clipboard;
    private string _draftName = "";
    private string _draftCount = "1";
    private string _status = "Выберите таблицу, укажите название и количество.";
    private string _modeSource = "Исходное значение";
    private int _sourceChanges;
    private string _reverseSource = "";
    private string _instant = "Начало";
    private string _onBlur = "Начало";
    private string _manual = "Начало";
    private string _defaultTrigger = "Начало";
    private bool _usePreferred;

    public GalleryViewModel()
    {
        Add = new RelayCommand(AddRow);
        Edit = new RelayCommand(EditRow, () => ActiveRow is not null);
        Delete = new RelayCommand(DeleteRow, () => ActiveRow is not null);
        Copy = new RelayCommand(CopyRow, () => SelectedPrimary is not null);
        Paste = new RelayCommand(PasteRow, () => _clipboard is not null);
        Reset = new RelayCommand(ResetSettings);
        ChangeSource = new RelayCommand(() => ModeSource = $"Изменение {++_sourceChanges}");
    }

    public IReadOnlyList<ColorFamily> Families { get; } = Palette.Create();
    public ObservableCollection<GalleryRow> Primary { get; } = [new("Grid", 3), new("Button", 8)];
    public ObservableCollection<GalleryRow> Secondary { get; } = [new("TextBox", 5)];
    public RelayCommand Add { get; }
    public RelayCommand Edit { get; }
    public RelayCommand Delete { get; }
    public RelayCommand Copy { get; }
    public RelayCommand Paste { get; }
    public RelayCommand Reset { get; }
    public RelayCommand ChangeSource { get; }

    public int ThemeIndex
    {
        get => _themeIndex;
        set
        {
            if (value >= 0 && value < ThemeNames.Length && Set(ref _themeIndex, value))
            {
                Notify(nameof(ThemeName));
                Notify(nameof(Surface));
            }
        }
    }

    public int LanguageIndex
    {
        get => _languageIndex;
        set
        {
            if (Set(ref _languageIndex, value))
                Notify(nameof(Greeting));
        }
    }

    public int FontIndex
    {
        get => _fontIndex;
        set
        {
            if (value >= 0 && value < Fonts.Length && Set(ref _fontIndex, value))
                Notify(nameof(SelectedFont));
        }
    }

    public string ThemeName => ThemeNames[ThemeIndex];
    public Brush Surface => Surfaces[ThemeIndex];
    public string Greeting => LanguageIndex == 1 ? "Welcome to the WPF gallery" : "Добро пожаловать в галерею WPF";
    public FontFamily SelectedFont => Fonts[FontIndex];
    public double TextSize { get => _textSize; set => Set(ref _textSize, value); }

    public int TableIndex
    {
        get => _tableIndex;
        set
        {
            if (value is 0 or 1 && Set(ref _tableIndex, value))
                LoadEditor();
        }
    }

    public GalleryRow? SelectedPrimary
    {
        get => _selectedPrimary;
        set
        {
            if (!Set(ref _selectedPrimary, value))
                return;

            Copy.Refresh();
            SyncEditor(0, value);
        }
    }

    public GalleryRow? SelectedSecondary
    {
        get => _selectedSecondary;
        set
        {
            if (Set(ref _selectedSecondary, value))
                SyncEditor(1, value);
        }
    }

    public string DraftName { get => _draftName; set => Set(ref _draftName, value); }
    public string DraftCount { get => _draftCount; set => Set(ref _draftCount, value); }
    public string Status { get => _status; private set => Set(ref _status, value); }
    public string ModeSource { get => _modeSource; set => Set(ref _modeSource, value); }
    public string ReverseSource { get => _reverseSource; set => Set(ref _reverseSource, value); }
    public string Instant { get => _instant; set => Set(ref _instant, value); }
    public string OnBlur { get => _onBlur; set => Set(ref _onBlur, value); }
    public string Manual { get => _manual; set => Set(ref _manual, value); }
    public string DefaultTrigger { get => _defaultTrigger; set => Set(ref _defaultTrigger, value); }

    public bool UsePreferred
    {
        get => _usePreferred;
        set
        {
            if (Set(ref _usePreferred, value))
                Notify(nameof(PreferredValue));
        }
    }

    public object PreferredValue => UsePreferred ? "Приоритетный источник" : DependencyProperty.UnsetValue;

    private ObservableCollection<GalleryRow> ActiveTable => TableIndex == 0 ? Primary : Secondary;
    private GalleryRow? ActiveRow => TableIndex == 0 ? SelectedPrimary : SelectedSecondary;

    private void SyncEditor(int index, GalleryRow? row)
    {
        if (row is not null && TableIndex != index)
            TableIndex = index;
        else if (TableIndex == index)
            LoadEditor();
    }

    private void LoadEditor()
    {
        DraftName = ActiveRow?.Name ?? "";
        DraftCount = ActiveRow?.Count.ToString() ?? "1";
        Edit.Refresh();
        Delete.Refresh();
    }

    private bool ReadDraft(out string name, out int count)
    {
        name = DraftName.Trim();
        if (!int.TryParse(DraftCount, out count) || count < 0 || name.Length == 0)
        {
            Status = "Введите название и целое неотрицательное количество.";
            return false;
        }

        return true;
    }

    private void AddRow()
    {
        if (!ReadDraft(out var name, out int count))
            return;

        var row = new GalleryRow(name, count);
        ActiveTable.Add(row);
        if (TableIndex == 0)
            SelectedPrimary = row;
        else
            SelectedSecondary = row;

        Status = $"Добавлено: {name}.";
    }

    private void EditRow()
    {
        if (ActiveRow is not { } row || !ReadDraft(out var name, out int count))
            return;

        row.Name = name;
        row.Count = count;
        Status = $"Сохранено: {name}.";
    }

    private void DeleteRow()
    {
        if (ActiveRow is not { } row)
            return;

        ActiveTable.Remove(row);
        if (TableIndex == 0)
            SelectedPrimary = null;
        else
            SelectedSecondary = null;

        Status = $"Удалено: {row.Name}.";
    }

    private void CopyRow()
    {
        if (SelectedPrimary is not { } row)
            return;

        _clipboard = (row.Name, row.Count);
        Paste.Refresh();
        Status = $"Скопировано: {row.Name}.";
    }

    private void PasteRow()
    {
        if (_clipboard is not { } copy)
            return;

        var row = new GalleryRow(copy.Name, copy.Count);
        Secondary.Add(row);
        SelectedSecondary = row;
        Status = $"Во вторую таблицу вставлено: {row.Name}.";
    }

    private void ResetSettings()
    {
        ThemeIndex = 0;
        LanguageIndex = 0;
        FontIndex = 0;
        TextSize = 13;
    }
}