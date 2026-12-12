namespace WpfGallery;

public sealed class GalleryRow(string name, int count) : ObservableObject
{
    private string _name = name;
    private int _count = count;

    public string Name { get => _name; set => Set(ref _name, value); }
    public int Count { get => _count; set => Set(ref _count, value); }
}