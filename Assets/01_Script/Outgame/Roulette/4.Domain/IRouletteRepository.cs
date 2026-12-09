using System;

// 룰렛 기록 저장 약속. 무엇을 할지만 적고 어떻게 할지는 적지 않는다
public interface IRouletteRepository
{
    public int LoadUsedCount();                  // 그날 쓴 횟수를 읽어 줘. 없으면 0
    public DateTime? LoadLastSpunDate();         // 마지막으로 돌린 날짜를 읽어 줘. 없거나 읽을 수 없으면 null
    public int? LoadPendingSlot();               // 예정 결과 칸을 읽어 줘. 없거나 읽을 수 없으면 null
    public void SaveUsedCount(int usedCount);                   // 쓴 횟수를 적어 줘
    public void SaveLastSpunDate(DateTime lastSpunDate);        // 마지막으로 돌린 날짜를 적어 줘
    public void SavePendingSlot(int? pendingSlot);              // 예정 결과 칸을 적어 줘. null이면 지워 줘
}
