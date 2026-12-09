using System;
using NUnit.Framework;

// 날짜 변경 감지기가 같은 날·다음 날·시계를 뒤로 돌린 경우를 구별하는지 확인하는 테스트.
public class DateChangeDetectorTests
{
    // 테스트에서 고정한 오늘 날짜. 어제·내일은 이 날짜에서 센다.
    private static readonly DateTime Today = new DateTime(2026, 3, 15);

    private static readonly DateTime Yesterday = Today.AddDays(-1);

    private static readonly DateTime Tomorrow = Today.AddDays(1);

    [Test]
    public void 같은_날이면_false다()
    {
        // 준비: 오늘로 감지기를 만든다.
        DateChangeDetector detector = new DateChangeDetector(Today);

        // 실행과 확인: 오늘을 다시 확인하면 바뀌지 않아야 한다.
        Assert.That(detector.HasChanged(Today), Is.False);
    }

    [Test]
    public void 다음_날이면_true다()
    {
        // 준비: 오늘로 감지기를 만든다.
        DateChangeDetector detector = new DateChangeDetector(Today);

        // 실행과 확인: 내일을 확인하면 바뀌어야 한다.
        Assert.That(detector.HasChanged(Tomorrow), Is.True);
    }

    [Test]
    public void 시계를_뒤로_돌려_어제가_되어도_true다()
    {
        // 준비: 오늘로 감지기를 만든다.
        DateChangeDetector detector = new DateChangeDetector(Today);

        // 실행과 확인: 어제를 확인해도 바뀐 것으로 본다.
        Assert.That(detector.HasChanged(Yesterday), Is.True);
    }

    [Test]
    public void 한_번_true를_돌려준_뒤_같은_날이면_false다()
    {
        // 준비: 오늘로 감지기를 만들고 내일로 한 번 바뀐 것을 확인한다.
        DateChangeDetector detector = new DateChangeDetector(Today);
        detector.HasChanged(Tomorrow);

        // 실행과 확인: 내일을 다시 확인하면 바뀌지 않아야 한다(새 날짜를 기억했다).
        Assert.That(detector.HasChanged(Tomorrow), Is.False);
    }

    [Test]
    public void 새_날짜를_기억한_뒤_옛_날짜로_돌아가면_true다()
    {
        // 준비: 오늘로 감지기를 만들고 내일로 한 번 바뀐 것을 확인한다.
        DateChangeDetector detector = new DateChangeDetector(Today);
        detector.HasChanged(Tomorrow);

        // 실행과 확인: 다시 오늘로 돌아오면 바뀐 것으로 본다.
        Assert.That(detector.HasChanged(Today), Is.True);
    }

    [Test]
    public void 같은_날_다른_시각이면_false다()
    {
        // 준비: 오늘 0시로 감지기를 만든다.
        DateChangeDetector detector = new DateChangeDetector(Today);

        // 실행과 확인: 오늘 23시 59분을 확인해도 같은 날이라 바뀌지 않아야 한다.
        Assert.That(detector.HasChanged(Today.AddHours(23.99)), Is.False);
    }

    [Test]
    public void 시각이_섞인_날짜로_만들어도_날짜만_기억한다()
    {
        // 준비: 오늘 15시 30분으로 감지기를 만든다.
        DateChangeDetector detector = new DateChangeDetector(Today.AddHours(15.5));

        // 실행과 확인: 오늘 0시를 확인해도 같은 날이라 바뀌지 않아야 한다.
        Assert.That(detector.HasChanged(Today), Is.False);
    }
}
