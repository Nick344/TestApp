using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestApp.Models
{
    public class TripRecord
    {
        public DateTime PickupDateTime { get; set; }
        public DateTime DropoffDateTime { get; set; }

        public int PassengerCount { get; set; }
        public decimal TripDistance { get; set; }

        public string StoreAndFwdFlag { get; set; } = string.Empty;

        public int PULocationID { get; set; }
        public int DOLocationID { get; set; }

        public decimal FareAmount { get; set; }
        public decimal TipAmount { get; set; }
    }
}
