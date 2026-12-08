using System;
using NUnit.Framework;

// 피버가 생성자 검사, 손 클릭으로 게이지 채우기, 게이지 비율과 표시 퍼센트 계산을 정해 둔 규칙대로 하는지 확인하는 테스트.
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
