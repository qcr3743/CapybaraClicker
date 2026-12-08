using UnityEngine;

// 피버의 필요 클릭 수·지속 시간·대미지 배율 기획 값을 담는 ScriptableObject.
[CreateAssetMenu(fileName = "FeverSettings", menuName = "CapybaraClicker/Fever Settings")]
public class FeverSettingsSO : ScriptableObject
{
    [SerializeField] private int _requiredClicks;
    [SerializeField] private float _duration;
    [SerializeField] private double _damageMultiplier;

    // 게이지를 가득 채우는 손 클릭 횟수
    public int RequiredClicks => _requiredClicks;

    // 피버가 이어지는 게임 시간(초)
    public float Duration => _duration;

    // 피버 동안 대미지에 곱하는 값
    public double DamageMultiplier => _damageMultiplier;
}
