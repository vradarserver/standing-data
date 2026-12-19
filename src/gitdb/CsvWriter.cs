using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace GitDB
{
    class CsvWriter
    {
        public IReadOnlyList<string> GenerateLines<T>(
            IEnumerable<T> sortedRecords,
            IEnumerable<string> columnNames,
            Func<T, CsvWriter, IEnumerable<string>> formatValues,
            Func<T, bool> filterRecords = null
        )
        {
            var result = new List<string>();

            WriteHeader(result, columnNames);

            foreach(var record in sortedRecords) {
                if(filterRecords == null || filterRecords(record)) {
                    WriteValues(result, formatValues(record, this));
                }
            }

            return result;
        }

        private void WriteHeader(List<string> lines, IEnumerable<string> columnNames)
        {
            lines.Add(
                String.Join(",", columnNames.Select(r => Format(r)))
            );
        }

        private void WriteValues(List<string> lines, IEnumerable<string> values)
        {
            lines.Add(
                String.Join(",", values)
            );
        }

        private static readonly char[] _NeedQuotesFor = new char[] { ',', '"', '\r', '\n', '\t', };

        public string Format(string value)
        {
            var normalised = value ?? "";

            if(normalised.IndexOfAny(_NeedQuotesFor) != -1) {
                normalised = normalised
                    .Replace("\"", "\"\"")
                    .Replace("\r\n", "\\n")
                    .Replace("\r", "\\n")
                    .Replace("\n", "\\n")
                    .Replace("\t", "\\t");
                normalised = $"\"{normalised}\"";
            }

            return normalised;
        }

        public string Format(bool value) => FormatNumberBool(value);

        public string Format(double value, int decimals) => value.ToString($"N{decimals}", CultureInfo.InvariantCulture);

        public string Format(int? value) => value == null ? "" : value.Value.ToString(CultureInfo.InvariantCulture);

        public string FormatNumberBool(bool value) => value ? "1" : "0";
    }
}
