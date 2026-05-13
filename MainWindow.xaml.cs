using System.Windows;
using BillTrackerApp.Views;
using BillTrackerApp.ViewModels;

namespace BillTrackerApp;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private BillViewModel? _viewModel;

    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new BillViewModel();
        DataContext = _viewModel;
    }

    private void AddBillButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddBillDialog { Owner = this };
        if (dialog.ShowDialog() == true)
        {
            _viewModel?.AddBill(dialog.BillName, dialog.AmountOn1st, dialog.AmountOn15th);
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (BillsDataGrid.SelectedItem is Models.Bill selectedBill)
        {
            var dialog = new AddBillDialog { Owner = this };
            dialog.InitializeForEdit(selectedBill);
            if (dialog.ShowDialog() == true)
            {
                _viewModel?.EditBill(selectedBill, dialog.BillName, dialog.AmountOn1st, dialog.AmountOn15th);
            }
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (BillsDataGrid.SelectedItem is Models.Bill selectedBill)
        {
            var result = MessageBox.Show($"Delete '{selectedBill.Name}'?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                _viewModel?.RemoveBill(selectedBill);
            }
        }
        else
        {
            MessageBox.Show("Please select a bill to delete.", "No Selection");
        }
    }

    private void BillsDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        EditButton.IsEnabled = BillsDataGrid.SelectedItem != null;
        DeleteButton.IsEnabled = BillsDataGrid.SelectedItem != null;
    }
}