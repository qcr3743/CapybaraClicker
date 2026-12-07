// 시나리오
// "돈으로 업그레이드를 산다"처럼 여러 도메인들이 협력해서 뭔가 작업을 하는 책임

public class PurchaseUpgradeUseCase
{
    // 실행가능여부
    public bool CanExecute(UpgradeType type)
    {
        IReadOnlyUpgrade upgrade =UpgradeManager.Instance.Get(type);
        if (upgrade.IsMaxLevel)
        {
            return false;
        }
        
        Currency cost = upgrade.Cost;
        return CurrencyManager.Instance.Get(cost.Type) >= cost;
    }

    // 실행
    public bool Execute(UpgradeType type)
    {
        // 실행할 수 있는지 다시 확인한다.
        if (!CanExecute(type))
        {
            return false;
        }

        // 비용을 쓴다. 못 쓰면 레벨을 올리지 않는다.
        Currency cost = UpgradeManager.Instance.Get(type).Cost;
        if (!CurrencyManager.Instance.TrySpend(cost))
        {
            return false;
        }

        // 레벨을 올린다. 못 올리면 쓴 비용을 돌려준다.
        if (!UpgradeManager.Instance.TryLevelUp(type))
        {
            CurrencyManager.Instance.Add(cost);
            return false;
        }

        return true;
    }
}
