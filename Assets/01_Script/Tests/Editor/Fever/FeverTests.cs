using System;
using NUnit.Framework;

// 피버가 생성자 검사, 손 클릭으로 게이지 채우기와 피버 시작, 흐른 시간으로 피버 끝내기, 게이지 비율·표시 퍼센트·대미지 배율 계산을 정해 둔 규칙대로 하는지 확인하는 테스트.
public class FeverTests
{
    private const int RequiredClicks = 30;
    private const float Duration = 10f;
    private const double DamageMultiplier = 2;

    // ---------- Fever 생성자 ----------

    [Test]
    public void 필요_클릭_수_30_지속_시간_10_대미지_배율_2로_만들면_ClickCount는_0이다()
    {
        // 준비: 기본 값으로 피버를 만든다.
        Fever fever = new Fever(RequiredClicks, Duration, DamageMultiplier);

        // 실행: 누른 횟수를 읽는다.
        int clickCount = fever.ClickCount;

        // 확인: 0이어야 한다.
        Assert.That(clickCount, Is.EqualTo(0));
    }

    [Test]
    public void 필요_클릭_수_30_지속_시간_10_대미지_배율_2로_만들면_IsActive는_false다()
    {
        // 준비: 기본 값으로 피버를 만든다.
        Fever fever = new Fever(RequiredClicks, Duration, DamageMultiplier);

        // 실행: 피버 중인지 읽는다.
        bool isActive = fever.IsActive;

        // 확인: false여야 한다.
        Assert.That(isActive, Is.False);
    }

    [Test]
    public void 필요_클릭_수_30_지속_시간_10_대미지_배율_2로_만들면_GaugeRatio는_0이다()
    {
        // 준비: 기본 값으로 피버를 만든다.
        Fever fever = new Fever(RequiredClicks, Duration, DamageMultiplier);

        // 실행: 게이지 비율을 읽는다.
        float gaugeRatio = fever.GaugeRatio;

        // 확인: 0이어야 한다.
        Assert.That(gaugeRatio, Is.EqualTo(0f));
    }

    [Test]
    public void 필요_클릭_수_30_지속_시간_10_대미지_배율_2로_만들면_DisplayPercent는_0이다()
    {
        // 준비: 기본 값으로 피버를 만든다.
        Fever fever = new Fever(RequiredClicks, Duration, DamageMultiplier);

        // 실행: 표시 퍼센트를 읽는다.
        int displayPercent = fever.DisplayPercent;

        // 확인: 0이어야 한다.
        Assert.That(displayPercent, Is.EqualTo(0));
    }

    [Test]
    public void 필요_클릭_수_30으로_만들면_30이다()
    {
        // 준비: 필요 클릭 수 30으로 피버를 만든다.
        Fever fever = new Fever(30, Duration, DamageMultiplier);

        // 실행: 필요 클릭 수를 읽는다.
        int requiredClicks = fever.RequiredClicks;

        // 확인: 30이어야 한다.
        Assert.That(requiredClicks, Is.EqualTo(30));
    }

    [Test]
    public void 필요_클릭_수_1이면_예외를_던지지_않는다()
    {
        // 준비와 실행: 필요 클릭 수 1로 피버를 만든다.
        TestDelegate create = () => new Fever(1, Duration, DamageMultiplier);

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(create);
    }

    [Test]
    public void 필요_클릭_수_0이면_ParamName이_requiredClicks인_ArgumentException을_던진다()
    {
        // 준비와 실행: 필요 클릭 수 0으로 피버를 만든다.
        TestDelegate create = () => new Fever(0, Duration, DamageMultiplier);

        // 확인: ParamName이 requiredClicks인 ArgumentException이 나야 한다.
        ArgumentException exception = Assert.Throws<ArgumentException>(create);
        Assert.That(exception.ParamName, Is.EqualTo("requiredClicks"));
    }

    [Test]
    public void 지속_시간_0이면_ParamName이_duration인_ArgumentException을_던진다()
    {
        // 준비와 실행: 지속 시간 0으로 피버를 만든다.
        TestDelegate create = () => new Fever(RequiredClicks, 0f, DamageMultiplier);

        // 확인: ParamName이 duration인 ArgumentException이 나야 한다.
        ArgumentException exception = Assert.Throws<ArgumentException>(create);
        Assert.That(exception.ParamName, Is.EqualTo("duration"));
    }

