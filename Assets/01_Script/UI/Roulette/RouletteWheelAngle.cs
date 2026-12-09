using System;

// 칸 번호로 휠(Wheel)이 멈출 Z 각도와 이어서 돌 끝 각도를 계산하는 순수 함수 모음.
// 프리팹에서 N번 칸의 중심은 휠 중심에서 (120° + 60° × N) 방향(오른쪽 0°, 반시계)이고 Pin은 위쪽(90°)이다.
// 프리팹에서 칸 배치를 바꾸면 StopAngleOffset과 SlotStep을 함께 고쳐야 한다.
public static class RouletteWheelAngle
{
    // 0번 칸을 Pin(위쪽) 아래에 세우는 Z 각도
    private const float StopAngleOffset = -30f;

    // 칸 하나가 차지하는 각도
    private const float SlotStep = 60f;

    // 한 바퀴
    private const float FullTurn = 360f;

    // slot번 칸을 Pin 아래에 세우는 Z 각도를 0 이상 360 미만으로 돌려준다
    public static float GetStopAngle(int slot)
    {
        // 칸 번호는 0~5여야 한다.
        if (slot < 0 || slot >= RouletteSettingsSO.SlotCount)
        {
            throw new ArgumentOutOfRangeException(nameof(slot), slot, $"칸 번호는 0~{RouletteSettingsSO.SlotCount - 1}이어야 합니다.");
        }

        // −30° − 60° × N을 0 이상 360 미만으로 맞춘다.
        return Mod(StopAngleOffset - SlotStep * slot);
    }

    // 현재 각도에서 시계 방향(각도가 줄어드는 쪽)으로 최소 turns바퀴 돈 뒤 slot번 칸이 Pin 아래에 서는 끝 각도를 돌려준다
    public static float GetSpinEndAngle(float currentZ, int slot, int turns)
    {
        // 적어도 한 바퀴는 돌아야 끝 각도가 현재 각도보다 작다.
        if (turns < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(turns), turns, "바퀴 수는 1 이상이어야 합니다.");
        }

        // 멈출 각도를 구한다. 칸 번호 검사도 여기서 한다.
        float stopAngle = GetStopAngle(slot);

        // 현재 각도에서 turns바퀴 돈 각도 이하로 내려가면서 멈출 각도와 360° 차이로 같은 가장 큰 값을 고른다.
        float limit = currentZ - turns * FullTurn;
        return limit - Mod(limit - stopAngle);
    }

    // 각도를 0 이상 360 미만으로 맞춘다
    private static float Mod(float angle)
    {
        return ((angle % FullTurn) + FullTurn) % FullTurn;
    }
}
