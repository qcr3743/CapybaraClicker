using System;
using System.Globalization;
using UnityEngine;

// 룰렛 기록(쓴 횟수, 마지막으로 돌린 날짜, 예정 결과)을 계정(이메일)마다 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsRouletteRepository : IRouletteRepository
{
    // 날짜를 적고 읽는 형식
    private const string DateFormat = "yyyy-MM-dd";

    // 키 끝에 붙는 값 이름
    private const string UsedCountKey = "UsedCount";
    private const string LastSpunDateKey = "LastSpunDate";
    private const string PendingSlotKey = "PendingSlot";

    // 정수 값이 없거나 읽을 수 없을 때를 알아보는 표시. 실제 값으로는 쓰지 않는다
    private const int MissingInt = int.MinValue;

    // 모든 키 앞에 붙는 말. 예: {이메일}_Roulette_
    private readonly string _keyPrefix;

    public PlayerPrefsRouletteRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 값인지 알 수 없으므로 만들지 않는다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장소를 만들려면 로그인한 이메일이 필요합니다.", nameof(email));
        }

        // 계정마다 따로 저장하도록 키 앞에 이메일을 붙인다
        _keyPrefix = $"{email}_Roulette_";
    }

    public int LoadUsedCount()
    {
        // 저장된 값이 없으면 쓴 횟수 0으로 시작한다. 범위 맞추기는 매니저가 한다
        return PlayerPrefs.GetInt(_keyPrefix + UsedCountKey, 0);
    }

    public DateTime? LoadLastSpunDate()
    {
        // 저장된 문자열을 읽는다. 없으면 빈 문자열이다
        string text = PlayerPrefs.GetString(_keyPrefix + LastSpunDateKey, string.Empty);

        // yyyy-MM-dd로 읽을 수 있으면 그 날짜, 없거나 읽을 수 없으면 돌린 적 없음(null)이다
        if (DateTime.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            return date;
        }

        return null;
    }

    public int? LoadPendingSlot()
    {
        // 값이 없거나 정수가 아니면 표시 값이 돌아온다. 범위 검사는 매니저가 한다
        int value = PlayerPrefs.GetInt(_keyPrefix + PendingSlotKey, MissingInt);

        // 표시 값이면 예정 결과 없음(null)이다
        return value == MissingInt ? (int?)null : value;
    }

    public void SaveUsedCount(int usedCount)
    {
        // 쓴 횟수를 정수로 적는다
        PlayerPrefs.SetInt(_keyPrefix + UsedCountKey, usedCount);

        // 앱이 갑자기 꺼져도 남도록 디스크에 바로 쓴다
        PlayerPrefs.Save();
    }

    public void SaveLastSpunDate(DateTime lastSpunDate)
    {
        // 마지막으로 돌린 날짜를 yyyy-MM-dd 문자열로 적는다
        PlayerPrefs.SetString(_keyPrefix + LastSpunDateKey, lastSpunDate.ToString(DateFormat, CultureInfo.InvariantCulture));

        // 앱이 갑자기 꺼져도 남도록 디스크에 바로 쓴다
        PlayerPrefs.Save();
    }

    public void SavePendingSlot(int? pendingSlot)
    {
        // 예정 결과가 있으면 정수로 적고, 없으면 키를 지운다
        if (pendingSlot.HasValue)
        {
            PlayerPrefs.SetInt(_keyPrefix + PendingSlotKey, pendingSlot.Value);
        }
        else
        {
            PlayerPrefs.DeleteKey(_keyPrefix + PendingSlotKey);
        }

        // 앱이 갑자기 꺼져도 남도록 디스크에 바로 쓴다
        PlayerPrefs.Save();
    }
}
