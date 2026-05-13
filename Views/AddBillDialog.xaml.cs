using System.Windows;
using BillTrackerApp.Models;

namespace BillTrackerApp.Views;

public partial class AddBillDialog : Window
{
    public string BillName { get; private set; } = string.Empty;
    public decimal AmountOn1st { get; private set; }
    public decimal AmountOn15th { get; private set; }

    private bool _isEditMode = false;

    public AddBillDialog()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Initialize dialog for editing an existing bill
    /// </summary>
    public void InitializeForEdit(Bill bill)
    {
        _isEditMode = true;
        Title = "Edit Bill";
        AddButton.Content = "Update Bill";

        BillNameTextBox.Text = bill.Name;
        Amount1stTextBox.Text = bill.AmountOn1st.ToString();
        Amount15thTextBox.Text = bill.AmountOn15th.ToString();
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(BillNameTextBox.Text))
        {
            MessageBox.Show("Please enter a bill name.", "Validation Error");
            return;
        }

        if (!decimal.TryParse(Amount1stTextBox.Text, out var amount1st) || amount1st < 0)
        {
            MessageBox.Show("Please enter a valid amount for 1st.", "Validation Error");
            return;
        }

        if (!decimal.TryParse(Amount15thTextBox.Text, out var amount15th) || amount15th < 0)
        {
            MessageBox.Show("Please enter a valid amount for 15th.", "Validation Error");
            return;
        }

        BillName = BillNameTextBox.Text;
        AmountOn1st = amount1st;
        AmountOn15th = amount15th;

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
