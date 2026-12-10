
using CheapestTickets.Shared.Models;
using ClientWPFApp.Models;

namespace ClientWPFApp.Services
{
    internal static class FlightRequestBuilder
    {
        public static FlightRequest Build(IReadOnlyList<FlightInput> flightInputs, DateOnly? firstDepartureDate, int daysToSearch)
        {
            Validate(flightInputs, firstDepartureDate, daysToSearch);

            List<FlightRoute> routes = new();
            DateOnly currentDate = firstDepartureDate!.Value;

            for (int i = 0; i < flightInputs.Count; i++)
            {
                FlightInput flightInput = flightInputs[i];

                routes.Add(new FlightRoute(flightInput.Origin, flightInput.Destination, currentDate));

                if (i < flightInputs.Count - 1)
                    currentDate = currentDate.AddDays(flightInput.DaysToStay!.Value);
            }

            return new FlightRequest(routes, daysToSearch);
        }

        private static void Validate(IReadOnlyList<FlightInput> flightInputs, DateOnly? firstDepartureDate, int daysToSearch)
        {
            if (flightInputs == null || flightInputs.Count == 0)
                throw new ArgumentException("Список перелётов пуст.");

            if (!firstDepartureDate.HasValue || firstDepartureDate.Value < DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("Некорректная дата первого перелёта.");

            if (daysToSearch <= 0)
                throw new ArgumentException("Количество дней поиска должно быть больше нуля.");

            for (int i = 0; i < flightInputs.Count; i++)
            {
                FlightInput flightInput = flightInputs[i];

                if (string.IsNullOrWhiteSpace(flightInput.Origin) ||
                    string.IsNullOrWhiteSpace(flightInput.Destination) ||
                    string.Equals(flightInput.Origin, flightInput.Destination, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException($"Некорректные аэропорты в перелёте №{i + 1}.");

                if (i < flightInputs.Count - 1)
                {
                    if (!flightInput.DaysToStay.HasValue || flightInput.DaysToStay.Value < 0)
                        throw new ArgumentException($"Некорректное количество дней пребывания в перелёте №{i + 1}.");
                }
                else if (flightInput.DaysToStay.HasValue)
                {
                    throw new ArgumentException("У последнего перелёта не должно быть дней пребывания.");
                }
            }
        }
    }
}
