using Lean.Pool;
using UnityEngine;

// 플레이어가 직접(수동) 클릭한 바로 그 자리에 이펙트를 생성하는 피드백
public class EffectFeedback : MonoBehaviour, IFeedback
{
    [Header("이펙트 프리팹")]
    [SerializeField] private GameObject _effectPrefab;

    [Header("수명 (초)")]
    [SerializeField] private float _effectLifetime = 1f;

    private void Awake()
    {
        // 프리팹 칸이 비어 있으면 오류로 알린다
        if (_effectPrefab == null)
        {
            Debug.LogError($"{nameof(EffectFeedback)}: Effect Prefab이 비어 있습니다.", this);
        }
    }

    public void Play(ClickInfo clickInfo)
    {
        // 오리의 자동 공격에는 이펙트를 만들지 않는다
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 카피바라의 움찔에 따라 움직이지 않도록 부모 없이 클릭한 자리에 정확히 풀에서 꺼낸다
        GameObject effect = LeanPool.Spawn(_effectPrefab, clickInfo.HitPosition, Quaternion.identity);

        // 수명이 지나면 풀로 돌려보낸다
        LeanPool.Despawn(effect, _effectLifetime);
    }
}
