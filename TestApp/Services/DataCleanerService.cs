using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestApp.Models;

namespace TestApp.Services
{
    public class DataCleanerService
    {
        private readonly TimeZoneInfo _estZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");

        public (List<TripRecord> Clean, List<TripRecord> Duplicates)
            CleanData(IEnumerable<dynamic> rawRecords)
        {
            var uniqueKeys = new HashSet<string>();
            var cleanList = new List<TripRecord>();
            var duplicates = new List<TripRecord>();

            foreach (var r in rawRecords)
            {
                try
                {
                    var pickup = ParseUtc(r.tpep_pickup_datetime?.ToString());
                    var dropoff = ParseUtc(r.tpep_dropoff_datetime?.ToString());

                    int passenger = SafeInt(r.passenger_count);
                    decimal distance = SafeDecimal(r.trip_distance);
                    decimal fare = SafeDecimal(r.fare_amount);
                    decimal tip = SafeDecimal(r.tip_amount);

                    var key = $"{pickup}-{dropoff}-{passenger}";

                    var record = new TripRecord
                    {
                        PickupDateTime = pickup,
                        DropoffDateTime = dropoff,
                        PassengerCount = passenger,
                        TripDistance = distance,
                        StoreAndFwdFlag = NormalizeFlag(r.store_and_fwd_flag?.ToString()),
                        PULocationID = SafeInt(r.PULocationID),
                        DOLocationID = SafeInt(r.DOLocationID),
                        FareAmount = fare,
                        TipAmount = tip
                    };

                    if (!uniqueKeys.Add(key))
                        duplicates.Add(record);
                    else
                        cleanList.Add(record);
                }
                catch
                {
                    continue;
                }
            }

            return (cleanList, duplicates);
        }

        private DateTime ParseUtc(string? value)
        {
            var localTime = DateTime.Parse(value!, CultureInfo.InvariantCulture);
            return TimeZoneInfo.ConvertTimeToUtc(localTime, _estZone);
        }

        private int SafeInt(object value)
        {
            return int.TryParse(value?.ToString(), out var result)
                ? result
                : 0;
        }

        private decimal SafeDecimal(object value)
        {
            return decimal.TryParse(value?.ToString(), out var result)
                ? result
                : 0m;
        }

        private string NormalizeFlag(string? flag)
        {
            flag = flag?.Trim();

            return flag switch
            {
                "Y" => "Yes",
                "N" => "No",
                _ => "No"
            };
        }
    }
}
