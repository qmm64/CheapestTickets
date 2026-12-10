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
        private DateOnly? _firstDepartureDate;
        private List<FlightInput> _flightInputs = new();
        private int _daysToSearch;

        public MainWindow()
        {
            InitializeComponent();
        }
    }
}