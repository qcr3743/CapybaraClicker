using System;

// 출석 기록 저장 약속. 무엇을 할지만 적고 어떻게 할지는 적지 않는다
public interface IAttendanceRepository
{
    public int LoadClaimedCount();              // 받은 칸 수를 읽어 줘. 없으면 0
    public DateTime? LoadLastClaimedDate();     // 마지막 수령일을 읽어 줘. 없거나 읽을 수 없으면 null
    public void SaveClaimedCount(int claimedCount);             // 받은 칸 수를 적어 줘
    public void SaveLastClaimedDate(DateTime lastClaimedDate);  // 마지막 수령일을 적어 줘
}
