using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Media;

namespace LostAndFound.Avalonia.View
{
    public static class DialogHelper
    {
        public static Window GetMainWindow()
        {
            var app = Application.Current;
            if (app?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                return desktop.MainWindow!;
            return null!;
        }

        public static async Task ShowMessage(Window? owner, string title, string message)
        {
            var dialog = new Window
            {
                Title = title,
                Width = 420,
                Height = 200,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Background = new SolidColorBrush(Color.Parse("#FFFFFF"))
            };

            var panel = new StackPanel { Margin = new Thickness(24), Spacing = 16 };
            panel.Children.Add(new TextBlock
            {
                Text = message,
                TextWrapping = TextWrapping.Wrap,
                Foreground = new SolidColorBrush(Color.Parse("#2D3748"))
            });

            var btn = new Button
            {
                Content = "OK",
                HorizontalAlignment = HorizontalAlignment.Right,
                Padding = new Thickness(20, 6),
                Background = new SolidColorBrush(Color.Parse("#4299E1")),
                Foreground = Brushes.White
            };
            btn.Click += (_, _) => dialog.Close();
            panel.Children.Add(btn);

            dialog.Content = panel;

            if (owner != null)
                await dialog.ShowDialog(owner);
            else
                dialog.Show();
        }

        public static async Task<bool> ShowConfirm(Window? owner, string title, string message)
        {
            bool result = false;

            var dialog = new Window
            {
                Title = title,
                Width = 440,
                Height = 210,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Background = new SolidColorBrush(Color.Parse("#FFFFFF"))
            };

            var panel = new StackPanel { Margin = new Thickness(24), Spacing = 16 };
            panel.Children.Add(new TextBlock
            {
                Text = message,
                TextWrapping = TextWrapping.Wrap,
                Foreground = new SolidColorBrush(Color.Parse("#2D3748"))
            });

            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Spacing = 10
            };

            var noBtn = new Button
            {
                Content = "Nein",
                Padding = new Thickness(16, 6),
                Background = new SolidColorBrush(Color.Parse("#EDF2F7"))
            };
            noBtn.Click += (_, _) => { result = false; dialog.Close(); };

            var yesBtn = new Button
            {
                Content = "Ja",
                Padding = new Thickness(16, 6),
                Background = new SolidColorBrush(Color.Parse("#E53E3E")),
                Foreground = Brushes.White
            };
            yesBtn.Click += (_, _) => { result = true; dialog.Close(); };

            buttons.Children.Add(noBtn);
            buttons.Children.Add(yesBtn);
            panel.Children.Add(buttons);

            dialog.Content = panel;

            if (owner != null)
                await dialog.ShowDialog(owner);
            else
                dialog.Show();

            return result;
        }
    }
}
