 Input CSV timestamps are in EST timezone
 Missing or invalid numeric values are replaced with 0
 Store and Fwd Flag: "Y" -> "Yes", "N" or other -> "No"
 Duplicates are detected using (pickup, dropoff, passenger_count)
 Bulk insertion is optimized using SqlBulkCopy with BatchSize=5000

 Number of rows in dbo.Trips after running the ETL program: 29889

 For a 10 GB CSV file, I would process the data in streams instead of loading it all into memory.
 I’d read, clean, and bulk-insert chunks of rows sequentially, use batch inserts, temporarily disable 
 indexes during insertion, and log duplicates/errors incrementally to reduce memory usage and improve 
 performance
