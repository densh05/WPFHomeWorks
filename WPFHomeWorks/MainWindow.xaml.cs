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

namespace WPFHomeWorks
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            CurrencyRates.RatesUpdated += CurrencyUpdated;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            decimal usd = decimal.Parse(tbUSD.Text);
            decimal eur = decimal.Parse(tbEUR.Text);
            decimal dkk = decimal.Parse(tbDKK.Text);

            CurrencyRates.SetRates(usd, eur, dkk);

            tbUSD.Clear();
            tbEUR.Clear();
            tbDKK.Clear();
        }

        private void CurrencyUpdated(object sender, EventArgs e)
        {
            dgMain.ItemsSource = null;
            dgMain.ItemsSource = CurrencyRates.GetCurrentRates();
        }
    }
}