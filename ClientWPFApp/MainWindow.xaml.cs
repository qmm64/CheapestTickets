using CheapestTickets.ClientCore.Services;
using CheapestTickets.Shared.Models;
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
        private readonly Client _client = new();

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
            LoadCurrentFlightInput();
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

        private void LoadCurrentFlightInput()
        {
            FlightInput flightInput = _flightInputs[_currentFlightIndex];

            DepartureAirportComboBox.SelectedValue = flightInput.Origin;
            ArrivalAirportComboBox.SelectedValue = flightInput.Destination;
            DaysToStayTextBox.Text = flightInput.DaysToStay?.ToString() ?? string.Empty;
            DepartureDatePicker.SelectedDate = _firstDepartureDate?.ToDateTime(TimeOnly.MinValue);

            FlightErrorMessageTextBlock.Text = string.Empty;
        }

        private bool TrySaveCurrentFlightInput()
        {
            string? origin = DepartureAirportComboBox.SelectedValue as string;
            string? destination = ArrivalAirportComboBox.SelectedValue as string;

            if (string.IsNullOrWhiteSpace(origin) || string.IsNullOrWhiteSpace(destination))
            {
                FlightErrorMessageTextBlock.Text = "Выберите аэропорты вылета и прилёта.";
                return false;
            }
            if (origin == destination)
            {
                FlightErrorMessageTextBlock.Text = "Аэропорты вылета и прилёта должны отличаться.";
                return false;
            }

            DateOnly? departureDate = null;

            if (_currentFlightIndex == 0)
            {
                if (DepartureDatePicker.SelectedDate == null)
                {
                    FlightErrorMessageTextBlock.Text = "Выберите дату вылета.";
                    return false;
                }

                departureDate = DateOnly.FromDateTime(DepartureDatePicker.SelectedDate.Value);

                if (departureDate < DateOnly.FromDateTime(DateTime.Today))
                {
                    FlightErrorMessageTextBlock.Text = "Дата вылета не может быть раньше сегодняшнего дня.";
                    return false;
                }
            }

            int? daysToStay = null;

            if (_currentFlightIndex < _flightCount - 1)
            {
                if (!int.TryParse(DaysToStayTextBox.Text, out int days) || days < 0)
                {
                    FlightErrorMessageTextBlock.Text = "Введите целое число дней пребывания, не меньше нуля.";
                    return false;
                }

                daysToStay = days;
            }

            FlightInput flightInput = _flightInputs[_currentFlightIndex];
            flightInput.Origin = origin;
            flightInput.Destination = destination;
            flightInput.DaysToStay = daysToStay;

            if (departureDate.HasValue)
                _firstDepartureDate = departureDate;

            FlightErrorMessageTextBlock.Text = string.Empty;
            return true;
        }

        private void NextFlightButton_Click(object sender, RoutedEventArgs e)
        {
            if (!TrySaveCurrentFlightInput())
                return;

            if (_currentFlightIndex < _flightCount - 1)
            {
                _currentFlightIndex++;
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
            if (_currentFlightIndex == 0)
            {
                FlightPage.Visibility = Visibility.Collapsed;
                FlightCountPage.Visibility = Visibility.Visible;
                return;
            }

            _currentFlightIndex--;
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
                request = CreateFlightRequest();
            }
            catch (InvalidOperationException)
            {
                DaysToSearchErrorMessageTextBlock.Text = "Не удалось сформировать запрос. Проверьте введённые данные.";
                return;
            }

            DaysToSearchPage.Visibility = Visibility.Collapsed;
            ResultPage.Visibility = Visibility.Visible;
            ResultTextBlock.Text = "Выполняется расчёт...";
            NewRequestButton.Visibility = Visibility.Collapsed;
            StartCalculationButton.IsEnabled = false;

            try
            {
                FlightResponse? response = await _client.SendRequestAsync(request);
                DisplayResult(response);
            }
            catch (Exception ex)
            {
                ResultTextBlock.Text = $"Не удалось выполнить запрос к серверу.\n{ex.Message}";
            }
            finally
            {
                StartCalculationButton.IsEnabled = true;
                NewRequestButton.Visibility = Visibility.Visible;
            }
        }


        private FlightRequest CreateFlightRequest()
        {
            if (!ValidateFlightInputs())
                throw new InvalidOperationException("Данные запроса некорректны.");

            List<FlightRoute> routes = new();
            DateOnly currentDate = _firstDepartureDate!.Value;

            for (int i = 0; i < _flightInputs.Count; i++)
            {
                FlightInput flightInput = _flightInputs[i];

                routes.Add(new FlightRoute(flightInput.Origin, flightInput.Destination, currentDate));

                if (i < _flightInputs.Count - 1)
                    currentDate = currentDate.AddDays(flightInput.DaysToStay!.Value);
            }

            return new FlightRequest(routes, _daysToSearch);
        }

        private bool ValidateFlightInputs()
        {
            if (_flightCount <= 0 || _flightInputs.Count != _flightCount)
                return false;

            if (!_firstDepartureDate.HasValue || _firstDepartureDate.Value < DateOnly.FromDateTime(DateTime.Today))
                return false;

            if (_daysToSearch <= 0)
                return false;

            for (int i = 0; i < _flightInputs.Count; i++)
            {
                FlightInput flightInput = _flightInputs[i];

                if (string.IsNullOrWhiteSpace(flightInput.Origin) || string.IsNullOrWhiteSpace(flightInput.Destination) || flightInput.Origin == flightInput.Destination)
                    return false;

                if (i < _flightInputs.Count - 1)
                {
                    if (!flightInput.DaysToStay.HasValue || flightInput.DaysToStay.Value < 0)
                        return false;
                }
                else if (flightInput.DaysToStay.HasValue)
                {
                    return false;
                }
            }

            return true;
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
            _flightCount = 0;
            _currentFlightIndex = 0;
            _firstDepartureDate = null;
            _flightInputs.Clear();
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

    }
}