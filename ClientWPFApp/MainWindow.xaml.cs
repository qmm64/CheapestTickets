using CheapestTickets.ClientCore.Services;
using CheapestTickets.Shared.Models;
using ClientWPFApp.Models;
using ClientWPFApp.Services;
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
        private readonly FlightInputManager _flightInputManager = new();
        private int _daysToSearch;
        private readonly FlightCalculationService _calculationService = new(new Client());

        public MainWindow()
        {
            InitializeComponent();
            _calculationService.StateChanged += CalculationService_StateChanged;
        }

        private void UpdateFlightTitle()
        {
            FlightTitleTextBlock.Text = $"Перелёт {_flightInputManager.CurrentFlightIndex + 1}";

            DepartureDatePanel.Visibility = _flightInputManager.IsFirstFlight ? Visibility.Visible : Visibility.Collapsed;

            DaysToStayPanel.Visibility = !_flightInputManager.IsLastFlight ? Visibility.Visible : Visibility.Collapsed;
        }

        private void NextFromFlightCountButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(FlightCountTextBox.Text, out int flightCount) || flightCount <= 0)
            {
                ErrorMessageTextBlock.Text = "Введите целое число больше нуля.";
                return;
            }

            ErrorMessageTextBlock.Text = string.Empty;

            _flightInputManager.Initialize(flightCount);
            _daysToSearch = 0;

            UpdateFlightTitle();
            LoadCurrentFlightInput();

            FlightCountPage.Visibility = Visibility.Collapsed;
            FlightPage.Visibility = Visibility.Visible;
        }

        private void LoadCurrentFlightInput()
        {
            FlightInput flightInput = _flightInputManager.CurrentFlightInput;

            DepartureAirportComboBox.SelectedValue = flightInput.Origin;
            ArrivalAirportComboBox.SelectedValue = flightInput.Destination;
            DaysToStayTextBox.Text = flightInput.DaysToStay?.ToString() ?? string.Empty;
            DepartureDatePicker.SelectedDate = _flightInputManager.FirstDepartureDate?.ToDateTime(TimeOnly.MinValue);

            FlightErrorMessageTextBlock.Text = string.Empty;
        }

        private bool TrySaveCurrentFlightInput()
        {
            string? origin = DepartureAirportComboBox.SelectedValue as string;
            string? destination = ArrivalAirportComboBox.SelectedValue as string;

            bool isValid = FlightInputValidator.TryValidate(origin, destination, _flightInputManager.IsFirstFlight, _flightInputManager.IsLastFlight,
                DepartureDatePicker.SelectedDate, DaysToStayTextBox.Text, out DateOnly? departureDate, out int? daysToStay, out string errorMessage);

            if (!isValid)
            {
                FlightErrorMessageTextBlock.Text = errorMessage;
                return false;
            }

            _flightInputManager.SaveCurrentInput(origin!, destination!, daysToStay, departureDate);

            FlightErrorMessageTextBlock.Text = string.Empty;
            return true;
        }

        private void NextFlightButton_Click(object sender, RoutedEventArgs e)
        {
            if (!TrySaveCurrentFlightInput())
                return;

            if (_flightInputManager.MoveNext())
            {
                UpdateFlightTitle();
                LoadCurrentFlightInput();
            }
            else
            {
                FlightPage.Visibility = Visibility.Collapsed;
                DaysToSearchPage.Visibility = Visibility.Visible;
            }
        }

        private void BackFlightButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_flightInputManager.MovePrevious())
            {
                FlightPage.Visibility = Visibility.Collapsed;
                FlightCountPage.Visibility = Visibility.Visible;
                return;
            }

            UpdateFlightTitle();
            LoadCurrentFlightInput();
        }

        private void BackFromDaysToSearchButton_Click(object sender, RoutedEventArgs e)
        {
            DaysToSearchPage.Visibility = Visibility.Collapsed;
            FlightPage.Visibility = Visibility.Visible;

            UpdateFlightTitle();
            LoadCurrentFlightInput();
        }


        private async void StartCalculationButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(DaysToSearchTextBox.Text, out int daysToSearch) || daysToSearch <= 0)
            {
                DaysToSearchErrorMessageTextBlock.Text = "Введите целое число дней больше нуля.";
                return;
            }

            _daysToSearch = daysToSearch;
            DaysToSearchErrorMessageTextBlock.Text = string.Empty;

            FlightRequest request;

            try
            {
                request = FlightRequestBuilder.Build(_flightInputManager.FlightInputs, _flightInputManager.FirstDepartureDate, _daysToSearch);
            }
            catch (ArgumentException)
            {
                DaysToSearchErrorMessageTextBlock.Text = "Не удалось сформировать запрос. Проверьте введённые данные.";
                return;
            }

            try
            {
                FlightResponse? response = await _calculationService.CalculateAsync(request);
                DisplayResult(response);
            }
            catch (Exception ex)
            {
                ResultTextBlock.Text = $"Не удалось выполнить запрос к серверу.\n{ex.Message}";
            }
        }

        private void DisplayResult(FlightResponse? response)
        {
            if (response == null)
            {
                ResultTextBlock.Text = "Сервер не вернул ответ.";
                return;
            }

            if (response.Error != null && response.Error.Type != ErrorType.None)
            {
                ResultTextBlock.Text = response.Error.Message;
                return;
            }

            if (response.MinPrice.HasValue)
            {
                ResultTextBlock.Text = $"Минимальная цена: {response.MinPrice.Value:N0}\n" + $"Дата вылета: {response.MinDate ?? "не указана"}";
                return;
            }

            ResultTextBlock.Text = "Подходящих билетов не найдено.";
        }

        private void NewRequestButton_Click(object sender, RoutedEventArgs e)
        {
            _flightInputManager.Reset();
            _daysToSearch = 0;

            FlightCountTextBox.Clear();
            ErrorMessageTextBlock.Text = string.Empty;
            FlightErrorMessageTextBlock.Text = string.Empty;
            DaysToSearchTextBox.Clear();
            DaysToSearchErrorMessageTextBlock.Text = string.Empty;
            ResultTextBlock.Text = "Производится расчёт...";

            DepartureAirportComboBox.SelectedIndex = -1;
            ArrivalAirportComboBox.SelectedIndex = -1;
            DepartureDatePicker.SelectedDate = null;
            DaysToStayTextBox.Clear();

            ResultPage.Visibility = Visibility.Collapsed;
            FlightPage.Visibility = Visibility.Collapsed;
            DaysToSearchPage.Visibility = Visibility.Collapsed;
            FlightCountPage.Visibility = Visibility.Visible;

            NewRequestButton.Visibility = Visibility.Collapsed;
        }

        private void CalculationService_StateChanged(object? sender, CalculationStateChangedEventArgs e)
        {
            switch (e.State)
            {
                case CalculationState.Started:
                    DaysToSearchPage.Visibility = Visibility.Collapsed;
                    ResultPage.Visibility = Visibility.Visible;
                    ResultTextBlock.Text = "Производится расчёт...";
                    NewRequestButton.Visibility = Visibility.Collapsed;
                    StartCalculationButton.IsEnabled = false;
                    break;

                case CalculationState.Completed:
                case CalculationState.Failed:
                    StartCalculationButton.IsEnabled = true;
                    NewRequestButton.Visibility = Visibility.Visible;
                    break;
            }
        }
    }
}