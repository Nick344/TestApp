using TestApp.Services;

var connectionString =
    "Server=(localdb)\\MSSQLLocalDB;Database=TaxiEtlDb;Trusted_Connection=True;";

var csvPath = "input.csv";
var duplicatesPath = "duplicates.csv";

var reader = new CsvReaderService();
var cleaner = new DataCleanerService();
var bulk = new BulkInsertService(connectionString);
var duplicateExporter = new DuplicateExportService();

Console.WriteLine("Reading CSV...");
var raw = reader.ReadRaw(csvPath);

Console.WriteLine("Cleaning data...");
var (clean, duplicates) = cleaner.CleanData(raw);

Console.WriteLine($"Duplicates found: {duplicates.Count}");

duplicateExporter.Save(duplicatesPath, duplicates);

Console.WriteLine("Bulk inserting...");
await bulk.InsertAsync(clean);

Console.WriteLine("Done.");
