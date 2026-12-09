using System;
using NUnit.Framework;

// 칸 번호로 휠이 멈출 각도와 이어서 돌 끝 각도를 휠 배치대로 계산하는지 확인하는 테스트.
public class RouletteWheelAngleTests
{
    // 각도 비교 허용 오차(부동소수점 오차)
    private const float Tolerance = 0.001f;

    // ---------- GetStopAngle ----------

    [TestCase(0, 330f)]
    [TestCase(1, 270f)]
    [TestCase(2, 210f)]
    [TestCase(3, 150f)]
    [TestCase(4, 90f)]
    [TestCase(5, 30f)]
    public void N번_칸을_Pin_아래에_세우는_각도는_0_이상_360_미만의_스펙_표_값이다(int slot, float expectedAngle)
    {
        // 실행: 멈출 각도를 구한다.
        float angle = RouletteWheelAngle.GetStopAngle(slot);

        // 확인: 스펙 표(−30°, −90°, −150°, −210°, −270°, −330°)와 360° 차이로 같아야 한다.
        Assert.That(angle, Is.EqualTo(expectedAngle).Within(Tolerance));
    }

    [TestCase(-1)]
    [TestCase(6)]
    public void 칸_번호가_범위_밖이면_ArgumentOutOfRangeException을_던진다(int slot)
    {
        // 실행: 범위 밖 칸으로 멈출 각도를 구한다.
        TestDelegate getAngle = () => RouletteWheelAngle.GetStopAngle(slot);

        // 확인: ArgumentOutOfRangeException이 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(getAngle);
    }

    // ---------- GetSpinEndAngle ----------

    [Test]
    public void 끝_각도는_현재_각도보다_작다()
    {
        // 실행: 현재 각도 0에서 3번 칸으로 5바퀴 돌 끝 각도를 구한다.
        float end = RouletteWheelAngle.GetSpinEndAngle(0f, 3, 5);

        // 확인: 시계 방향이라 각도가 줄어들어야 한다.
        Assert.That(end, Is.LessThan(0f));
    }

    [TestCase(0f, 0)]
    [TestCase(0f, 5)]
    [TestCase(330f, 0)]
    [TestCase(330f, 2)]
    [TestCase(-725f, 4)]
    [TestCase(123.4f, 1)]
    [TestCase(30f, 5)]
    public void 현재_각도에서_끝_각도까지_최소_5바퀴_돈다(float currentZ, int slot)
    {
        // 실행: 5바퀴 이상 돌 끝 각도를 구한다.
        float end = RouletteWheelAngle.GetSpinEndAngle(currentZ, slot, 5);

        // 확인: 돈 각도가 5 × 360 이상이어야 한다.
        Assert.That(currentZ - end, Is.GreaterThanOrEqualTo(5 * 360f - Tolerance));
    }

    [TestCase(0f, 0)]
    [TestCase(0f, 5)]
    [TestCase(330f, 0)]
    [TestCase(330f, 2)]
    [TestCase(-725f, 4)]
    [TestCase(123.4f, 1)]
    [TestCase(30f, 5)]
    public void 끝_각도를_360으로_나눈_나머지는_그_칸의_멈출_각도와_같다(float currentZ, int slot)
    {
        // 실행: 끝 각도를 구한다.
        float end = RouletteWheelAngle.GetSpinEndAngle(currentZ, slot, 5);

        // 확인: 360° 차이를 무시하면 멈출 각도와 같아야 한다.
        float remainder = ((end % 360f) + 360f) % 360f;
        float stop = RouletteWheelAngle.GetStopAngle(slot);
        float difference = Math.Abs(remainder - stop);
        Assert.That(Math.Min(difference, 360f - difference), Is.LessThan(Tolerance));
    }

    [TestCase(330f, 0)]
    [TestCase(270f, 1)]
    public void 이미_그_칸_각도에_서_있어도_최소_바퀴_수만큼_더_돈다(float currentZ, int slot)
    {
        // 실행: 이미 멈출 각도에 있는 휠이 같은 칸으로 5바퀴 돌 끝 각도를 구한다.
        float end = RouletteWheelAngle.GetSpinEndAngle(currentZ, slot, 5);

        // 확인: 제자리가 아니라 정확히 5바퀴(1800°) 돌아야 한다.
        Assert.That(currentZ - end, Is.EqualTo(5 * 360f).Within(Tolerance));
    }

    [Test]
    public void 바퀴_수가_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행: 0바퀴로 끝 각도를 구한다.
        TestDelegate getAngle = () => RouletteWheelAngle.GetSpinEndAngle(0f, 0, 0);

        // 확인: ArgumentOutOfRangeException이 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(getAngle);
    }

    [Test]
    public void 끝_각도를_구할_때도_칸_번호가_범위_밖이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행: 범위 밖 칸으로 끝 각도를 구한다.
        TestDelegate getAngle = () => RouletteWheelAngle.GetSpinEndAngle(0f, 6, 5);

        // 확인: ArgumentOutOfRangeException이 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(getAngle);
    }
}
