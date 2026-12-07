using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Media;

namespace Win8TestApp
{
    public sealed partial class MainPage
    {
        private Grid st;

        /// <summary>Builds the whole page.</summary>
        private void BuildUi()
        {
            st = new Grid { Background = (Brush)Application.Current.Resources["ApplicationPageBackgroundThemeBrush"] };
            for (var i = 0; i < 3; i++)
                st.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var load = new Button { Margin = new Thickness(24, 24, 24, 0), VerticalAlignment = VerticalAlignment.Top, Content = "Load picture" };
            load.Click += Button_Click_1;
            st.Children.Add(load);

            var labels = CreateColumn(false);
            Grid.SetColumn(labels, 1);
            st.Children.Add(labels);

            var values = CreateColumn(true);
            Grid.SetColumn(values, 2);
            st.Children.Add(values);

            Content = st;
        }

        /// <summary>Creates one column of the EXIF table; bound columns show the values of the loaded picture.</summary>
        private static StackPanel CreateColumn(bool bound)
        {
            var panel = new StackPanel { Margin = new Thickness(24, 24, 6, 0) };
            foreach (var name in new[] { "Model", "Make", "Software", "FNumber", "DateTime", "DateTimeOriginal", "ExposureTime", "Height", "Width" })
            {
                var block = new TextBlock { Margin = new Thickness(0, 0, 0, 12), FontSize = 20 };
                if (bound)
                    block.SetBinding(TextBlock.TextProperty, new Binding { Path = new PropertyPath(name) });
                else
                    block.Text = name;
                panel.Children.Add(block);
            }
            return panel;
        }
    }
}
