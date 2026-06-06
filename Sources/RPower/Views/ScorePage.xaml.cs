using RPower.Lib.Models;
using RPower.Lib.Persistence;

namespace RPower.Views;

public partial class ScorePage : ContentPage
{
    private readonly IScoreManager scoreManager = App.Current.ScoreManager;

    public ScorePage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshLeaderboard();
    }

    private void RefreshLeaderboard()
    {
        LeaderboardStack.Children.Clear();

        PlayerScore[] scores = scoreManager.GetScores();

        if (scores.Length == 0)
        {
            LeaderboardStack.Children.Add(new Label
            {
                Text = "No scores yet.",
                FontFamily = "Mosart",
                TextColor = Colors.Gray,
                FontSize = 18,
                HorizontalOptions = LayoutOptions.Center
            });
            return;
        }

        for (int i = 0; i < scores.Length; i++)
        {
            var rank = i + 1;
            var score = scores[i];

            var rankColor = rank switch
            {
                1 => Microsoft.Maui.Graphics.Color.FromArgb("#FFD700"),
                2 => Microsoft.Maui.Graphics.Color.FromArgb("#C0C0C0"),
                3 => Microsoft.Maui.Graphics.Color.FromArgb("#CD7F32"),
                _ => Colors.White
            };

            var border = new Border
            {
                BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#1A1A1A"),
                Stroke = Microsoft.Maui.Graphics.Color.FromArgb("#A9A9A9"),
                StrokeThickness = 1,
                Padding = new Thickness(14, 10),
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 6 }
            };

            var grid = new Microsoft.Maui.Controls.Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(40) },
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                }
            };

            var rankLabel = new Label
            {
                Text = $"#{rank}",
                FontFamily = "Mosart",
                TextColor = rankColor,
                FontSize = 20,
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center
            };

            var nameLabel = new Label
            {
                Text = score.Name,
                FontFamily = "Mosart",
                TextColor = Colors.White,
                FontSize = 20,
                VerticalOptions = LayoutOptions.Center
            };

            var pointsLabel = new Label
            {
                Text = $"{score.Points} pts",
                FontFamily = "Mosart",
                TextColor = Microsoft.Maui.Graphics.Color.FromArgb("#A9A9A9"),
                FontSize = 20,
                VerticalOptions = LayoutOptions.Center
            };

            Microsoft.Maui.Controls.Grid.SetColumn(rankLabel, 0);
            Microsoft.Maui.Controls.Grid.SetColumn(nameLabel, 1);
            Microsoft.Maui.Controls.Grid.SetColumn(pointsLabel, 2);

            grid.Children.Add(rankLabel);
            grid.Children.Add(nameLabel);
            grid.Children.Add(pointsLabel);

            border.Content = grid;
            LeaderboardStack.Children.Add(border);
        }
    }

    private async void OnExitClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///MainPage");
    }
}