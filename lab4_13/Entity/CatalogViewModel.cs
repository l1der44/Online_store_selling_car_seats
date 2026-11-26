using System.Collections.ObjectModel;

namespace lab4_13.Entity;

public class CatalogViewModel : BindableBase
{
    private string _query = "";
    private string _errorText = "";
    private string _statusText = "";
    private bool _isBusy;

    public string Query
    {
        get => _query;
        set => Set(ref _query, value);
    }

    public string ErrorText
    {
        get => _errorText;
        set => Set(ref _errorText, value);
    }

    public string StatusText
    {
        get => _statusText;
        set => Set(ref _statusText, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (Set(ref _isBusy, value)) OnPropertyChanged(nameof(IsIdle));
        }
    }

    public bool IsIdle => !IsBusy;

    public ObservableCollection<CarSeatDto> CarSeats { get; } = new();
}
