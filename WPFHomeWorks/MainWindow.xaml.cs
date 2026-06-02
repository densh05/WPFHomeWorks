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
            //string usd = tbUSD.Text;
            //string eur = tbEUR.Text;
            //string dkk = tbDKK.Text;
            //MessageBox.Show($"USD: {usd}\nEUR: {eur}\nDKK: {dkk}");

            decimal usd = decimal.Parse(tbUSD.Text);
            decimal eur = decimal.Parse(tbEUR.Text);
            decimal dkk = decimal.Parse(tbDKK.Text);

            CurrencyRates.SetRates(usd, eur, dkk);

            tbUSD.Clear();
            tbEUR.Clear();
            tbDKK.Clear();

            // Not here - in the handler method on event CurrencyUpdated

            //  dgMain.ItemsSource = null;

            //  dgMain.ItemsSource = Call here method that returns  List of currencies
        }


        private void CurrencyUpdated(object sender, EventArgs e)
        {
            dgMain.ItemsSource = null;
            dgMain.ItemsSource = CurrencyRates.GetCurrentRates();
        }
    }
}