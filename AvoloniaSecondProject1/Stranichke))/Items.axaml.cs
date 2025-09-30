using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvoloniaSecondProject1.Data;
using AvoloniaSecondProject1.Models;
using AvoloniaSecondProject1.ViewModels;
using System.Linq;
using Avalonia.Input;

namespace AvoloniaSecondProject1;

public partial class Items : UserControl
{
    public Items()
    {
        InitializeComponent(); 
        DataContext = new MainWindowViewModel();
    }
    
    

    private async void DataGrid_DoubleTapped_1(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        var selectedItem = MainDataGridItem.SelectedItem as Item;

        if (selectedItem == null) return;

          UserVaribleData.selectedItemOutMainWindow = selectedItem;
         
         var parent = this.VisualRoot as Window;
        var createAndChangeItemWindow = new CreateAndChengeItem();
        await createAndChangeItemWindow.ShowDialog(this);

        var viewModel = DataContext as MainWindowViewModel;
        viewModel.RefreshData();

    }
}
