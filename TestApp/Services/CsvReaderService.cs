using CsvHelper.Configuration;
using CsvHelper;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestApp.Services
{
    public class CsvReaderService
    {
        public IEnumerable<dynamic> ReadRaw(string path)
        {
            using var reader = new StreamReader(path);

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                BadDataFound = null,        
                MissingFieldFound = null,
                HeaderValidated = null
            };

            using var csv = new CsvReader(reader, config);

            foreach (var record in csv.GetRecords<dynamic>())
            {
                yield return record;
            }
        }
    }
}


