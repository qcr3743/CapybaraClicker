using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 단위를 붙여 줄여 적는 확장 메서드
public static class NumberExtension
{
    private const double UnitStep = 1000d;

    private static readonly string[] Units =
    {
        "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc"
    };

    public static string ToFormattedString(this double value)
    {
        // 1000으로 나눠 가며 알맞은 단위를 고른다
        int unitIndex = 0;
        double scaled = value;
        while (scaled >= UnitStep && unitIndex < Units.Length - 1)
        {
            scaled /= UnitStep;
            unitIndex++;
        }

        // 자릿수에 맞춰 반올림하고, 1000이 되면 다음 단위로 올린다
        double rounded = Math.Round(scaled, GetDecimals(scaled, unitIndex), MidpointRounding.AwayFromZero);
        if (rounded >= UnitStep && unitIndex < Units.Length - 1)
        {
            scaled /= UnitStep;
            unitIndex++;
            rounded = Math.Round(scaled, GetDecimals(scaled, unitIndex), MidpointRounding.AwayFromZero);
        }

        // 반올림한 값 기준으로 소수 자릿수를 다시 정해 마침표 소수점으로 적는다
        int decimals = GetDecimals(rounded, unitIndex);
        return rounded.ToString("F" + decimals, CultureInfo.InvariantCulture) + Units[unitIndex];
    }

    // 단위가 없으면 0자리, 있으면 100 이상 0자리·10 이상 1자리·그 아래 2자리
    private static int GetDecimals(double scaled, int unitIndex)
    {
        if (unitIndex == 0 || scaled >= 100d)
        {
            return 0;
        }

        return scaled >= 10d ? 1 : 2;
    }
}
