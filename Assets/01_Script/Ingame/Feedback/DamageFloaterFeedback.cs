using Lean.Pool;
using UnityEngine;

// 맞은 자리 근처에 랜덤한 오프셋을 더해 대미지 숫자를 띄우는 피드백
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("대미지 숫자 프리팹")]
    [SerializeField] private DamageFloater _damageFloaterPrefab;

    [Header("랜덤 오프셋 (월드 단위)")]
    [SerializeField] private Vector2 _randomOffsetRange = new Vector2(0.3f, 0.2f);

    private void Awake()
    {
        // 프리팹 칸이 비어 있으면 오류로 알린다
        if (_damageFloaterPrefab == null)
        {
            Debug.LogError($"{nameof(DamageFloaterFeedback)}: Damage Floater Prefab이 비어 있습니다.", this);
        }
    }

    public void Play(ClickInfo clickInfo)
    {
        // 맞은 자리에 랜덤한 오프셋을 더한다
        Vector2 offset = new Vector2(
            Random.Range(-_randomOffsetRange.x, _randomOffsetRange.x),
            Random.Range(-_randomOffsetRange.y, _randomOffsetRange.y));
        Vector2 spawnPosition = clickInfo.HitPosition + offset;

        // 카피바라의 움찔에 따라 움직이지 않도록 부모 없이 풀에서 꺼낸다
        DamageFloater damageFloater = LeanPool.Spawn(_damageFloaterPrefab, spawnPosition, Quaternion.identity);

        // 오프셋을 더한 위치로 타격 정보를 다시 묶어 숫자를 띄운다
        ClickInfo floaterInfo = new ClickInfo(clickInfo.Damage, spawnPosition, clickInfo.ClickType);
        damageFloater.Show(floaterInfo);
    }
}
