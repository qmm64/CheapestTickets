using ClientWPFApp.Models;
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

namespace ClientWPFApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int _flightCount;
        private int _currentFlightIndex;
        private DateOnly? _firstDepartureDate;
        private List<FlightInput> _flightInputs = new();
        private int _daysToSearch;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void InitializeFlightInputs(int flightCount)
        {
            _flightCount = flightCount;
            _currentFlightIndex = 0;
            _firstDepartureDate = null;
            _daysToSearch = 0;
            _flightInputs = Enumerable.Range(0, flightCount).Select(_ => new FlightInput()).ToList();

            UpdateFlightTitle();
        }

        private void UpdateFlightTitle()
        {
            FlightTitleTextBlock.Text = $"Перелёт {_currentFlightIndex + 1}";

            DepartureDatePanel.Visibility = _currentFlightIndex == 0 ? Visibility.Visible : Visibility.Collapsed;

            DaysToStayPanel.Visibility = _currentFlightIndex < _flightCount - 1 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void NextFromFlightCountButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(FlightCountTextBox.Text, out int flightCount) || flightCount <= 0)
            {
                ErrorMessageTextBlock.Text = "Введите целое число больше нуля.";
                return;
            }

            ErrorMessageTextBlock.Text = string.Empty;

            InitializeFlightInputs(flightCount);

            FlightCountPage.Visibility = Visibility.Collapsed;
            FlightPage.Visibility = Visibility.Visible;
        }
    }
}