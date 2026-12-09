using System;

// 게임 전체에서 오늘 날짜를 정하는 유일한 곳. 기기 현지 시각의 날짜를 돌려준다. 서버 시각으로 바꿀 때는 이 한 곳만 고친다.
public static class DeviceDate
{
    // 기기 현지 시각에서 시각을 뺀 오늘 날짜
    public static DateTime Today => DateTime.Now.Date;
}
