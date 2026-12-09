using System;
using System.Collections.Generic;
using UnityEngine;

// 룰렛의 칸별 젬 개수·하루 무료 횟수·회전 시간 기획 값을 담고 검사하는 ScriptableObject.
[CreateAssetMenu(fileName = "RouletteSettings", menuName = "CapybaraClicker/Roulette Settings")]
public class RouletteSettingsSO : ScriptableObject
{
    // 룰렛 프리팹의 칸 수(GemIcon0~5). 프리팹과 함께 고쳐야 한다.
    public const int SlotCount = 6;

    [SerializeField] private int[] _gemAmounts = { 1, 2, 3, 5, 10, 30 };
    [SerializeField] private int _dailyFreeCount = 3;
    [SerializeField] private float _spinDuration = 3f;

    // 0번 칸부터 차례대로 칸마다 주는 젬 개수
    public IReadOnlyList<int> GemAmounts => _gemAmounts;

    // 하루에 무료로 돌릴 수 있는 횟수
    public int DailyFreeCount => _dailyFreeCount;

    // 휠이 도는 시간(초). 연출 값이다
    public float SpinDuration => _spinDuration;

    // 값이 잘못됐으면 예외를 던진다. 매니저가 시작할 때 부른다.
    public void Validate()
    {
        // 잘못된 이유가 있으면 그 문장으로 예외를 던진다.
        string error = FindError();
        if (error != null)
        {
            throw new InvalidOperationException(error);
        }
    }

    // 에디터에서 값을 고칠 때마다 불린다. 잘못됐으면 경고만 남기고 예외는 던지지 않는다.
    private void OnValidate()
    {
        // 잘못된 이유가 있으면 그 문장으로 경고를 남긴다.
        string error = FindError();
        if (error != null)
        {
            Debug.LogWarning(error, this);
        }
    }

    // 값을 검사하는 유일한 곳. 잘못된 이유 문장을 돌려주고, 모두 맞으면 null을 돌려준다.
    private string FindError()
    {
        // 예외·경고 앞에 붙일 에셋 이름을 만든다.
        string label = $"{nameof(RouletteSettingsSO)}: 룰렛 설정 '{name}'";

        // 칸 수는 프리팹에 맞춰 정확히 SlotCount개여야 한다.
        int count = _gemAmounts == null ? 0 : _gemAmounts.Length;
        if (count != SlotCount)
        {
            return $"{label}의 칸별 젬 개수는 {SlotCount}개여야 합니다. (지금 {count}개)";
        }

        // 칸마다 젬 개수는 1 이상이어야 한다.
        for (int i = 0; i < count; i++)
        {
            if (_gemAmounts[i] < 1)
            {
                return $"{label}의 {i}번 칸 젬 개수는 1 이상이어야 합니다. (GemAmounts[{i}] = {_gemAmounts[i]})";
            }
        }

        // 하루 무료 횟수는 1 이상이어야 한다.
        if (_dailyFreeCount < 1)
        {
            return $"{label}의 하루 무료 횟수는 1 이상이어야 합니다. (DailyFreeCount = {_dailyFreeCount})";
        }

        // 모두 맞다.
        return null;
    }
}