    [Test]
    public void 대미지_배율_0이면_ParamName이_damageMultiplier인_ArgumentException을_던진다()
    {
        // 준비와 실행: 대미지 배율 0으로 피버를 만든다.
        TestDelegate create = () => new Fever(RequiredClicks, Duration, 0);

        // 확인: ParamName이 damageMultiplier인 ArgumentException이 나야 한다.
        ArgumentException exception = Assert.Throws<ArgumentException>(create);
        Assert.That(exception.ParamName, Is.EqualTo("damageMultiplier"));
    }

    [Test]
    public void 지속_시간_0점01이면_예외를_던지지_않는다()
    {
        // 준비와 실행: 지속 시간 0.01로 피버를 만든다.
        TestDelegate create = () => new Fever(RequiredClicks, 0.01f, DamageMultiplier);

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(create);
    }

    [Test]
    public void 대미지_배율_0점5이면_예외를_던지지_않는다()
    {
        // 준비와 실행: 대미지 배율 0.5로 피버를 만든다.
        TestDelegate create = () => new Fever(RequiredClicks, Duration, 0.5);

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(create);
    }

    [Test]
    public void 필요_클릭_수_마이너스_1이면_ArgumentException을_던진다()
    {
        // 준비와 실행: 필요 클릭 수 -1로 피버를 만든다.
        TestDelegate create = () => new Fever(-1, Duration, DamageMultiplier);

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 지속_시간_마이너스_1이면_ArgumentException을_던진다()
    {
        // 준비와 실행: 지속 시간 -1로 피버를 만든다.
        TestDelegate create = () => new Fever(RequiredClicks, -1f, DamageMultiplier);

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 대미지_배율_마이너스_1이면_ArgumentException을_던진다()
    {
        // 준비와 실행: 대미지 배율 -1로 피버를 만든다.
        TestDelegate create = () => new Fever(RequiredClicks, Duration, -1);

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 지속_시간이_NaN이면_ArgumentException을_던진다()
    {
        // 준비와 실행: 지속 시간 NaN으로 피버를 만든다.
        TestDelegate create = () => new Fever(RequiredClicks, float.NaN, DamageMultiplier);

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 대미지_배율이_NaN이면_ArgumentException을_던진다()
    {
        // 준비와 실행: 대미지 배율 NaN으로 피버를 만든다.
        TestDelegate create = () => new Fever(RequiredClicks, Duration, double.NaN);

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    // ---------- Fever.TryAddClick ----------

    [Test]
    public void 필요_클릭_수_30인_새_Fever에서_1번_부르면_true를_돌려준다()
    {
        // 준비: 필요 클릭 수 30인 새 피버를 만든다.
        Fever fever = CreateFever(30, 0);

        // 실행: 한 번 누른다.
        bool added = fever.TryAddClick();

        // 확인: true여야 한다.
        Assert.That(added, Is.True);
    }

    [Test]
    public void 필요_클릭_수_30인_새_Fever에서_1번_부르면_ClickCount는_1이다()
    {
        // 준비: 필요 클릭 수 30인 새 피버를 만든다.
        Fever fever = CreateFever(30, 0);

        // 실행: 한 번 누른다.
        fever.TryAddClick();

        // 확인: 누른 횟수가 1이어야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(1));
    }

    [Test]
    public void 필요_클릭_수_30_누른_횟수_28에서_부르면_ClickCount는_29다()
    {
        // 준비: 필요 클릭 수 30, 누른 횟수 28인 피버를 만든다.
        Fever fever = CreateFever(30, 28);

        // 실행: 한 번 더 누른다.
        fever.TryAddClick();

        // 확인: 누른 횟수가 29여야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(29));
    }

    [Test]
    public void 필요_클릭_수_30_누른_횟수_29에서_부르면_true를_돌려준다()
    {
        // 준비: 필요 클릭 수 30, 누른 횟수 29인 피버를 만든다.
        Fever fever = CreateFever(30, 29);

        // 실행: 한 번 더 누른다.
        bool added = fever.TryAddClick();

        // 확인: true여야 한다.
        Assert.That(added, Is.True);
    }

    [Test]
    public void 필요_클릭_수_30_누른_횟수_29에서_부르면_ClickCount는_30이다()
    {
        // 준비: 필요 클릭 수 30, 누른 횟수 29인 피버를 만든다.
        Fever fever = CreateFever(30, 29);

        // 실행: 한 번 더 누른다.
        fever.TryAddClick();

        // 확인: 누른 횟수가 30이어야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(30));
    }

    [Test]
    public void 필요_클릭_수_1인_새_Fever에서_2번째로_부르면_false를_돌려준다()
    {
        // 준비: 필요 클릭 수 1인 새 피버를 만들고 한 번 누른다.
        Fever fever = CreateFever(1, 1);

        // 실행: 2번째로 누른다.
        bool added = fever.TryAddClick();

        // 확인: false여야 한다.
        Assert.That(added, Is.False);
    }

    [Test]
    public void 필요_클릭_수_30_누른_횟수_30에서_부르면_false를_돌려준다()
    {
        // 준비: 필요 클릭 수 30, 누른 횟수 30인 피버를 만든다.
        Fever fever = CreateFever(30, 30);

        // 실행: 한 번 더 누른다.
        bool added = fever.TryAddClick();

        // 확인: false여야 한다.
        Assert.That(added, Is.False);
    }

    [Test]
    public void 필요_클릭_수_30_누른_횟수_30에서_부르면_ClickCount는_30_그대로다()
    {
        // 준비: 필요 클릭 수 30, 누른 횟수 30인 피버를 만든다.
        Fever fever = CreateFever(30, 30);

        // 실행: 한 번 더 누른다.
        fever.TryAddClick();

        // 확인: 누른 횟수가 30 그대로여야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(30));
    }

    // ---------- Fever.GaugeRatio ----------

    [Test]
    public void 필요_클릭_수_30_누른_횟수_15면_0점5다()
    {
        // 준비: 필요 클릭 수 30, 누른 횟수 15인 피버를 만든다.
        Fever fever = CreateFever(30, 15);

        // 실행: 게이지 비율을 읽는다.
        float gaugeRatio = fever.GaugeRatio;

        // 확인: 0.5여야 한다.
        Assert.That(gaugeRatio, Is.EqualTo(0.5f));
    }

    [Test]
    public void 필요_클릭_수_30_누른_횟수_29에서_TryAddClick을_부르면_1이다()
    {
        // 준비: 필요 클릭 수 30, 누른 횟수 29인 피버를 만든다.
        Fever fever = CreateFever(30, 29);

        // 실행: 한 번 더 누른다.
        fever.TryAddClick();

        // 확인: 게이지 비율이 1이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f));
    }

    // ---------- Fever.DisplayPercent ----------

    [Test]
    public void 필요_클릭_수_30인_새_Fever에서_TryAddClick을_1번_부르면_3이다()
    {
        // 준비: 필요 클릭 수 30인 새 피버를 만든다.
        Fever fever = CreateFever(30, 0);

        // 실행: 한 번 누른다.
        fever.TryAddClick();

        // 확인: 표시 퍼센트가 3이어야 한다.
        Assert.That(fever.DisplayPercent, Is.EqualTo(3));
    }

    [Test]
    public void 필요_클릭_수_100_누른_횟수_52에서_TryAddClick을_부르면_53이다()
    {
        // 준비: 필요 클릭 수 100, 누른 횟수 52인 피버를 만든다.
        Fever fever = CreateFever(100, 52);

        // 실행: 한 번 더 누른다.
        fever.TryAddClick();

        // 확인: 표시 퍼센트가 53이어야 한다(소수로 계산하면 52가 되는 값).
        Assert.That(fever.DisplayPercent, Is.EqualTo(53));
    }

    [Test]
    public void 필요_클릭_수_100_누른_횟수_59면_59다()
    {
        // 준비: 필요 클릭 수 100, 누른 횟수 59인 피버를 만든다.
        Fever fever = CreateFever(100, 59);

        // 실행: 표시 퍼센트를 읽는다.
        int displayPercent = fever.DisplayPercent;

        // 확인: 59여야 한다(float으로 계산하면 58이 되는 값).
        Assert.That(displayPercent, Is.EqualTo(59));
    }

    [Test]
    public void 필요_클릭_수_30_누른_횟수_28에서_TryAddClick을_부르면_96이다()
    {
        // 준비: 필요 클릭 수 30, 누른 횟수 28인 피버를 만든다.
        Fever fever = CreateFever(30, 28);

        // 실행: 한 번 더 누른다.
        fever.TryAddClick();

        // 확인: 표시 퍼센트가 96이어야 한다.
        Assert.That(fever.DisplayPercent, Is.EqualTo(96));
    }

    [Test]
    public void 필요_클릭_수_30_누른_횟수_29에서_TryAddClick을_부르면_100이다()
    {
        // 준비: 필요 클릭 수 30, 누른 횟수 29인 피버를 만든다.
        Fever fever = CreateFever(30, 29);

        // 실행: 한 번 더 누른다.
        fever.TryAddClick();

        // 확인: 표시 퍼센트가 100이어야 한다.
        Assert.That(fever.DisplayPercent, Is.EqualTo(100));
    }

    // ---------- Fever.Duration ----------

    [Test]
    public void 지속_시간_10으로_만들면_10이다()
    {
        // 준비: 지속 시간 10으로 피버를 만든다.
        Fever fever = new Fever(RequiredClicks, 10f, DamageMultiplier);

        // 실행: 지속 시간을 읽는다.
        float duration = fever.Duration;

        // 확인: 10이어야 한다.
        Assert.That(duration, Is.EqualTo(10f));
    }

    // ---------- Fever.RemainingTime ----------

    [Test]
    public void 새_Fever면_0이다()
    {
        // 준비: 기본 값으로 새 피버를 만든다.
        Fever fever = new Fever(RequiredClicks, Duration, DamageMultiplier);

        // 실행: 남은 시간을 읽는다.
        float remainingTime = fever.RemainingTime;

        // 확인: 0이어야 한다.
        Assert.That(remainingTime, Is.EqualTo(0f));
    }

    [Test]
    public void 필요_클릭_수_30_지속_시간_10_누른_횟수_29에서_TryAddClick을_부르면_10이다()
    {
        // 준비: 필요 클릭 수 30, 지속 시간 10, 누른 횟수 29인 피버를 만든다.
        Fever fever = CreateFever(30, 10f, DamageMultiplier, 29);

        // 실행: 한 번 더 누른다.
        fever.TryAddClick();

        // 확인: 남은 시간이 10이어야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(10f));
    }

    [Test]
    public void 필요_클릭_수_30_지속_시간_2점5_누른_횟수_29에서_TryAddClick을_부르면_2점5다()
    {
        // 준비: 필요 클릭 수 30, 지속 시간 2.5, 누른 횟수 29인 피버를 만든다.
        Fever fever = CreateFever(30, 2.5f, DamageMultiplier, 29);

        // 실행: 한 번 더 누른다.
        fever.TryAddClick();

        // 확인: 남은 시간이 기획 값 2.5여야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(2.5f));
    }

    [Test]
    public void 필요_클릭_수_30_누른_횟수_28에서_TryAddClick을_부르면_0이다()
    {
        // 준비: 필요 클릭 수 30, 누른 횟수 28인 피버를 만든다.
        Fever fever = CreateFever(30, 28);

        // 실행: 한 번 더 누른다.
        fever.TryAddClick();

        // 확인: 남은 시간이 0이어야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(0f));
    }

    // ---------- Fever.IsActive ----------

    [Test]
    public void 필요_클릭_수_30_누른_횟수_29에서_TryAddClick을_부르면_true다()
    {
        // 준비: 필요 클릭 수 30, 누른 횟수 29인 피버를 만든다.
        Fever fever = CreateFever(30, 29);

        // 실행: 한 번 더 누른다.
        fever.TryAddClick();

        // 확인: 피버 중이어야 한다.
        Assert.That(fever.IsActive, Is.True);
    }

    [Test]
    public void 필요_클릭_수_30_누른_횟수_28에서_TryAddClick을_부르면_false다()
    {
        // 준비: 필요 클릭 수 30, 누른 횟수 28인 피버를 만든다.
        Fever fever = CreateFever(30, 28);

        // 실행: 한 번 더 누른다.
        fever.TryAddClick();

        // 확인: 피버가 아니어야 한다.
        Assert.That(fever.IsActive, Is.False);
    }

    [Test]
    public void 필요_클릭_수_1인_새_Fever에서_TryAddClick을_1번_부르면_true다()
    {
        // 준비: 필요 클릭 수 1인 새 피버를 만든다.
        Fever fever = CreateFever(1, 0);

        // 실행: 한 번 누른다.
        fever.TryAddClick();

        // 확인: 피버 중이어야 한다.
        Assert.That(fever.IsActive, Is.True);
    }

    // ---------- Fever.GaugeRatio (피버 중) ----------

    [Test]
    public void 필요_클릭_수_30_지속_시간_10_누른_횟수_29에서_TryAddClick을_불러_피버가_시작되면_1이다()
    {
        // 준비: 필요 클릭 수 30, 지속 시간 10, 누른 횟수 29인 피버를 만든다.
        Fever fever = CreateFever(30, 10f, DamageMultiplier, 29);

        // 실행: 한 번 더 눌러 피버를 시작한다.
        fever.TryAddClick();

        // 확인: 게이지 비율이 1이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f));
    }

    // ---------- Fever.DisplayPercent (피버 중) ----------

    [Test]
    public void 필요_클릭_수_30_지속_시간_10_누른_횟수_29에서_TryAddClick을_불러_피버가_시작되면_100이다()
    {
        // 준비: 필요 클릭 수 30, 지속 시간 10, 누른 횟수 29인 피버를 만든다.
        Fever fever = CreateFever(30, 10f, DamageMultiplier, 29);

        // 실행: 한 번 더 눌러 피버를 시작한다.
        fever.TryAddClick();

        // 확인: 표시 퍼센트가 100이어야 한다.
        Assert.That(fever.DisplayPercent, Is.EqualTo(100));
    }

    // ---------- Fever.DamageMultiplier ----------

    [Test]
    public void 대미지_배율_2인_새_Fever면_1이다()
    {
        // 준비: 대미지 배율 2인 새 피버를 만든다.
        Fever fever = new Fever(RequiredClicks, Duration, 2);

        // 실행: 대미지 배율을 읽는다.
        double damageMultiplier = fever.DamageMultiplier;

        // 확인: 1이어야 한다.
        Assert.That(damageMultiplier, Is.EqualTo(1d));
    }

    [Test]
    public void 대미지_배율_2인_피버_중_Fever면_2다()
    {
        // 준비: 대미지 배율 2인 피버를 만들고 필요 클릭 수만큼 눌러 피버를 시작한다.
        Fever fever = CreateFever(RequiredClicks, Duration, 2, RequiredClicks);

        // 실행: 대미지 배율을 읽는다.
        double damageMultiplier = fever.DamageMultiplier;

        // 확인: 2여야 한다.
        Assert.That(damageMultiplier, Is.EqualTo(2d));
    }

    [Test]
    public void 대미지_배율_3인_피버_중_Fever면_3이다()
    {
        // 준비: 대미지 배율 3인 피버를 만들고 필요 클릭 수만큼 눌러 피버를 시작한다.
        Fever fever = CreateFever(RequiredClicks, Duration, 3, RequiredClicks);

        // 실행: 대미지 배율을 읽는다.
        double damageMultiplier = fever.DamageMultiplier;

        // 확인: 기획 값 3이어야 한다.
        Assert.That(damageMultiplier, Is.EqualTo(3d));
    }

    [Test]
    public void 대미지_배율_2_필요_클릭_수_30_누른_횟수_28에서_TryAddClick을_부르면_1이다()
    {
        // 준비: 대미지 배율 2, 필요 클릭 수 30, 누른 횟수 28인 피버를 만든다.
        Fever fever = CreateFever(30, Duration, 2, 28);

        // 실행: 한 번 더 누른다.
        fever.TryAddClick();

        // 확인: 피버가 아니므로 대미지 배율이 1이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1d));
    }

    [Test]
    public void 대미지_배율_0점5인_피버_중_Fever면_0점5다()
    {
        // 준비: 대미지 배율 0.5인 피버를 만들고 필요 클릭 수만큼 눌러 피버를 시작한다.
        Fever fever = CreateFever(RequiredClicks, Duration, 0.5, RequiredClicks);

        // 실행: 대미지 배율을 읽는다.
        double damageMultiplier = fever.DamageMultiplier;

        // 확인: 기획 값 0.5여야 한다.
        Assert.That(damageMultiplier, Is.EqualTo(0.5d));
    }

    // ---------- Fever.TryAddClick (피버 중) ----------

    [Test]
    public void 피버_중_Fever_누른_횟수_30_남은_시간_10에서_부르면_false를_돌려준다()
    {
        // 준비: 필요 클릭 수 30, 지속 시간 10인 피버를 30번 눌러 피버를 시작한다.
        Fever fever = CreateFever(30, 10f, DamageMultiplier, 30);

        // 실행: 피버 중에 한 번 더 누른다.
        bool added = fever.TryAddClick();

        // 확인: false여야 한다.
        Assert.That(added, Is.False);
    }

    [Test]
    public void 피버_중_Fever_누른_횟수_30_남은_시간_10에서_부르면_ClickCount는_30_그대로다()
    {
        // 준비: 필요 클릭 수 30, 지속 시간 10인 피버를 30번 눌러 피버를 시작한다.
        Fever fever = CreateFever(30, 10f, DamageMultiplier, 30);

        // 실행: 피버 중에 한 번 더 누른다.
        fever.TryAddClick();

        // 확인: 누른 횟수가 30 그대로여야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(30));
    }

    [Test]
    public void 피버_중_Fever_누른_횟수_30_남은_시간_10에서_부르면_RemainingTime은_10_그대로다()
    {
        // 준비: 필요 클릭 수 30, 지속 시간 10인 피버를 30번 눌러 피버를 시작한다.
        Fever fever = CreateFever(30, 10f, DamageMultiplier, 30);

        // 실행: 피버 중에 한 번 더 누른다.
        fever.TryAddClick();

        // 확인: 남은 시간이 10 그대로여야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(10f));
    }

    [Test]
    public void 피버_중_Fever_누른_횟수_30_남은_시간_10에서_부르면_IsActive는_true_그대로다()
    {
        // 준비: 필요 클릭 수 30, 지속 시간 10인 피버를 30번 눌러 피버를 시작한다.
        Fever fever = CreateFever(30, 10f, DamageMultiplier, 30);

        // 실행: 피버 중에 한 번 더 누른다.
        fever.TryAddClick();

        // 확인: 피버 중 그대로여야 한다.
        Assert.That(fever.IsActive, Is.True);
    }

    // ---------- Fever.Tick ----------

    [Test]
    public void 피버가_아닌_Fever_누른_횟수_10에서_Tick_1f을_부르면_false를_돌려준다()
    {
        // 준비: 필요 클릭 수 30, 누른 횟수 10인 피버를 만든다.
        Fever fever = CreateFever(RequiredClicks, 10);

        // 실행: 1초 흐른다.
        bool changed = fever.Tick(1f);

        // 확인: false여야 한다.
        Assert.That(changed, Is.False);
    }

    [Test]
    public void 피버가_아닌_Fever_누른_횟수_10에서_Tick_1f을_부르면_ClickCount는_10_그대로다()
    {
        // 준비: 필요 클릭 수 30, 누른 횟수 10인 피버를 만든다.
        Fever fever = CreateFever(RequiredClicks, 10);

        // 실행: 1초 흐른다.
        fever.Tick(1f);

        // 확인: 누른 횟수가 10 그대로여야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(10));
    }

    [Test]
    public void 피버가_아닌_Fever_누른_횟수_10에서_Tick_1f을_부르면_DisplayPercent는_33_그대로다()
    {
        // 준비: 필요 클릭 수 30, 누른 횟수 10인 피버를 만든다.
        Fever fever = CreateFever(RequiredClicks, 10);

        // 실행: 1초 흐른다.
        fever.Tick(1f);

        // 확인: 표시 퍼센트가 33 그대로여야 한다.
        Assert.That(fever.DisplayPercent, Is.EqualTo(33));
    }

    [Test]
    public void 지속_시간_10으로_막_시작한_피버에서_Tick_2점5f를_부르면_true를_돌려준다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: 2.5초 흐른다.
        bool changed = fever.Tick(2.5f);

        // 확인: true여야 한다.
        Assert.That(changed, Is.True);
    }

    [Test]
    public void 지속_시간_10으로_막_시작한_피버에서_Tick_2점5f를_부르면_RemainingTime은_7점5다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: 2.5초 흐른다.
        fever.Tick(2.5f);

        // 확인: 남은 시간이 7.5여야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(7.5f));
    }

    [Test]
    public void 지속_시간_10으로_막_시작한_피버에서_Tick_2점5f를_부르면_IsActive는_true다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: 2.5초 흐른다.
        fever.Tick(2.5f);

        // 확인: 피버 중이어야 한다.
        Assert.That(fever.IsActive, Is.True);
    }

    [Test]
    public void 지속_시간_10으로_막_시작한_피버에서_Tick_10f을_부르면_true를_돌려준다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: 10초 흐른다.
        bool changed = fever.Tick(10f);

        // 확인: true여야 한다.
        Assert.That(changed, Is.True);
    }

    [Test]
    public void 지속_시간_10으로_막_시작한_피버에서_Tick_10f을_부르면_IsActive는_false다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: 10초 흐른다.
        fever.Tick(10f);

        // 확인: 피버가 끝나야 한다.
        Assert.That(fever.IsActive, Is.False);
    }

