using System.Collections.ObjectModel;

namespace lab4_13.Entity;

public class CompareViewModel : BindableBase
{
    private CarSeatDto? _first;
    private CarSeatDto? _second;
    private string _mode = "differences";
    private string _errorText = "";
    private string _resultText = "";
    private bool _isBusy;

    public List<CarSeatDto> CarSeats { get; }

    public CompareViewModel(List<CarSeatDto> carSeats)
    {
        CarSeats = carSeats;
    }

    public CarSeatDto? First
    {
        get => _first;
        set => Set(ref _first, value);
    }

    public CarSeatDto? Second
    {
        get => _second;
        set => Set(ref _second, value);
    }

    public string Mode
    {
        get => _mode;
        set => Set(ref _mode, value);
    }

    public string ErrorText
    {
        get => _errorText;
        set => Set(ref _errorText, value);
    }

    public string ResultText
    {
        get => _resultText;
        set => Set(ref _resultText, value);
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

    public ObservableCollection<CompareDifferenceDto> Differences { get; } = new();
}
