using System;
using System.Globalization;
using CsvHelper;

// 출석 보상표 CSV 한 줄을 담는 그릇. CsvHelper 소스 생성기가 읽는 코드를 만든다
[CsvRecord]
public partial class AttendanceRewardRow
{
    // csv의 day 칸
    public int Day { get; set; }

    // csv의 type 칸. 재화 이름을 대소문자 무시로 읽고, 숫자는 받지 않는다
    [CsvConverter(typeof(CurrencyTypeNameConverter))]
    public CurrencyType Type { get; set; }

    // csv의 amount 칸. InvariantCulture 숫자
    public double Amount { get; set; }

    // type 칸을 재화 이름으로만 읽는다. CsvHelper 기본 enum 읽기는 숫자도 받아들이므로 숫자를 먼저 막는다
    private sealed class CurrencyTypeNameConverter : ICsvConverter<CurrencyType>
    {
        // type 칸을 읽는다. 숫자면 FormatException을 던져 CsvFormatException으로 감싸지게 한다
        public CurrencyType Read(CsvReader reader, int index)
        {
            // 칸의 글이 숫자면 재화 이름이 아니므로 막는다.
            string text = reader.GetString(index);
            if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
            {
                throw new FormatException($"재화 종류는 이름(Gold, Gem)으로 적어야 합니다. 숫자 '{text}'는 쓸 수 없습니다.");
            }

            // 숫자가 아니면 CsvHelper 기본 enum 읽기를 그대로 쓴다.
            return reader.Parse<CurrencyType>(index);
        }

        // type 칸을 재화 이름으로 쓴다
        public void Write(CsvWriter writer, CurrencyType value)
        {
            // 재화 이름 글로 쓴다.
            writer.WriteField(value.ToString());
        }
    }
}
