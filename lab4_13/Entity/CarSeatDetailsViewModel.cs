using System.Collections.ObjectModel;
using System.Globalization;

namespace lab4_13.Entity;

public class CarSeatDetailsViewModel : BindableBase
{
    private string _model = "";
    private string _type = "";
    private string _price = "";
    private string _maxWeight = "";
    private string _stock = "";
    private string _addQuantity = "1";
    private string _errorText = "";
    private bool _isBusy;

    public string Model
    {
        get => _model;
        set => Set(ref _model, value);
    }

    public string Type
    {
        get => _type;
        set => Set(ref _type, value);
    }

    public string Price
    {
        get => _price;
        set => Set(ref _price, value);
    }

    public string MaxWeight
    {
        get => _maxWeight;
        set => Set(ref _maxWeight, value);
    }

    public string Stock
    {
        get => _stock;
        set => Set(ref _stock, value);
    }

    public string AddQuantity
    {
        get => _addQuantity;
        set => Set(ref _addQuantity, value);
    }

    public string ErrorText
    {
        get => _errorText;
        set => Set(ref _errorText, value);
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

    public string[] TypeOptions => CarSeatTypes.All;

    public ObservableCollection<PriceHistoryEntryDto> PriceHistory { get; } = new();

    public void Load(CarSeatDetailsDto dto)
    {
        Model = dto.Model;
        Type = dto.Type;
        Price = dto.Price.ToString(CultureInfo.InvariantCulture);
        MaxWeight = dto.MaxWeight.ToString(CultureInfo.InvariantCulture);
        Stock = dto.Stock.ToString(CultureInfo.InvariantCulture);
        PriceHistory.Clear();
        foreach (var h in dto.PriceHistory) PriceHistory.Add(h);
    }

    /// <summary>Ті самі перевірки, що й на сервері – помилка видна одразу, без зайвого запиту.</summary>
    public string ValidateFields(out decimal price, out decimal maxWeight)
    {
        price = maxWeight = 0;
        if (string.IsNullOrWhiteSpace(Model)) return "Введіть модель автокрісла.";
        if (!CarSeatTypes.All.Contains(Type)) return "Оберіть тип автокрісла.";
        if (!decimal.TryParse(Price.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out price) || price <= 0)
            return "Ціна має бути додатним числом.";
        if (!decimal.TryParse(MaxWeight.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out maxWeight) || maxWeight <= 0)
            return "Максимальна вага має бути додатним числом.";
        return "";
    }
}
