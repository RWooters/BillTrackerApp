using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BillTrackerApp.Models;
using BillTrackerApp.Services;

namespace BillTrackerApp.ViewModels;

public class BillViewModel : INotifyPropertyChanged
{
    private decimal _totalBillsOn1st;
    private decimal _totalBillsOn15th;
    private decimal _totalConfirmedPayments;

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Bill> Bills { get; } = new();

    public decimal TotalBillsOn1st
    {
        get => _totalBillsOn1st;
        private set => SetProperty(ref _totalBillsOn1st, value);
    }

    public decimal TotalBillsOn15th
    {
        get => _totalBillsOn15th;
        private set => SetProperty(ref _totalBillsOn15th, value);
    }

    public decimal TotalConfirmedPayments
    {
        get => _totalConfirmedPayments;
        private set => SetProperty(ref _totalConfirmedPayments, value);
    }

    public BillViewModel()
    {
        ((INotifyCollectionChanged)Bills).CollectionChanged += (s, e) => RecalculateTotals();

        var loadedBills = DataService.LoadBills();
        if (loadedBills.Count > 0)
        {
            foreach (var bill in loadedBills)
            {
                bill.PropertyChanged += (s, e) => RecalculateTotals();
                Bills.Add(bill);
            }
        }
        else
        {
            InitializeSampleData();
        }

        RecalculateTotals();
    }

    private void InitializeSampleData()
    {
        Bills.Add(CreateBill("Electricity", 150m, 150m));
        Bills.Add(CreateBill("Water", 50m, 50m));
        Bills.Add(CreateBill("Internet", 80m, 80m));
        Bills.Add(CreateBill("Rent", 1200m, 0m));
        RecalculateTotals();
    }

    private Bill CreateBill(string name, decimal amountOn1st, decimal amountOn15th)
    {
        var bill = new Bill
        {
            Name = name,
            AmountOn1st = amountOn1st,
            AmountOn15th = amountOn15th
        };
        bill.PropertyChanged += (s, e) =>
        {
            RecalculateTotals();
            // Auto-save when payment status changes
            if (e.PropertyName == nameof(Bill.IsPaidOn1st) || e.PropertyName == nameof(Bill.IsPaidOn15th))
            {
                SaveData();
            }
        };
        return bill;
    }

    public void AddBill(string name, decimal amountOn1st, decimal amountOn15th)
    {
        Bills.Add(CreateBill(name, amountOn1st, amountOn15th));
        RecalculateTotals();
        SaveData();
    }

    public void RemoveBill(Bill bill)
    {
        Bills.Remove(bill);
        RecalculateTotals();
        SaveData();
    }

    public void EditBill(Bill bill, string name, decimal amountOn1st, decimal amountOn15th)
    {
        bill.Name = name;
        bill.AmountOn1st = amountOn1st;
        bill.AmountOn15th = amountOn15th;
        RecalculateTotals();
        SaveData();
    }

    private void SaveData()
    {
        DataService.SaveBills(Bills);
    }

    private void RecalculateTotals()
    {
        TotalBillsOn1st = Bills.Sum(b => b.AmountOn1st);
        TotalBillsOn15th = Bills.Sum(b => b.AmountOn15th);
        TotalConfirmedPayments = Bills.Sum(b => 
            (b.IsPaidOn1st ? b.AmountOn1st : 0m) + 
            (b.IsPaidOn15th ? b.AmountOn15th : 0m));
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
