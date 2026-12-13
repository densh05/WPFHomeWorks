using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Extensions.Configuration;

namespace ConfigurationJSON
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string configFilePath = "appsettings.json";

        public MainWindow()
        {
            InitializeComponent();

            IConfiguration configuration = ReadConfiguration();

            ApplyConfiguration(configuration);
        }

        private static IConfiguration ReadConfiguration()
        {
            return new ConfigurationBuilder()
                .AddJsonFile(configFilePath)
                .Build();
        }

        private static Dictionary<string, string> ReadConfigurationValues(IConfiguration configuration)
        {
            var config = new Dictionary<string, string>();

            if (File.Exists(configFilePath))
            {
                foreach (string line in File.ReadAllLines(configFilePath))
                {
                    if (line != null && line.Contains(":"))
                    {
                        string[] splitted = line.Split(':', 2);
                        string key = splitted[0].Trim().Trim('"');
                        string value = splitted[1].Trim().Trim('"', ',');
                        config[key] = value;
                    }
                }
            }

            return config;
        }

        private void ApplyConfiguration(IConfiguration configuration)
        {
            var values = ReadConfigurationValues(configuration);
            string? height = values["Height"];
            string? width = values["Width"];
            string? color = values["Color"];
            string? message = values["Message"];

            if (double.TryParse(height, out double parsedHeight))
            {
                this.Height = parsedHeight;
            }

            if (double.TryParse(width, out double parsedWidth))
            {
                this.Width = parsedWidth;
            }

            if (!string.IsNullOrEmpty(color))
            {
                try
                {
                    this.Background = (SolidColorBrush?) new BrushConverter().ConvertFromString(color) ?? Brushes.Blue;
                }
                catch (FormatException)
                {
                    MessageBox.Show($"Invalid color format: {color}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            MessageLabel.Content = message ?? "Default Message";
        }

    }
}