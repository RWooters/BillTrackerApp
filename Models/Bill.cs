using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BillTrackerApp.Models;

public class Bill : INotifyPropertyChanged
{
    private string _name = string.Empty;
    private decimal _amountOn1st;
    private decimal _amountOn15th;
    private bool _isPaidOn1st;
    private bool _isPaidOn15th;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public decimal AmountOn1st
    {
        get => _amountOn1st;
        set => SetProperty(ref _amountOn1st, value);
    }

    public decimal AmountOn15th
    {
        get => _amountOn15th;
        set => SetProperty(ref _amountOn15th, value);
    }

    public bool IsPaidOn1st
    {
        get => _isPaidOn1st;
        set => SetProperty(ref _isPaidOn1st, value);
    }

    public bool IsPaidOn15th
    {
        get => _isPaidOn15th;
        set => SetProperty(ref _isPaidOn15th, value);
    }

    private void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (!Equals(field, value))
        {
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
