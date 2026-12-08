using System;
using System.Globalization;
using UnityEngine;

// 출석 기록(받은 칸 수, 마지막 수령일)을 계정(이메일)마다 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    // 날짜를 적고 읽는 형식
    private const string DateFormat = "yyyy-MM-dd";

    // 키 끝에 붙는 값 이름
    private const string ClaimedCountKey = "ClaimedCount";
    private const string LastClaimedDateKey = "LastClaimedDate";

    // 모든 키 앞에 붙는 말. 예: {이메일}_Attendance_
    private readonly string _keyPrefix;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 값인지 알 수 없으므로 만들지 않는다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장소를 만들려면 로그인한 이메일이 필요합니다.", nameof(email));
        }

        // 계정마다 따로 저장하도록 키 앞에 이메일을 붙인다
        _keyPrefix = $"{email}_Attendance_";
    }

    public int LoadClaimedCount()
    {
        // 저장된 값이 없으면 받은 칸 수 0으로 시작한다. 범위 맞추기는 매니저가 한다
        return PlayerPrefs.GetInt(_keyPrefix + ClaimedCountKey, 0);
    }

    public DateTime? LoadLastClaimedDate()
    {
        // 저장된 문자열을 읽는다. 없으면 빈 문자열이다
        string text = PlayerPrefs.GetString(_keyPrefix + LastClaimedDateKey, string.Empty);

        // yyyy-MM-dd로 읽을 수 있으면 그 날짜, 없거나 읽을 수 없으면 받은 적 없음(null)이다
        if (DateTime.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            return date;
        }

        return null;
    }

    public void SaveClaimedCount(int claimedCount)
    {
        // 받은 칸 수를 정수로 적는다
        PlayerPrefs.SetInt(_keyPrefix + ClaimedCountKey, claimedCount);

        // 앱이 갑자기 꺼져도 남도록 디스크에 바로 쓴다
        PlayerPrefs.Save();
    }

    public void SaveLastClaimedDate(DateTime lastClaimedDate)
    {
        // 마지막 수령일을 yyyy-MM-dd 문자열로 적는다
        PlayerPrefs.SetString(_keyPrefix + LastClaimedDateKey, lastClaimedDate.ToString(DateFormat, CultureInfo.InvariantCulture));

        // 앱이 갑자기 꺼져도 남도록 디스크에 바로 쓴다
        PlayerPrefs.Save();
    }
}
