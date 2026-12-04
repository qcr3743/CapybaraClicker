// 저장 약속. 무엇을 할지만 적고 어떻게 할지는 적지 않습니다
public interface ICurrencyRepository
{
    public double Load(CurrencyType type);                // 이 종류의 잔액을 읽어 줘
    public void Save(CurrencyType type, double balance);  // 이 종류의 잔액을 적어 줘
}
