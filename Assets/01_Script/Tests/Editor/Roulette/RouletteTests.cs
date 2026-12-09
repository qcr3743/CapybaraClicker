using System;
using NUnit.Framework;

// 룰렛 기록이 남은 횟수·결과 칸 뽑기·멈출 때 기록·예정 결과 지우기를 룰렛 규칙대로 계산하는지 확인하는 테스트.
public class RouletteTests
{
    // 테스트에서 고정한 오늘 날짜. 어제·내일은 이 날짜에서 센다.
    private static readonly DateTime Today = new DateTime(2026, 3, 15);

    private static readonly DateTime Yesterday = Today.AddDays(-1);

    private static readonly DateTime Tomorrow = Today.AddDays(1);

    // 테스트에서 쓰는 하루 무료 횟수(기본 값과 같다).
    private const int DailyCount = 3;

    // ---------- Roulette 생성자 ----------

    [Test]
    public void 하루_횟수_3_쓴_횟수_1_마지막_날짜_어제_예정_결과_4를_넣으면_네_값을_그대로_읽는다()
    {
        // 준비와 실행: 네 값을 넣어 기록을 만든다.
        Roulette roulette = new Roulette(3, 1, Yesterday, 4);

        // 확인: 넣은 값이 그대로 읽혀야 한다.
        Assert.That(roulette.DailyCount, Is.EqualTo(3));
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
        Assert.That(roulette.LastSpunDate, Is.EqualTo(Yesterday));
        Assert.That(roulette.PendingSlot, Is.EqualTo(4));
    }

    [Test]
    public void 마지막_날짜에_시각이_섞여_있으면_시각을_뺀_날짜로_담는다()
    {
        // 준비와 실행: 어제 15시 30분을 넣어 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 1, Yesterday.AddHours(15.5), null);

        // 확인: 시각이 없는 어제여야 한다.
        Assert.That(roulette.LastSpunDate, Is.EqualTo(Yesterday));
    }

    [Test]
    public void 하루_횟수_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비와 실행: 하루 횟수 0으로 기록을 만든다.
        TestDelegate create = () => new Roulette(0, 0, null, null);

        // 확인: ArgumentOutOfRangeException이 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 하루_횟수_1이면_예외를_던지지_않는다()
    {
        // 준비와 실행: 하루 횟수 1로 기록을 만든다.
        TestDelegate create = () => new Roulette(1, 0, null, null);

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(create);
    }

    [Test]
    public void 쓴_횟수가_음수면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비와 실행: 쓴 횟수 -1로 기록을 만든다.
        TestDelegate create = () => new Roulette(DailyCount, -1, null, null);

        // 확인: ArgumentOutOfRangeException이 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 쓴_횟수_0이면_예외를_던지지_않는다()
    {
        // 준비와 실행: 쓴 횟수 0으로 기록을 만든다.
        TestDelegate create = () => new Roulette(DailyCount, 0, null, null);

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(create);
    }

    [Test]
    public void 예정_결과가_음수면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비와 실행: 예정 결과 -1로 기록을 만든다.
        TestDelegate create = () => new Roulette(DailyCount, 0, null, -1);

        // 확인: ArgumentOutOfRangeException이 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 예정_결과가_6이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비와 실행: 예정 결과 6으로 기록을 만든다.
        TestDelegate create = () => new Roulette(DailyCount, 0, null, 6);

        // 확인: ArgumentOutOfRangeException이 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [TestCase(0)]
    [TestCase(5)]
    public void 예정_결과가_0_또는_5면_예외를_던지지_않는다(int pendingSlot)
    {
        // 준비와 실행: 경계 값 예정 결과로 기록을 만든다.
        TestDelegate create = () => new Roulette(DailyCount, 0, null, pendingSlot);

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(create);
    }

    [Test]
    public void 예정_결과가_null이면_예외를_던지지_않는다()
    {
        // 준비와 실행: 예정 결과 없음으로 기록을 만든다.
        TestDelegate create = () => new Roulette(DailyCount, 0, null, null);

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(create);
    }

    // ---------- GetRemainingCount ----------

