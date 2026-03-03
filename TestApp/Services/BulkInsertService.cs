using Microsoft.Data.SqlClient;
using System.Data;
using TestApp.Models;

namespace TestApp.Services
{
    public class BulkInsertService
    {
        private readonly string _connectionString;

        public BulkInsertService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task InsertAsync(List<TripRecord> records)
        {
            var table = new DataTable();

            table.Columns.Add("tpep_pickup_datetime", typeof(DateTime));
            table.Columns.Add("tpep_dropoff_datetime", typeof(DateTime));
            table.Columns.Add("passenger_count", typeof(int));
            table.Columns.Add("trip_distance", typeof(decimal));
            table.Columns.Add("store_and_fwd_flag", typeof(string));
            table.Columns.Add("PULocationID", typeof(int));
            table.Columns.Add("DOLocationID", typeof(int));
            table.Columns.Add("fare_amount", typeof(decimal));
            table.Columns.Add("tip_amount", typeof(decimal));

            foreach (var r in records)
            {
                table.Rows.Add(
                    r.PickupDateTime,
                    r.DropoffDateTime,
                    r.PassengerCount,
                    r.TripDistance,
                    r.StoreAndFwdFlag,
                    r.PULocationID,
                    r.DOLocationID,
                    r.FareAmount,
                    r.TipAmount
                );
            }

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var bulk = new SqlBulkCopy(connection)
            {
                DestinationTableName = "dbo.Trips",
                BatchSize = 5000
            };

            bulk.ColumnMappings.Add("tpep_pickup_datetime", "tpep_pickup_datetime");
            bulk.ColumnMappings.Add("tpep_dropoff_datetime", "tpep_dropoff_datetime");
            bulk.ColumnMappings.Add("passenger_count", "passenger_count");
            bulk.ColumnMappings.Add("trip_distance", "trip_distance");
            bulk.ColumnMappings.Add("store_and_fwd_flag", "store_and_fwd_flag");
            bulk.ColumnMappings.Add("PULocationID", "PULocationID");
            bulk.ColumnMappings.Add("DOLocationID", "DOLocationID");
            bulk.ColumnMappings.Add("fare_amount", "fare_amount");
            bulk.ColumnMappings.Add("tip_amount", "tip_amount");

            await bulk.WriteToServerAsync(table);
        }
    }
}
