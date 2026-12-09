
using System.Collections.ObjectModel;

namespace SoheilApp;

public partial class MainPage : ContentPage
{
    private ObservableCollection<string> tasks = new();

    public MainPage()
    {
        InitializeComponent();
    }

    private void AddTask_Clicked(object sender, EventArgs e)
    {
        string task = TaskEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(task))
        {
            DisplayAlert("توجه", "اول نام کار را بنویس!", "باشه");
            return;
        }

        var taskRow = new HorizontalStackLayout
        {
            Spacing = 10,
            Padding = 12,
            BackgroundColor = Color.FromArgb("#252525")
        };

        var taskLabel = new Label
        {
            Text = "◉  " + task,
            TextColor = Colors.White,
            FontSize = 17,
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.FillAndExpand
        };

        var deleteButton = new Button
        {
            Text = "حذف",
            TextColor = Colors.Black,
            BackgroundColor = Color.FromArgb("#D4AF37"),
            CornerRadius = 10
        };

        deleteButton.Clicked += (s, e) => TaskList.Children.Remove(taskRow);

        taskRow.Children.Add(taskLabel);
        taskRow.Children.Add(deleteButton);

        TaskList.Children.Add(taskRow);

        TaskEntry.Text = "";
    }
}
