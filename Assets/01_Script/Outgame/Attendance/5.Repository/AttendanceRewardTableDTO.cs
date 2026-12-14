using System.Collections.Generic;

// 서버가 보내는 출석 보상 한 줄. JSON의 키 이름과 필드 이름이 같아야 한다.
[System.Serializable]
public class AttendanceRewardDTO
{
    public int day;
    public string type;
    public double amount;
}

// 서버가 보내는 출석 보상 테이블 전체.
[System.Serializable]
public class AttendanceRewardTableDTO
{
    public List<AttendanceRewardDTO> rewards;
}
