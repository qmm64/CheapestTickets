
using CheapestTickets.ClientCore.Services;
using CheapestTickets.Shared.Models;

namespace ClientWPFApp.Services
{
    public enum CalculationState
    {
        Started,
        Completed,
        Failed
    }

    public class CalculationStateChangedEventArgs : EventArgs
    {
        public CalculationState State { get; }

        public CalculationStateChangedEventArgs(CalculationState state)
        {
            State = state;
        }
    }

    public class FlightCalculationService
    {
        private readonly Client _client;

        public event EventHandler<CalculationStateChangedEventArgs>? StateChanged;

        public FlightCalculationService(Client client)
        {
            _client = client;
        }

        public async Task<FlightResponse?> CalculateAsync(FlightRequest request)
        {
            OnStateChanged(CalculationState.Started);

            try
            {
                FlightResponse? response = await _client.SendRequestAsync(request);

                OnStateChanged(CalculationState.Completed);

                return response;
            }
            catch
            {
                OnStateChanged(CalculationState.Failed);
                throw;
            }
        }

        private void OnStateChanged(CalculationState state)
        {
            StateChanged?.Invoke(this, new CalculationStateChangedEventArgs(state));
        }
    }
}
