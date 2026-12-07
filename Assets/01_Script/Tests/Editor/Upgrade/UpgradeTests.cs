using System;
using NUnit.Framework;
using UnityEngine;

// 업그레이드가 정해 둔 비용·효과·레벨 규칙대로 동작하는지 확인하는 테스트.
public class UpgradeTests
{
    private const double BaseCost = 100;
    private const double CostGrowthRate = 1.5;
    private const double EffectPerLevel = 2;
    private const int MaxLevel = 5;

    [Test]
    public void 레벨_0의_비용은_기본_비용이다()
    {
        // 준비: 레벨 0 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 0);

        // 실행: 비용을 읽는다.
        Currency cost = upgrade.Cost;

        // 확인: 기본 비용과 같아야 한다.
        Assert.That(cost.Amount, Is.EqualTo(BaseCost));
    }

    [Test]
    public void 레벨이_하나_오르면_비용에_비용_증가율이_곱해진다()
    {
        // 준비: 레벨 0 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 0);

        // 실행: 레벨을 하나 올린다.
        upgrade.TryLevelUp();

        // 확인: 비용이 기본 비용 × 비용 증가율이어야 한다.
        Assert.That(upgrade.Cost.Amount, Is.EqualTo(BaseCost * CostGrowthRate));
    }

    [Test]
    public void 효과는_레벨당_효과_곱하기_레벨이다()
    {
        // 준비: 레벨 3 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 3);

        // 실행: 효과를 읽는다.
        double effect = upgrade.Effect;

        // 확인: 레벨당 효과 × 3이어야 한다.
        Assert.That(effect, Is.EqualTo(EffectPerLevel * 3));
    }

    [Test]
    public void 최대_레벨이면_레벨이_오르지_않는다()
    {
        // 준비: 최대 레벨 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), MaxLevel);

        // 실행: 레벨을 올려 본다.
        upgrade.TryLevelUp();

        // 확인: 레벨이 그대로여야 한다.
        Assert.That(upgrade.Level, Is.EqualTo(MaxLevel));
    }

    [Test]
    public void 레벨이_0보다_작으면_만들_수_없다()
    {
        // 준비와 실행: 레벨 -1로 업그레이드를 만든다.
        TestDelegate create = () => new Upgrade(CreateSpec(), -1);

        // 확인: 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 레벨이_최대_레벨보다_크면_만들_수_없다()
    {
        // 준비와 실행: 최대 레벨보다 하나 큰 레벨로 업그레이드를 만든다.
        TestDelegate create = () => new Upgrade(CreateSpec(), MaxLevel + 1);

        // 확인: 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    private static UpgradeSpec CreateSpec()
    {
        // UpgradeSpec은 Inspector용 private 필드만 있으므로 JSON으로 값을 채워 만든다.
        string json = "{"
            + $"\"_type\":{(int)UpgradeType.ClickFlat},"
            + $"\"_costCurrencyType\":{(int)CurrencyType.Gold},"
            + $"\"_baseCost\":{BaseCost},"
            + $"\"_costGrowthRate\":{CostGrowthRate.ToString(System.Globalization.CultureInfo.InvariantCulture)},"
            + $"\"_effectPerLevel\":{EffectPerLevel},"
            + $"\"_maxLevel\":{MaxLevel}"
            + "}";
        return JsonUtility.FromJson<UpgradeSpec>(json);
    }
}