    [Test]
    public void 돌린_적_없으면_남은_횟수는_하루_횟수다()
    {
        // 준비: 돌린 적 없는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, null);

        // 실행과 확인: 남은 횟수가 하루 횟수여야 한다.
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(3));
    }

    [TestCase(0, 3)]
    [TestCase(1, 2)]
    [TestCase(3, 0)]
    public void 같은_날_쓴_횟수만큼_남은_횟수가_줄어든다(int usedCount, int expectedRemaining)
    {
        // 준비: 오늘 돌린 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, usedCount, Today, null);

        // 실행과 확인: 남은 횟수가 하루 횟수 − 쓴 횟수여야 한다.
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(expectedRemaining));
    }

    [TestCase(1)]
    [TestCase(3)]
    [TestCase(10)]
    public void 오늘이_마지막_날짜보다_하루_뒤면_쓴_횟수와_관계없이_다시_채워진다(int usedCount)
    {
        // 준비: 어제 돌린 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, usedCount, Yesterday, null);

        // 실행과 확인: 오늘 남은 횟수가 하루 횟수여야 한다.
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(3));
    }

    [Test]
    public void 오늘이_마지막_날짜보다_하루_앞이면_다시_채우지_않는다()
    {
        // 준비: 내일 쓴 횟수 1로 돌린 기록을 만든다(시계를 뒤로 돌린 경우).
        Roulette roulette = new Roulette(DailyCount, 1, Tomorrow, null);

        // 실행과 확인: 남은 횟수가 하루 횟수 − 쓴 횟수여야 한다.
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(2));
    }

    [Test]
    public void 쓴_횟수가_하루_횟수보다_크면_남은_횟수는_0이다()
    {
        // 준비: 하루 횟수 3인데 오늘 5번 쓴 기록을 만든다(설정 값을 줄인 경우).
        Roulette roulette = new Roulette(DailyCount, 5, Today, null);

        // 실행과 확인: 남은 횟수가 음수가 아닌 0이어야 한다.
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(0));
    }

    [Test]
    public void 오늘에_시각이_섞여_있어도_날짜만_비교한다()
    {
        // 준비: 오늘 3번 다 쓴 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 3, Today, null);

        // 실행과 확인: 오늘 23시 59분이어도 같은 날이라 남은 횟수가 0이어야 한다.
        Assert.That(roulette.GetRemainingCount(Today.AddHours(23.99)), Is.EqualTo(0));
    }

    // ---------- CanSpin ----------

    [Test]
    public void 남은_횟수가_1_이상이면_CanSpin은_true다()
    {
        // 준비: 오늘 2번 쓴 기록을 만든다(남은 횟수 1).
        Roulette roulette = new Roulette(DailyCount, 2, Today, null);

        // 실행과 확인: 돌릴 수 있어야 한다.
        Assert.That(roulette.CanSpin(Today), Is.True);
    }

    [Test]
    public void 남은_횟수가_0이면_CanSpin은_false다()
    {
        // 준비: 오늘 3번 다 쓴 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 3, Today, null);

        // 실행과 확인: 돌릴 수 없어야 한다.
        Assert.That(roulette.CanSpin(Today), Is.False);
    }

    // ---------- ReserveSlot ----------

    [TestCase(0.0, 0)]
    [TestCase(0.1, 0)]
    [TestCase(0.5, 3)]
    [TestCase(0.999999, 5)]
    public void 예정_결과가_없으면_난수에_floor_난수_곱하기_6번_칸을_돌려준다(double random, int expectedSlot)
    {
        // 준비: 예정 결과가 없는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, null);

        // 실행: 난수로 칸을 뽑는다.
        int slot = roulette.ReserveSlot(random);

        // 확인: 기대한 칸이어야 한다.
        Assert.That(slot, Is.EqualTo(expectedSlot));
    }

    [Test]
    public void 난수가_6분의_1이면_1번_칸이다()
    {
        // 준비: 예정 결과가 없는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, null);

        // 실행과 확인: 1/6은 0번 칸이 아니라 1번 칸의 시작이다.
        Assert.That(roulette.ReserveSlot(1d / 6d), Is.EqualTo(1));
    }

    [Test]
    public void 난수가_1에_가장_가까운_값이면_5번_칸이다()
    {
        // 준비: 예정 결과가 없는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, null);

        // 실행과 확인: 1 바로 아래 값은 부동소수점 오차가 있어도 5번을 넘지 않는다.
        Assert.That(roulette.ReserveSlot(0.9999999999999999d), Is.EqualTo(5));
    }

    [Test]
    public void 난수가_음수면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 예정 결과가 없는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, null);

        // 실행: 난수 -0.1로 칸을 뽑는다.
        TestDelegate reserve = () => roulette.ReserveSlot(-0.1);

        // 확인: ArgumentOutOfRangeException이 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(reserve);
    }

    [Test]
    public void 난수가_1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 예정 결과가 없는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, null);

        // 실행: 난수 1.0으로 칸을 뽑는다. 1은 범위 밖이다.
        TestDelegate reserve = () => roulette.ReserveSlot(1.0);

        // 확인: ArgumentOutOfRangeException이 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(reserve);
    }

    [Test]
    public void 난수가_NaN이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 예정 결과가 없는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, null);

        // 실행: 난수 NaN으로 칸을 뽑는다.
        TestDelegate reserve = () => roulette.ReserveSlot(double.NaN);

        // 확인: ArgumentOutOfRangeException이 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(reserve);
    }

    [Test]
    public void 새로_뽑은_칸은_PendingSlot에_저장된다()
    {
        // 준비: 예정 결과가 없는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, null);

        // 실행: 난수 0.5(3번 칸)로 칸을 뽑는다.
        roulette.ReserveSlot(0.5);

        // 확인: 예정 결과가 3번 칸이어야 한다.
        Assert.That(roulette.PendingSlot, Is.EqualTo(3));
    }

    [Test]
    public void 예정_결과가_있으면_난수와_관계없이_그_칸을_돌려준다()
    {
        // 준비: 예정 결과 2번인 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, 2);

        // 실행: 난수 0.999(5번 칸)로 칸을 뽑는다.
        int slot = roulette.ReserveSlot(0.999);

        // 확인: 난수가 아니라 예정 결과 2번이어야 한다.
        Assert.That(slot, Is.EqualTo(2));
    }

    [Test]
    public void 예정_결과가_있으면_범위_밖_난수도_예외_없이_예정_결과를_돌려준다()
    {
        // 준비: 예정 결과 4번인 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, 4);

        // 실행: 범위 밖 난수 5.0으로 칸을 뽑는다.
        int slot = roulette.ReserveSlot(5.0);

        // 확인: 난수를 보지 않으므로 예외 없이 예정 결과 4번이어야 한다.
        Assert.That(slot, Is.EqualTo(4));
    }

    [Test]
    public void 예정_결과가_있으면_PendingSlot은_그대로다()
    {
        // 준비: 예정 결과 2번인 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, 2);

        // 실행: 다른 난수로 칸을 뽑는다.
        roulette.ReserveSlot(0.999);

        // 확인: 예정 결과가 그대로 2번이어야 한다.
        Assert.That(roulette.PendingSlot, Is.EqualTo(2));
    }

    [Test]
    public void 두_번_연속_뽑으면_두_번째_난수가_달라도_같은_칸이다()
    {
        // 준비: 예정 결과가 없는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, null);

        // 실행: 처음에는 0번 칸 난수, 두 번째는 5번 칸 난수로 뽑는다.
        int first = roulette.ReserveSlot(0.0);
        int second = roulette.ReserveSlot(0.999);

        // 확인: 두 번째도 처음과 같은 칸이어야 한다(끄고 다시 돌려 결과를 고를 수 없다).
        Assert.That(second, Is.EqualTo(first));
    }

    [Test]
    public void 예정_결과가_있어도_남은_횟수는_줄지_않는다()
    {
        // 준비: 예정 결과가 있는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, Today, 1);

        // 실행: 칸을 뽑는다.
        roulette.ReserveSlot(0.0);

        // 확인: 횟수는 멈출 때 쓰므로 남은 횟수가 그대로 3이어야 한다.
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(3));
    }

    // ---------- RecordSpin ----------

    [Test]
    public void 돌린_적_없을_때_기록하면_쓴_횟수_1_마지막_날짜는_누른_날이다()
    {
        // 준비: 돌린 적 없고 예정 결과가 있는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, 2);

        // 실행: 오늘 누른 회차를 기록한다.
        roulette.RecordSpin(Today);

        // 확인: 쓴 횟수 1, 마지막 날짜 오늘이어야 한다.
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
        Assert.That(roulette.LastSpunDate, Is.EqualTo(Today));
    }

    [Test]
    public void 같은_날_기록하면_쓴_횟수가_1_늘고_날짜는_그대로다()
    {
        // 준비: 오늘 1번 돌렸고 예정 결과가 있는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 1, Today, 2);

        // 실행: 오늘 누른 회차를 기록한다.
        roulette.RecordSpin(Today);

        // 확인: 쓴 횟수 2, 마지막 날짜 오늘 그대로여야 한다.
        Assert.That(roulette.UsedCount, Is.EqualTo(2));
        Assert.That(roulette.LastSpunDate, Is.EqualTo(Today));
    }

    [Test]
    public void 누른_날이_마지막_날짜보다_뒤면_쓴_횟수가_1로_바뀌고_날짜는_누른_날이다()
    {
        // 준비: 어제 3번 다 쓰고 예정 결과가 있는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 3, Yesterday, 2);

        // 실행: 오늘 누른 회차를 기록한다.
        roulette.RecordSpin(Today);

        // 확인: 쓴 횟수 1, 마지막 날짜 오늘이어야 한다.
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
        Assert.That(roulette.LastSpunDate, Is.EqualTo(Today));
    }

    [Test]
    public void 누른_날이_마지막_날짜보다_앞이면_쓴_횟수가_1_늘고_날짜는_그대로다()
    {
        // 준비: 내일 1번 돌렸고 예정 결과가 있는 기록을 만든다(시계를 뒤로 돌린 경우).
        Roulette roulette = new Roulette(DailyCount, 1, Tomorrow, 2);

        // 실행: 오늘 누른 회차를 기록한다.
        roulette.RecordSpin(Today);

        // 확인: 쓴 횟수 2, 마지막 날짜 내일 그대로여야 한다.
        Assert.That(roulette.UsedCount, Is.EqualTo(2));
        Assert.That(roulette.LastSpunDate, Is.EqualTo(Tomorrow));
    }

    [Test]
    public void 누른_날에_시각이_섞여_있으면_시각을_뺀_날짜를_기록한다()
    {
        // 준비: 돌린 적 없고 예정 결과가 있는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, 2);

        // 실행: 오늘 23시 59분에 누른 회차를 기록한다.
        roulette.RecordSpin(Today.AddHours(23.99));

        // 확인: 마지막 날짜가 시각 없는 오늘이어야 한다.
        Assert.That(roulette.LastSpunDate, Is.EqualTo(Today));
    }

    [Test]
    public void 예정_결과가_없으면_기록할_때_InvalidOperationException을_던진다()
    {
        // 준비: 예정 결과가 없는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, null);

        // 실행: 기록한다.
        TestDelegate record = () => roulette.RecordSpin(Today);

        // 확인: InvalidOperationException이 나야 한다.
        Assert.Throws<InvalidOperationException>(record);
    }

    [Test]
    public void 예정_결과가_없어_기록에_실패하면_쓴_횟수는_그대로다()
    {
        // 준비: 예정 결과가 없는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 1, Today, null);

        // 실행: 기록을 시도하고 예외는 받아 둔다.
        Assert.Throws<InvalidOperationException>(() => roulette.RecordSpin(Today));

        // 확인: 쓴 횟수가 바뀌지 않아야 한다.
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
    }

    [Test]
    public void 기록해도_예정_결과는_지워지지_않는다()
    {
        // 준비: 예정 결과 2번인 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, 2);

        // 실행: 기록한다.
        roulette.RecordSpin(Today);

        // 확인: 예정 결과는 지급을 마친 뒤 ClearPending이 지우므로 그대로 2번이어야 한다.
        Assert.That(roulette.PendingSlot, Is.EqualTo(2));
    }

    [Test]
    public void 마지막_회차를_기록하면_남은_횟수가_0이_된다()
    {
        // 준비: 오늘 2번 썼고 예정 결과가 있는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 2, Today, 2);

        // 실행: 오늘 누른 마지막 회차를 기록한다.
        roulette.RecordSpin(Today);

        // 확인: 남은 횟수가 0이고 더 돌릴 수 없어야 한다.
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(0));
        Assert.That(roulette.CanSpin(Today), Is.False);
    }

    // ---------- ClearPending ----------

    [Test]
    public void ClearPending을_부르면_PendingSlot이_null이_된다()
    {
        // 준비: 예정 결과 3번인 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, 3);

        // 실행: 예정 결과를 지운다.
        roulette.ClearPending();

        // 확인: 예정 결과가 없어야 한다.
        Assert.That(roulette.PendingSlot, Is.Null);
    }

    [Test]
    public void 예정_결과가_없을_때_ClearPending을_불러도_예외를_던지지_않는다()
    {
        // 준비: 예정 결과가 없는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 0, null, null);

        // 실행: 예정 결과를 지운다.
        TestDelegate clear = () => roulette.ClearPending();

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(clear);
    }

    [Test]
    public void 지운_뒤에는_ReserveSlot이_새로_뽑는다()
    {
        // 준비: 예정 결과 2번인 기록을 만들어 지운다.
        Roulette roulette = new Roulette(DailyCount, 0, null, 2);
        roulette.ClearPending();

        // 실행: 난수 0.999(5번 칸)로 칸을 뽑는다.
        int slot = roulette.ReserveSlot(0.999);

        // 확인: 이전 예정 결과가 아니라 난수대로 5번이어야 한다.
        Assert.That(slot, Is.EqualTo(5));
    }

    // ---------- 날짜 경계 시나리오 (spec-fixed.md '돌리기 규칙', '엣지 케이스') ----------

    [Test]
    public void 자정_직전에_눌러_자정_뒤에_멈추면_누른_날_어제의_쓴_횟수가_늘고_날짜는_어제다()
    {
        // 준비: 어제 2번 썼고 어제 마지막 회차를 눌러 예정 결과가 있는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 2, Yesterday, 2);

        // 실행: 자정이 지난 뒤 멈췄지만 누른 날(어제) 기준으로 기록한다.
        roulette.RecordSpin(Yesterday);

        // 확인: 쓴 횟수 3, 마지막 날짜 어제 그대로여야 한다.
        Assert.That(roulette.UsedCount, Is.EqualTo(3));
        Assert.That(roulette.LastSpunDate, Is.EqualTo(Yesterday));
    }

    [Test]
    public void 자정_직전에_눌러_자정_뒤에_멈추면_새_날의_남은_횟수는_하루_횟수_그대로다()
    {
        // 준비: 어제 2번 썼고 어제 마지막 회차를 눌러 예정 결과가 있는 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 2, Yesterday, 2);

        // 실행: 누른 날(어제) 기준으로 기록한다.
        roulette.RecordSpin(Yesterday);

        // 확인: 오늘 기준 남은 횟수가 줄지 않은 3(RemainingText 3/3)이어야 한다.
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(3));
    }

    [Test]
    public void 어제_눌렀다가_꺼져_예정_결과가_남은_채_오늘_누르면_그_칸이_나오고_오늘_첫_회로_기록된다()
    {
        // 준비: 어제 3번 다 썼고 예정 결과 4번이 남은 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 3, Yesterday, 4);

        // 실행: 오늘 난수 0.0으로 칸을 뽑고 오늘 누른 회차를 기록한다.
        int slot = roulette.ReserveSlot(0.0);
        roulette.RecordSpin(Today);

        // 확인: 난수가 아니라 예정 결과 4번이 나오고, 쓴 횟수 1, 마지막 날짜 오늘이어야 한다.
        Assert.That(slot, Is.EqualTo(4));
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
        Assert.That(roulette.LastSpunDate, Is.EqualTo(Today));
    }

    [Test]
    public void 어제_3회를_다_썼어도_오늘_첫_회를_돌리면_남은_횟수가_3에서_2가_된다()
    {
        // 준비: 어제 3번 다 쓴 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 3, Yesterday, null);
        int before = roulette.GetRemainingCount(Today);

        // 실행: 오늘 첫 회를 뽑고 멈춰 기록한다.
        roulette.ReserveSlot(0.5);
        roulette.RecordSpin(Today);

        // 확인: 돌리기 전 3, 돌린 뒤 2여야 한다.
        Assert.That(before, Is.EqualTo(3));
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(2));
    }

    [Test]
    public void 시계를_뒤로_돌려도_남은_횟수가_다시_채워지지_않고_기록하면_계속_줄어든다()
    {
        // 준비: 내일 2번 쓴 기록을 만들고 예정 결과를 뽑는다(오늘이 마지막 날짜보다 앞이다).
        Roulette roulette = new Roulette(DailyCount, 2, Tomorrow, null);
        int before = roulette.GetRemainingCount(Today);
        roulette.ReserveSlot(0.5);

        // 실행: 오늘 누른 회차를 기록한다.
        roulette.RecordSpin(Today);

        // 확인: 하루 횟수로 돌아가지 않고 1에서 0으로 줄고, 마지막 날짜는 내일 그대로여야 한다.
        Assert.That(before, Is.EqualTo(1));
        Assert.That(roulette.GetRemainingCount(Today), Is.EqualTo(0));
        Assert.That(roulette.LastSpunDate, Is.EqualTo(Tomorrow));
    }

    [Test]
    public void 시계를_앞으로_돌리면_막지_않고_다시_채워진다()
    {
        // 준비: 오늘 3번 다 쓴 기록을 만든다.
        Roulette roulette = new Roulette(DailyCount, 3, Today, null);

        // 실행과 확인: 5일 뒤로 시계를 돌리면 남은 횟수가 하루 횟수로 다시 채워져야 한다.
        Assert.That(roulette.GetRemainingCount(Today.AddDays(5)), Is.EqualTo(3));
    }
}
