// 휠이 멈춘 뒤 기록을 저장하고 결과 칸의 젬을 지급하고 예정 결과를 지우는 유스케이스. 상태를 들지 않고 알림은 매니저 이벤트에 맡긴다.
public class CompleteRouletteSpinUseCase
{
    // 도는 중이고 예정 결과가 있으면 true. 같은 회차의 두 번째 완료 호출을 막는다.
    public bool CanExecute()
    {
        // 도는 중이 아니거나 예정 결과가 없으면 완료할 회차가 없다.
        RouletteManager manager = RouletteManager.Instance;
        return manager.IsSpinning && manager.Get().PendingSlot.HasValue;
    }

    // 다시 확인 → 결과 칸의 젬 개수를 읽음 → 기록 저장 → 젬 지급 → 예정 결과 지우기. 지급한 젬 개수를 돌려주고, 실행하지 못했으면 0(젬 개수는 1 이상이라 겹치지 않는다)
    public int Execute()
    {
        // 실행할 수 있는지 다시 확인한다.
        if (!CanExecute())
        {
            return 0;
        }

        // 예정 결과 칸의 젬 개수를 설정에서 읽는다.
        RouletteManager manager = RouletteManager.Instance;
        int slot = manager.Get().PendingSlot.Value;
        int gemAmount = manager.Settings.GemAmounts[slot];

        // 기록을 먼저 저장한다. 지급 뒤에 저장하면 젬만 받고 횟수가 안 줄 수 있다.
        manager.RecordSpin();

        // 젬을 지급한다.
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gem, gemAmount));

        // 지급을 마친 뒤에만 예정 결과를 지운다.
        manager.ClearPending();
        return gemAmount;
    }
}
