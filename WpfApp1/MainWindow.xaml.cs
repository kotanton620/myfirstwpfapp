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
using System.Data;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const int num1 = 1;
        private const int num2 = 2;
        private const int num3 = 3;
        private const int num4 = 4;
        private const int num5 = 5;
        private const int num6 = 6;
        private const int num7 = 7;
        private const int num8 = 8;
        private const int num9 = 9;
        private const int num0 = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CloseWindow(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void GrabWindow(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void insertNumber(object sender, RoutedEventArgs e)
        {
            string numberString = sender.ToString().Replace("System.Windows.Controls.Button: ", "");
            int number = Int32.Parse(numberString);
            addDisplay(numberString);
        }

        private void insertSymbol(object sender, RoutedEventArgs e)
        {
            string symbolString = sender.ToString().Replace("System.Windows.Controls.Button: ", "");
          
            addDisplay(symbolString);
        }
        private void addDisplay(string value)
        {
            //display.IsEnabled = true;
            display.Text += value;

        }
        private void setDisplay(string value)
        {
            //display.IsEnabled = true;
            display.Text = value;

        }

        private void clearText(object sender, RoutedEventArgs e)
        {
            setDisplay("");
        }

        private double calculateStringLine(string expression)
        {
            return Convert.ToDouble(new DataTable().Compute(expression, null));
        }
        private string calculateStringLineInString(string expression)
        {
            return (Convert.ToDouble(new DataTable().Compute(expression, null))).ToString();
        }

        private void calcResult(object sender, RoutedEventArgs e)
        {
            try
            {
                string expression = display.Text;
                setDisplay(calculateStringLineInString(expression));
            } catch (Exception)
            {
                setDisplay("");
            }
        }
    }
}