    [Test]
    public void 지속_시간_10으로_막_시작한_피버에서_Tick_10f을_부르면_RemainingTime은_0이다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: 10초 흐른다.
        fever.Tick(10f);

        // 확인: 남은 시간이 0이어야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(0f));
    }

    [Test]
    public void 지속_시간_10으로_막_시작한_피버에서_Tick_10f을_부르면_ClickCount는_0이다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: 10초 흐른다.
        fever.Tick(10f);

        // 확인: 누른 횟수가 0이어야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(0));
    }

    [Test]
    public void 지속_시간_10으로_막_시작한_피버에서_Tick_10f을_부르면_DamageMultiplier는_1이다()
    {
        // 준비: 지속 시간 10, 대미지 배율 2인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: 10초 흐른다.
        fever.Tick(10f);

        // 확인: 대미지 배율이 1이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1d));
    }

    [Test]
    public void 지속_시간_10으로_막_시작한_피버에서_Tick_15f를_부르면_IsActive는_false다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: 15초 흐른다.
        fever.Tick(15f);

        // 확인: 피버가 끝나야 한다.
        Assert.That(fever.IsActive, Is.False);
    }

    [Test]
    public void 지속_시간_10으로_막_시작한_피버에서_Tick_15f를_부르면_RemainingTime은_0이다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: 15초 흐른다.
        fever.Tick(15f);

        // 확인: 남은 시간이 0이어야 한다(음수가 되지 않는다).
        Assert.That(fever.RemainingTime, Is.EqualTo(0f));
    }

    [Test]
    public void 지속_시간_10으로_막_시작한_피버에서_Tick_15f를_부른_뒤_TryAddClick을_1번_부르면_ClickCount는_1이다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작하고 15초 흐른다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);
        fever.Tick(15f);

        // 실행: 한 번 누른다.
        fever.TryAddClick();

        // 확인: 누른 횟수가 1이어야 한다(넘친 시간을 다음 게이지로 넘기지 않는다).
        Assert.That(fever.ClickCount, Is.EqualTo(1));
    }

    [Test]
    public void 지속_시간_10으로_막_시작한_피버에서_Tick_9점95f를_부르면_IsActive는_true다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: 9.95초 흐른다.
        fever.Tick(9.95f);

        // 확인: 아직 피버 중이어야 한다.
        Assert.That(fever.IsActive, Is.True);
    }

    [Test]
    public void 지속_시간_10으로_시작해_Tick_9점95f를_지난_피버에서_Tick_0점1f를_부르면_IsActive는_false다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작하고 9.95초 흐른다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);
        fever.Tick(9.95f);

        // 실행: 0.1초 더 흐른다.
        fever.Tick(0.1f);

        // 확인: 피버가 끝나야 한다.
        Assert.That(fever.IsActive, Is.False);
    }

    [Test]
    public void 새_Fever에서_Tick_0f을_부르면_false를_돌려준다()
    {
        // 준비: 기본 값으로 새 피버를 만든다.
        Fever fever = new Fever(RequiredClicks, Duration, DamageMultiplier);

        // 실행: 0초 흐른다.
        bool changed = fever.Tick(0f);

        // 확인: false여야 한다.
        Assert.That(changed, Is.False);
    }

    [Test]
    public void 막_시작한_피버에서_Tick_마이너스_1f을_부르면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비와 실행: 막 시작한 피버에서 -1초 흐른다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);
        TestDelegate tick = () => fever.Tick(-1f);

        // 확인: ArgumentOutOfRangeException이 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(tick);
    }

    [Test]
    public void 막_시작한_피버에서_Tick_마이너스_1f을_불러_예외가_나도_RemainingTime은_10_그대로다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: -1초 흐르고 ArgumentOutOfRangeException은 받아 넘긴다.
        try
        {
            fever.Tick(-1f);
        }
        catch (ArgumentOutOfRangeException)
        {
        }

        // 확인: 남은 시간이 10 그대로여야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(10f));
    }

    [Test]
    public void 피버가_아닌_Fever_누른_횟수_10에서_Tick_마이너스_1f을_부르면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비와 실행: 누른 횟수 10인 피버에서 -1초 흐른다.
        Fever fever = CreateFever(RequiredClicks, 10);
        TestDelegate tick = () => fever.Tick(-1f);

        // 확인: ArgumentOutOfRangeException이 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(tick);
    }

    // ---------- Fever.GaugeRatio (흐른 시간) ----------

    [Test]
    public void 지속_시간_10으로_막_시작한_피버에서_Tick_2점5f를_부르면_0점75다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: 2.5초 흐른다.
        fever.Tick(2.5f);

        // 확인: 게이지 비율이 0.75여야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.75f));
    }

    [Test]
    public void GaugeRatio는_지속_시간_10으로_막_시작한_피버에서_Tick_10f을_부르면_0이다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: 10초 흐른다.
        fever.Tick(10f);

        // 확인: 게이지 비율이 0이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(0f));
    }

    // ---------- Fever.DisplayPercent (흐른 시간) ----------

    [Test]
    public void 지속_시간_10으로_막_시작한_피버에서_Tick_2점5f를_부르면_75다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: 2.5초 흐른다.
        fever.Tick(2.5f);

        // 확인: 표시 퍼센트가 75여야 한다.
        Assert.That(fever.DisplayPercent, Is.EqualTo(75));
    }

    [Test]
    public void DisplayPercent는_지속_시간_10으로_막_시작한_피버에서_Tick_10f을_부르면_0이다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: 10초 흐른다.
        fever.Tick(10f);

        // 확인: 표시 퍼센트가 0이어야 한다.
        Assert.That(fever.DisplayPercent, Is.EqualTo(0));
    }

    [Test]
    public void 지속_시간_10으로_막_시작한_피버에서_Tick_15f를_부른_뒤_TryAddClick을_1번_부르면_3이다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작하고 15초 흐른다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);
        fever.Tick(15f);

        // 실행: 한 번 누른다.
        fever.TryAddClick();

        // 확인: 표시 퍼센트가 3이어야 한다.
        Assert.That(fever.DisplayPercent, Is.EqualTo(3));
    }

    [Test]
    public void 지속_시간_10으로_막_시작한_피버에서_Tick_0점05f를_부르면_99다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작한다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);

        // 실행: 0.05초 흐른다.
        fever.Tick(0.05f);

        // 확인: 표시 퍼센트가 99여야 한다(남은 시간이 줄기 시작하면 100 아래로 내려간다).
        Assert.That(fever.DisplayPercent, Is.EqualTo(99));
    }

    // ---------- Fever.TryAddClick (흐른 시간) ----------

    [Test]
    public void 피버가_끝난_Fever_필요_클릭_수_30에서_30번_부르면_IsActive는_true다()
    {
        // 준비: 필요 클릭 수 30, 지속 시간 10인 피버를 막 시작하고 10초 흘려 끝낸다.
        Fever fever = CreateFever(30, 30);
        fever.Tick(10f);

        // 실행: 30번 누른다.
        for (int i = 0; i < 30; i++)
        {
            fever.TryAddClick();
        }

        // 확인: 다시 피버 중이어야 한다.
        Assert.That(fever.IsActive, Is.True);
    }

    [Test]
    public void 피버가_끝난_Fever_필요_클릭_수_30_지속_시간_10에서_30번_부르면_RemainingTime은_10이다()
    {
        // 준비: 필요 클릭 수 30, 지속 시간 10인 피버를 막 시작하고 10초 흘려 끝낸다.
        Fever fever = CreateFever(30, 10f, DamageMultiplier, 30);
        fever.Tick(10f);

        // 실행: 30번 누른다.
        for (int i = 0; i < 30; i++)
        {
            fever.TryAddClick();
        }

        // 확인: 남은 시간이 10이어야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(10f));
    }

    [Test]
    public void 막_시작한_피버에서_Tick_2점5f를_지난_뒤_부르면_false를_돌려준다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작하고 2.5초 흐른다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);
        fever.Tick(2.5f);

        // 실행: 피버 중에 한 번 누른다.
        bool added = fever.TryAddClick();

        // 확인: false여야 한다.
        Assert.That(added, Is.False);
    }

    [Test]
    public void 막_시작한_피버에서_Tick_2점5f를_지난_뒤_부르면_RemainingTime은_7점5_그대로다()
    {
        // 준비: 지속 시간 10인 피버를 필요 클릭 수만큼 눌러 막 시작하고 2.5초 흐른다.
        Fever fever = CreateFever(RequiredClicks, RequiredClicks);
        fever.Tick(2.5f);

        // 실행: 피버 중에 한 번 누른다.
        fever.TryAddClick();

        // 확인: 남은 시간이 7.5 그대로여야 한다(누름으로 시간이 늘지 않는다).
        Assert.That(fever.RemainingTime, Is.EqualTo(7.5f));
    }

    private static Fever CreateFever(int requiredClicks, float duration, double damageMultiplier, int clickCount)
    {
        // 주어진 값으로 새 피버를 만들고, 누른 횟수만큼 TryAddClick을 부른다.
        Fever fever = new Fever(requiredClicks, duration, damageMultiplier);
        for (int i = 0; i < clickCount; i++)
        {
            fever.TryAddClick();
        }
        return fever;
    }

    private static Fever CreateFever(int requiredClicks, int clickCount)
    {
        // 기본 지속 시간·대미지 배율로 새 피버를 만들고, 누른 횟수만큼 TryAddClick을 부른다.
        Fever fever = new Fever(requiredClicks, Duration, DamageMultiplier);
        for (int i = 0; i < clickCount; i++)
        {
            fever.TryAddClick();
        }
        return fever;
    }
}
