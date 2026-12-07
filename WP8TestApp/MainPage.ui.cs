using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;

namespace WP8TestApp
{
    public partial class MainPage
    {
        /// <summary>Builds the whole page.</summary>
        private void BuildUi()
        {
            var resources = Application.Current.Resources;
            FontFamily = (FontFamily)resources["PhoneFontFamilyNormal"];
            FontSize = (double)resources["PhoneFontSizeNormal"];
            Foreground = (Brush)resources["PhoneForegroundBrush"];
            Orientation = PageOrientation.Portrait;
            SupportedOrientations = SupportedPageOrientation.Portrait;
            SystemTray.SetIsVisible(this, true);

            var layoutRoot = new Grid { Background = new SolidColorBrush(Colors.Transparent) };
            layoutRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            layoutRoot.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            var titlePanel = new StackPanel { Margin = new Thickness(12, 17, 0, 28) };
            titlePanel.Children.Add(new TextBlock { Margin = new Thickness(12, 0, 12, 0), Style = (Style)resources["PhoneTextNormalStyle"], Text = "portable EXIFlib" });
            layoutRoot.Children.Add(titlePanel);

            var contentPanel = new Grid { Margin = new Thickness(12, 0, 12, 0) };
            contentPanel.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            contentPanel.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            contentPanel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            contentPanel.RowDefinitions.Add(new RowDefinition());
            Grid.SetRow(contentPanel, 1);

            var load = new Button { Height = 80, VerticalAlignment = VerticalAlignment.Top, Content = "Load picture" };
            load.Click += Button_Click;
            contentPanel.Children.Add(load);

            for (var column = 0; column < 2; column++)
            {
                var panel = CreateColumn(column == 1);
                Grid.SetRow(panel, 1);
                Grid.SetColumn(panel, column);
                contentPanel.Children.Add(panel);
            }

            layoutRoot.Children.Add(contentPanel);
            Content = layoutRoot;
        }

        /// <summary>Creates one column of the EXIF table; bound columns show the values of the loaded picture.</summary>
        private static StackPanel CreateColumn(bool bound)
        {
            var panel = new StackPanel { Margin = new Thickness(24, 24, 6, 0) };
            foreach (var name in new[] { "Model", "Make", "Software", "FNumber", "DateTime", "DateTimeOriginal", "ExposureTime", "Height", "Width" })
            {
                var block = new TextBlock { Margin = new Thickness(0, 0, 0, 12), FontSize = 20 };
                if (bound)
                    block.SetBinding(TextBlock.TextProperty, new Binding(name));
                else
                    block.Text = name;
                panel.Children.Add(block);
            }
            return panel;
        }
    }
}
