// 업그레이드 레벨 저장 약속. 무엇을 할지만 적고 어떻게 할지는 적지 않는다
public interface IUpgradeRepository
{
    public int Load(UpgradeType type);             // 이 종류의 레벨을 읽어 줘
    public void Save(UpgradeType type, int level); // 이 종류의 레벨을 적어 줘
}
