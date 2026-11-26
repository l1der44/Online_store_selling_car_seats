using System.Collections.ObjectModel;

namespace lab4_13.Entity;

public class CartViewModel : BindableBase
{
    private string _address = "";
    private string _errorText = "";
    private string _statusText = "";
    private bool _isBusy;

    public ObservableCollection<CartItemDto> Items { get; } = new();

    public string Address
    {
        get => _address;
        set => Set(ref _address, value);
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

    public decimal Total => Items.Sum(x => x.Price * x.Quantity);
}
