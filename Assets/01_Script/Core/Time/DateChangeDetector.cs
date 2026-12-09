using System;

// 마지막으로 확인한 날짜를 기억하고, 오늘 날짜가 그 날짜와 달라졌는지 알려 주는 일반 클래스. 시계를 뒤로 돌린 경우도 바뀐 것으로 본다.
public class DateChangeDetector
{
    // 마지막으로 확인한 날짜(시각 없음)
    private DateTime _lastCheckedDate;

    // 지금 날짜를 마지막으로 확인한 날짜로 두고 시작한다
    public DateChangeDetector(DateTime today)
    {
        // 시각을 뺀 날짜만 기억한다.
        _lastCheckedDate = today.Date;
    }

    // 날짜가 다르면 새 날짜를 기억하고 true, 같으면 false
    public bool HasChanged(DateTime today)
    {
        // 시각을 빼고 마지막으로 확인한 날짜와 같으면 바뀌지 않은 것이다.
        DateTime date = today.Date;
        if (date == _lastCheckedDate)
        {
            return false;
        }

        // 바뀐 날짜를 기억한다. 시계를 뒤로 돌린 경우도 바뀐 것으로 본다.
        _lastCheckedDate = date;
        return true;
    }
}
