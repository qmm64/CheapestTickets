using System;
using System.Collections.Generic;
using System.Text;

namespace ClientWPFApp.Models
{
    internal class FlightInput
    {
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public int? DaysToStay { get; set; }
    }
}
