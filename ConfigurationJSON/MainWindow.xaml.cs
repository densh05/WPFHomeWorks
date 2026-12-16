using Microsoft.Extensions.Configuration;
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


namespace ConfigurationJSON
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string configFilePath = "appsettings.json";

        private const string fileSettings = "FormSettings";

        public MainWindow()
        {
            InitializeComponent();

            Settings settings = ReadConfiguration();

            ApplyConfiguration(settings);
        }

        private static Settings ReadConfiguration()
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile(configFilePath)
                .Build();

            Settings infoSettings = new();
            configuration.GetSection(fileSettings).Bind(infoSettings);

            return infoSettings;
        }

        private void ApplyConfiguration(Settings settings)
        {
            this.Height = settings.Size.Height;
            this.Width = settings.Size.Width;
            this.MessageLabel.Content = settings.Message;
            this.Background = (Brush?) new BrushConverter().ConvertFromString(settings.Color) ?? Brushes.Blue;
        }

    }
}