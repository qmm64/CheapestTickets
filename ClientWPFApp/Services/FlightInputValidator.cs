namespace ClientWPFApp.Services
{
    internal static class FlightInputValidator
    {
        public static bool TryValidate(string? origin, string? destination, bool isFirstFlight, bool isLastFlight, 
            DateTime? selectedDepartureDate, string? daysToStayText, out DateOnly? departureDate,
            out int? daysToStay, out string errorMessage)
        {
            departureDate = null;
            daysToStay = null;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(origin) || string.IsNullOrWhiteSpace(destination))
            {
                errorMessage = "Выберите аэропорты вылета и прилёта.";
                return false;
            }

            if (string.Equals(origin, destination, StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Аэропорты вылета и прилёта должны отличаться.";
                return false;
            }

            if (isFirstFlight)
            {
                if (!selectedDepartureDate.HasValue)
                {
                    errorMessage = "Выберите дату вылета.";
                    return false;
                }

                departureDate = DateOnly.FromDateTime(selectedDepartureDate.Value);

                if (departureDate < DateOnly.FromDateTime(DateTime.Today))
                {
                    errorMessage = "Дата вылета не может быть раньше сегодняшнего дня.";
                    return false;
                }
            }

            if (!isLastFlight)
            {
                if (!int.TryParse(daysToStayText, out int days) || days < 0)
                {
                    errorMessage = "Введите целое число дней пребывания, не меньше нуля.";
                    return false;
                }

                daysToStay = days;
            }

            return true;
        }
    }
}