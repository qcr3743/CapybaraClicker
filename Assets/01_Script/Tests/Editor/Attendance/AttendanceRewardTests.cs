using System;
using System.Collections.Generic;
using NUnit.Framework;

// 출석 보상 한 줄과 Domain 보상표가 day를 담고 day로 정렬하는지 확인하는 테스트.
public class AttendanceRewardTests
{
    [Test]
    public void day_3_Gold_3000을_넣으면_Day는_3이다()
    {
        // 준비: day 3, Gold, 3000인 보상을 만든다.
        var reward = new AttendanceReward(3, CurrencyType.Gold, 3000);

        // 실행: Day를 읽는다.
        int day = reward.Day;

        // 확인: 3이어야 한다.
        Assert.That(day, Is.EqualTo(3));
    }

    [Test]
    public void day_3_Gold_3000을_넣으면_CurrencyType은_Gold다()
    {
        // 준비: day 3, Gold, 3000인 보상을 만든다.
        var reward = new AttendanceReward(3, CurrencyType.Gold, 3000);

        // 실행: CurrencyType을 읽는다.
        CurrencyType type = reward.CurrencyType;

        // 확인: Gold여야 한다.
        Assert.That(type, Is.EqualTo(CurrencyType.Gold));
    }

    [Test]
    public void day_3_Gold_3000을_넣으면_Amount는_3000이다()
    {
        // 준비: day 3, Gold, 3000인 보상을 만든다.
        var reward = new AttendanceReward(3, CurrencyType.Gold, 3000);

        // 실행: Amount를 읽는다.
        double amount = reward.Amount;

        // 확인: 3000이어야 한다.
        Assert.That(amount, Is.EqualTo(3000));
    }

    [Test]
    public void day_1에서_7이_한_번씩이고_양이_모두_0보다_크며_재화_종류가_Gold_Gem인_7개_보상이면_예외를_던지지_않는다()
    {
        // 준비와 실행: day 1~7 순서인 올바른 7개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewards(1, 2, 3, 4, 5, 6, 7));

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(create);
    }

    [Test]
    public void day가_3_1_2_7_5_4_6_순서인_7개_보상을_넣으면_Day가_1부터_7까지_차례로_나온다()
    {
        // 준비: day가 3,1,2,7,5,4,6 순서인 7개 보상을 만든다.
        IReadOnlyList<AttendanceReward> rewards = CreateRewards(3, 1, 2, 7, 5, 4, 6);

        // 실행: 보상표를 만들어 보상 목록의 Day를 읽는다.
        List<int> days = ToDays(new AttendanceRewardTable(rewards).Rewards);

        // 확인: 1부터 7까지 차례로 나와야 한다.
        Assert.That(days, Is.EqualTo(new[] { 1, 2, 3, 4, 5, 6, 7 }));
    }

    [Test]
    public void day가_3_1_2_7_5_4_6_순서인_7개_보상을_넣어도_3번째_보상은_day_3으로_넣은_보상의_재화_종류와_양_Gold_3000_그대로다()
    {
        // 준비: day가 3,1,2,7,5,4,6 순서인 7개 보상을 만든다(3일차만 Gold 3000).
        IReadOnlyList<AttendanceReward> rewards = CreateRewards(3, 1, 2, 7, 5, 4, 6);

        // 실행: 보상표를 만들어 3번째 보상을 읽는다.
        AttendanceReward third = new AttendanceRewardTable(rewards).Rewards[2];

        // 확인: Gold 3000이어야 한다.
        Assert.That($"{third.CurrencyType},{third.Amount}", Is.EqualTo("Gold,3000"));
    }

    [Test]
    public void 이미_day_1에서_7_순서인_7개_보상을_넣으면_Day가_1부터_7까지_같은_순서로_나온다()
    {
        // 준비: day 1~7 순서인 7개 보상을 만든다.
        IReadOnlyList<AttendanceReward> rewards = CreateRewards(1, 2, 3, 4, 5, 6, 7);

        // 실행: 보상표를 만들어 보상 목록의 Day를 읽는다.
        List<int> days = ToDays(new AttendanceRewardTable(rewards).Rewards);

        // 확인: 1부터 7까지 같은 순서로 나와야 한다.
        Assert.That(days, Is.EqualTo(new[] { 1, 2, 3, 4, 5, 6, 7 }));
    }

    [Test]
    public void day가_7_6_5_4_3_2_1_역순인_7개_보상을_넣으면_Day가_1부터_7까지_차례로_나온다()
    {
        // 준비: day가 역순인 7개 보상을 만든다.
        IReadOnlyList<AttendanceReward> rewards = CreateRewards(7, 6, 5, 4, 3, 2, 1);

        // 실행: 보상표를 만들어 보상 목록의 Day를 읽는다.
        List<int> days = ToDays(new AttendanceRewardTable(rewards).Rewards);

        // 확인: 1부터 7까지 차례로 나와야 한다.
        Assert.That(days, Is.EqualTo(new[] { 1, 2, 3, 4, 5, 6, 7 }));
    }

