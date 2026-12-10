
using ClientWPFApp.Models;

namespace ClientWPFApp.Services
{
    internal class FlightInputManager
    {
        private List<FlightInput> _flightInputs = new();

        public int FlightCount => _flightInputs.Count;
        public int CurrentFlightIndex { get; private set; }
        public DateOnly? FirstDepartureDate { get; private set; }
        public IReadOnlyList<FlightInput> FlightInputs => _flightInputs;
        public FlightInput CurrentFlightInput => _flightInputs[CurrentFlightIndex];

        public bool IsFirstFlight => CurrentFlightIndex == 0;
        public bool IsLastFlight => CurrentFlightIndex == FlightCount - 1;

        public void Initialize(int flightCount)
        {
            if (flightCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(flightCount));

            _flightInputs = Enumerable.Range(0, flightCount).Select(_ => new FlightInput()).ToList();

            CurrentFlightIndex = 0;
            FirstDepartureDate = null;
        }

        public void SaveCurrentInput(string origin, string destination, int? daysToStay, DateOnly? departureDate)
        {
            FlightInput flightInput = CurrentFlightInput;

            flightInput.Origin = origin;
            flightInput.Destination = destination;
            flightInput.DaysToStay = daysToStay;

            if (IsFirstFlight)
                FirstDepartureDate = departureDate;
        }

        public bool MoveNext()
        {
            if (IsLastFlight)
                return false;

            CurrentFlightIndex++;
            return true;
        }

        public bool MovePrevious()
        {
            if (IsFirstFlight)
                return false;

            CurrentFlightIndex--;
            return true;
        }

        public void Reset()
        {
            _flightInputs.Clear();
            CurrentFlightIndex = 0;
            FirstDepartureDate = null;
        }
    }
}
