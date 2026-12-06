
using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;

namespace SoheilApp;

public partial class MainPage : ContentPage
{
    private ObservableCollection<string> tasks = new();

    public MainPage()
    {
        InitializeComponent();
    }
}