    [Test]
    public void 올바른_7개_보상을_넣으면_Count는_DayCount_7이다()
    {
        // 준비: 올바른 7개 보상을 만든다.
        IReadOnlyList<AttendanceReward> rewards = CreateRewards(1, 2, 3, 4, 5, 6, 7);

        // 실행: 보상표를 만들어 보상 수를 읽는다.
        int count = new AttendanceRewardTable(rewards).Rewards.Count;

        // 확인: DayCount(7)여야 한다.
        Assert.That(count, Is.EqualTo(7));
    }

    [Test]
    public void rewards가_null이면_ArgumentNullException을_던진다()
    {
        // 준비와 실행: null로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(null);

        // 확인: ArgumentNullException이 나야 한다.
        Assert.Throws<ArgumentNullException>(create);
    }


    [Test]
    public void day_1에서_6인_6개_보상이면_ArgumentException을_던진다()
    {
        // 준비와 실행: day 1~6인 6개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewards(1, 2, 3, 4, 5, 6));

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void day_1에서_6인_6개_보상이면_예외_메시지에_6줄이_들어_있다()
    {
        // 준비와 실행: day 1~6인 6개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewards(1, 2, 3, 4, 5, 6));

        // 확인: ArgumentException의 메시지에 6줄이 들어 있어야 한다.
        Assert.That(create, Throws.ArgumentException.With.Message.Contains("6줄"));
    }

    [Test]
    public void day_1에서_7에_day_1을_하나_더한_8개_보상이면_ArgumentException을_던진다()
    {
        // 준비와 실행: day 1~7에 day 1을 하나 더한 8개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewards(1, 2, 3, 4, 5, 6, 7, 1));

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void day_1에서_7에_day_1을_하나_더한_8개_보상이면_예외_메시지에_8줄이_들어_있다()
    {
        // 준비와 실행: day 1~7에 day 1을 하나 더한 8개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewards(1, 2, 3, 4, 5, 6, 7, 1));

        // 확인: ArgumentException의 메시지에 8줄이 들어 있어야 한다.
        Assert.That(create, Throws.ArgumentException.With.Message.Contains("8줄"));
    }

    [Test]
    public void 빈_목록이면_ArgumentException을_던진다()
    {
        // 준비와 실행: 빈 목록으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(new List<AttendanceReward>());

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void day가_1_2_3_3_4_5_6으로_day_3이_두_번이고_day_7이_없는_7개_보상이면_ArgumentException을_던진다()
    {
        // 준비와 실행: day 3이 두 번이고 day 7이 없는 7개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewards(1, 2, 3, 3, 4, 5, 6));

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void day가_0_1_2_3_4_5_6인_7개_보상이면_ArgumentException을_던진다()
    {
        // 준비와 실행: day가 0~6인 7개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateGemRewards(0, 1, 2, 3, 4, 5, 6));

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void day가_2_3_4_5_6_7_8인_7개_보상이면_ArgumentException을_던진다()
    {
        // 준비와 실행: day가 2~8인 7개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateGemRewards(2, 3, 4, 5, 6, 7, 8));

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 생성자는_3일차_양이_0인_7개_보상이면_ArgumentException을_던진다()
    {
        // 준비와 실행: 3일차 양만 0으로 바꾼 7개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewardsWith(3, CurrencyType.Gold, 0));

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 생성자는_3일차_양이_0인_7개_보상이면_예외_메시지에_3일차가_들어_있다()
    {
        // 준비와 실행: 3일차 양만 0으로 바꾼 7개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewardsWith(3, CurrencyType.Gold, 0));

        // 확인: ArgumentException의 메시지에 3일차가 들어 있어야 한다.
        Assert.That(create, Throws.ArgumentException.With.Message.Contains("3일차"));
    }

    [Test]
    public void 생성자는_3일차_양이_마이너스_10인_7개_보상이면_ArgumentException을_던진다()
    {
        // 준비와 실행: 3일차 양만 -10으로 바꾼 7개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewardsWith(3, CurrencyType.Gold, -10));

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 생성자는_3일차_양이_마이너스_10인_7개_보상이면_예외_메시지에_3일차가_들어_있다()
    {
        // 준비와 실행: 3일차 양만 -10으로 바꾼 7개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewardsWith(3, CurrencyType.Gold, -10));

        // 확인: ArgumentException의 메시지에 3일차가 들어 있어야 한다.
        Assert.That(create, Throws.ArgumentException.With.Message.Contains("3일차"));
    }

    [Test]
    public void 생성자는_3일차_양이_NaN인_7개_보상이면_ArgumentException을_던진다()
    {
        // 준비와 실행: 3일차 양만 NaN으로 바꾼 7개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewardsWith(3, CurrencyType.Gold, double.NaN));

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 생성자는_3일차_양이_NaN인_7개_보상이면_예외_메시지에_3일차가_들어_있다()
    {
        // 준비와 실행: 3일차 양만 NaN으로 바꾼 7개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewardsWith(3, CurrencyType.Gold, double.NaN));

        // 확인: ArgumentException의 메시지에 3일차가 들어 있어야 한다.
        Assert.That(create, Throws.ArgumentException.With.Message.Contains("3일차"));
    }

    [Test]
    public void 생성자는_3일차_양이_양의_무한대인_7개_보상이면_ArgumentException을_던진다()
    {
        // 준비와 실행: 3일차 양만 양의 무한대로 바꾼 7개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewardsWith(3, CurrencyType.Gold, double.PositiveInfinity));

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 생성자는_3일차_양이_양의_무한대인_7개_보상이면_예외_메시지에_3일차가_들어_있다()
    {
        // 준비와 실행: 3일차 양만 양의 무한대로 바꾼 7개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewardsWith(3, CurrencyType.Gold, double.PositiveInfinity));

        // 확인: ArgumentException의 메시지에 3일차가 들어 있어야 한다.
        Assert.That(create, Throws.ArgumentException.With.Message.Contains("3일차"));
    }

    [Test]
    public void 생성자는_3일차_양이_0점001인_7개_보상이면_예외를_던지지_않는다()
    {
        // 준비와 실행: 3일차 양만 0.001로 바꾼 7개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewardsWith(3, CurrencyType.Gold, 0.001));

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(create);
    }

    [Test]
    public void 생성자는_2일차_재화_종류가_CurrencyType_Count인_7개_보상이면_ArgumentException을_던진다()
    {
        // 준비와 실행: 2일차 재화 종류만 CurrencyType.Count로 바꾼 7개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewardsWith(2, CurrencyType.Count, 999));

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void 생성자는_2일차_재화_종류가_CurrencyType_마이너스_1인_7개_보상이면_ArgumentException을_던진다()
    {
        // 준비와 실행: 2일차 재화 종류만 (CurrencyType)(-1)로 바꾼 7개 보상으로 보상표를 만든다.
        TestDelegate create = () => new AttendanceRewardTable(CreateRewardsWith(2, (CurrencyType)(-1), 999));

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    // 주어진 day 순서대로 보상을 만든다. 값은 spec-fixed.md 「CSV 형식」의 표를 따른다(3일차만 Gold 3000).
    private static IReadOnlyList<AttendanceReward> CreateRewards(params int[] days)
    {
        var types = new[] { CurrencyType.Gem, CurrencyType.Gem, CurrencyType.Gold, CurrencyType.Gem, CurrencyType.Gem, CurrencyType.Gem, CurrencyType.Gem };
        var amounts = new double[] { 999, 999, 3000, 4000, 5000, 5000, 70000 };
        var rewards = new List<AttendanceReward>();
        foreach (int day in days)
        {
            rewards.Add(new AttendanceReward(day, types[day - 1], amounts[day - 1]));
        }
        return rewards;
    }

    // 올바른 7개 보상(day 1~7)에서 day일차만 주어진 재화 종류와 양으로 바꾼다.
    private static IReadOnlyList<AttendanceReward> CreateRewardsWith(int day, CurrencyType currencyType, double amount)
    {
        var rewards = new List<AttendanceReward>(CreateRewards(1, 2, 3, 4, 5, 6, 7));
        rewards[day - 1] = new AttendanceReward(day, currencyType, amount);
        return rewards;
    }

    // 주어진 day마다 Gem 1000인 보상을 만든다. 1~7 밖의 day를 넣을 때 쓴다.
    private static IReadOnlyList<AttendanceReward> CreateGemRewards(params int[] days)
    {
        var rewards = new List<AttendanceReward>();
        foreach (int day in days)
        {
            rewards.Add(new AttendanceReward(day, CurrencyType.Gem, 1000));
        }
        return rewards;
    }

    // 보상 목록의 Day만 뽑는다.
    private static List<int> ToDays(IReadOnlyList<AttendanceReward> rewards)
    {
        var days = new List<int>();
        foreach (AttendanceReward reward in rewards)
        {
            days.Add(reward.Day);
        }
        return days;
    }
}
