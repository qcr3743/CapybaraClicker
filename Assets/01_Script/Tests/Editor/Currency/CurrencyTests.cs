using System;
using NUnit.Framework;

// 재화 값 객체가 정해 둔 규칙대로 동작하는지 확인하는 테스트.
public class CurrencyTests
{
    [Test]
    public void 음수_금액이면_만들_수_없다()
    {
        // 준비와 실행: 음수 금액으로 재화를 만든다.
        TestDelegate create = () => new Currency(CurrencyType.Gold, -1);

        // 확인: 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 같은_종류끼리_더하면_금액이_합쳐진다()
    {
        // 준비: 같은 종류의 재화 둘을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 100);
        Currency right = new Currency(CurrencyType.Gold, 50);

        // 실행: 더한다.
        Currency result = left + right;

        // 확인: 금액이 합쳐져야 한다.
        Assert.That(result.Amount, Is.EqualTo(150));
    }

    [Test]
    public void 같은_종류끼리_빼면_금액이_줄어든다()
    {
        // 준비: 같은 종류의 재화 둘을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 100);
        Currency right = new Currency(CurrencyType.Gold, 30);

        // 실행: 뺀다.
        Currency result = left - right;

        // 확인: 뺀 만큼 줄어야 한다.
        Assert.That(result.Amount, Is.EqualTo(70));
    }

    [Test]
    public void 빼서_0보다_작아지면_0에서_멈춘다()
    {
        // 준비: 빼는 쪽이 더 큰 재화 둘을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 30);
        Currency right = new Currency(CurrencyType.Gold, 100);

        // 실행: 뺀다.
        Currency result = left - right;

        // 확인: 음수가 아니라 0이어야 한다.
        Assert.That(result.Amount, Is.EqualTo(0));
    }

    [Test]
    public void 종류가_다르면_더할_수_없다()
    {
        // 준비: 골드와 젬을 만든다.
        Currency gold = new Currency(CurrencyType.Gold, 100);
        Currency gem = new Currency(CurrencyType.Gem, 100);

        // 실행: 둘을 더한다.
        TestDelegate add = () => { Currency _ = gold + gem; };

        // 확인: 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(add);
    }

    [Test]
    public void 종류와_금액이_같으면_같은_값이다()
    {
        // 준비: 종류와 금액이 같은 재화 둘을 따로 만든다.
        Currency left = new Currency(CurrencyType.Gold, 100);
        Currency right = new Currency(CurrencyType.Gold, 100);

        // 실행: 둘이 같은지 묻는다.
        bool result = left == right;

        // 확인: 같은 값이어야 한다.
        Assert.That(result, Is.True);
    }
}
