using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CsvHelper;

// CsvHelper로 출석 보상표 CSV 글을 줄 그릇 목록으로 읽기만 한다
public static class AttendanceRewardCsvParser
{
    // CSV 글을 줄 그릇 목록으로 읽는다. 순서는 CSV 줄 순서 그대로다
    public static IReadOnlyList<AttendanceRewardRow> Parse(string csv)
    {
        // 숫자는 나라 설정과 상관없이 읽고, 헤더는 소문자로 맞춰 대소문자를 가리지 않는다.
        var options = CsvReaderOptions.Default with
        {
            FormatProvider = CultureInfo.InvariantCulture,
            NormalizeHeaderName = name => name.ToLowerInvariant()
        };

        // CSV 글을 읽어 줄마다 그릇에 담는다.
        using CsvReader reader = CsvReader.FromText(csv, options);
        return reader.GetRecords<AttendanceRewardRow>().ToList();
    }
}
