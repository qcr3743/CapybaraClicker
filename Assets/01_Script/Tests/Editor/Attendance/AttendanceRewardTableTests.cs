using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// 출석 보상 한 줄과 보상 테이블이 정해 둔 읽기·검사 규칙대로 동작하는지 확인하는 테스트.
public class AttendanceRewardTableTests
{
    // spec-fixed.md '보상' 절의 1~7일차 보상.
    private static readonly CurrencyType[] SpecTypes =
    {
        CurrencyType.Gem, CurrencyType.Gem, CurrencyType.Gold, CurrencyType.Gem, CurrencyType.Gem, CurrencyType.Gem, CurrencyType.Gem
    };

    private static readonly double[] SpecAmounts = { 10, 20, 1000000, 50, 100, 500, 1000 };

    // 테스트에서 만든 테이블. 끝나면 지운다.
    private readonly List<AttendanceRewardTableSO> _tables = new List<AttendanceRewardTableSO>();

    [TearDown]
    public void TearDown()
    {
        // 만든 테이블을 모두 지운다.
        foreach (AttendanceRewardTableSO table in _tables)
        {
            UnityEngine.Object.DestroyImmediate(table);
        }
        _tables.Clear();
    }

    [Test]
    public void 재화_종류_Gem_양_10을_넣으면_CurrencyType은_Gem_Amount는_10이다()
    {
        // 준비: 재화 종류 Gem, 양 10인 보상 한 줄을 만든다.
        AttendanceReward reward = JsonUtility.FromJson<AttendanceReward>(CreateRowJson(CurrencyType.Gem, 10));

        // 실행: 종류와 양을 읽는다.
        CurrencyType type = reward.CurrencyType;
        double amount = reward.Amount;

        // 확인: 넣은 값과 같아야 한다.
        Assert.That(type, Is.EqualTo(CurrencyType.Gem));
        Assert.That(amount, Is.EqualTo(10));
    }

    [Test]
    public void 보상_절의_7줄을_넣으면_1일차부터_넣은_순서대로_돌려준다()
    {
        // 준비: spec-fixed.md '보상' 절의 7줄로 테이블을 만든다.
        AttendanceRewardTableSO table = CreateTable(SpecTypes, SpecAmounts);

        // 실행: 보상 목록을 읽는다.
        IReadOnlyList<AttendanceReward> rewards = table.Rewards;

        // 확인: 1일차부터 넣은 순서대로 종류와 양이 같아야 한다(3일차는 Gold 1,000,000).
        var types = new List<CurrencyType>();
        var amounts = new List<double>();
        foreach (AttendanceReward reward in rewards)
        {
            types.Add(reward.CurrencyType);
            amounts.Add(reward.Amount);
        }
        Assert.That(types, Is.EqualTo(SpecTypes));
        Assert.That(amounts, Is.EqualTo(SpecAmounts));
    }

    [Test]
    public void 보상_절의_7줄이면_예외를_던지지_않는다()
    {
        // 준비: spec-fixed.md '보상' 절의 7줄로 테이블을 만든다.
        AttendanceRewardTableSO table = CreateTable(SpecTypes, SpecAmounts);

        // 실행과 확인: 검사해도 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(table.Validate);
    }

    [Test]
    public void Validate는_6줄이면_InvalidOperationException을_던진다()
    {
        // 준비와 실행: 6줄인 테이블을 검사한다.
        AttendanceRewardTableSO table = CreateTableWithRowCount(6);
        TestDelegate validate = table.Validate;

        // 확인: 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void Validate는_8줄이면_InvalidOperationException을_던진다()
    {
        // 준비와 실행: 8줄인 테이블을 검사한다.
        AttendanceRewardTableSO table = CreateTableWithRowCount(8);
        TestDelegate validate = table.Validate;

        // 확인: 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void Validate는_0줄이면_InvalidOperationException을_던진다()
    {
        // 준비와 실행: 빈 테이블을 검사한다.
        AttendanceRewardTableSO table = CreateTableWithRowCount(0);
        TestDelegate validate = table.Validate;

        // 확인: 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 줄_수가_6이면_예외_메시지에_지금_줄_수_6이_들어_있다()
    {
        // 준비와 실행: 6줄인 테이블을 검사한다.
        AttendanceRewardTableSO table = CreateTableWithRowCount(6);
        TestDelegate validate = table.Validate;

        // 확인: 예외 메시지에 지금 줄 수 6이 들어 있어야 한다.
        var exception = Assert.Throws<InvalidOperationException>(validate);
        Assert.That(exception.Message, Does.Contain("6"));
    }

    [Test]
    public void Validate는_7일차_양만_0이면_InvalidOperationException을_던진다()
    {
        // 준비와 실행: 7일차 양만 0인 테이블을 검사한다.
        AttendanceRewardTableSO table = CreateTableWithAmount(6, 0);
        TestDelegate validate = table.Validate;

        // 확인: 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void Validate는_1일차_양만_0이면_InvalidOperationException을_던진다()
    {
        // 준비와 실행: 1일차 양만 0인 테이블을 검사한다.
        AttendanceRewardTableSO table = CreateTableWithAmount(0, 0);
        TestDelegate validate = table.Validate;

        // 확인: 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void Validate는_3일차_양이_마이너스_10이면_InvalidOperationException을_던진다()
    {
        // 준비와 실행: 3일차 양이 -10인 테이블을 검사한다.
        AttendanceRewardTableSO table = CreateTableWithAmount(2, -10);
        TestDelegate validate = table.Validate;

        // 확인: 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void Validate는_3일차_양이_마이너스_10이면_예외_메시지에_3일차와_값_마이너스_10이_들어_있다()
    {
        // 준비와 실행: 3일차 양이 -10인 테이블을 검사한다.
        AttendanceRewardTableSO table = CreateTableWithAmount(2, -10);
        TestDelegate validate = table.Validate;

        // 확인: 예외 메시지에 3일차와 값 -10이 들어 있어야 한다.
        var exception = Assert.Throws<InvalidOperationException>(validate);
        Assert.That(exception.Message, Does.Contain("3일차"));
        Assert.That(exception.Message, Does.Contain("-10"));
    }

    [Test]
    public void 양이_NaN인_줄이_있으면_InvalidOperationException을_던진다()
    {
        // 준비와 실행: 4일차 양이 NaN인 테이블을 검사한다. NaN은 JSON으로 넣을 수 없어 SerializedObject로 넣는다.
        AttendanceRewardTableSO table = CreateTable(SpecTypes, SpecAmounts);
        SetAmountBySerializedObject(table, 3, double.NaN);
        TestDelegate validate = table.Validate;

        // 확인: 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 양이_양의_무한대인_줄이_있으면_InvalidOperationException을_던진다()
    {
        // 준비와 실행: 4일차 양이 양의 무한대인 테이블을 검사한다. 무한대는 JSON으로 넣을 수 없어 SerializedObject로 넣는다.
        AttendanceRewardTableSO table = CreateTable(SpecTypes, SpecAmounts);
        SetAmountBySerializedObject(table, 3, double.PositiveInfinity);
        TestDelegate validate = table.Validate;

        // 확인: 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 재화_종류가_CurrencyType_Count인_줄이_있으면_InvalidOperationException을_던진다()
    {
        // 준비와 실행: 2일차 재화 종류가 CurrencyType.Count인 테이블을 검사한다.
        var types = (CurrencyType[])SpecTypes.Clone();
        types[1] = CurrencyType.Count;
        AttendanceRewardTableSO table = CreateTable(types, SpecAmounts);
        TestDelegate validate = table.Validate;

        // 확인: 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    private AttendanceRewardTableSO CreateTable(CurrencyType[] types, double[] amounts)
    {
        // AttendanceRewardTableSO는 Inspector용 private 필드만 있으므로 JSON으로 줄을 채워 만든다.
        var json = new StringBuilder("{\"_rewards\":[");
        for (int i = 0; i < types.Length; i++)
        {
            if (i > 0)
            {
                json.Append(',');
            }
            json.Append(CreateRowJson(types[i], amounts[i]));
        }
        json.Append("]}");

        // 테이블을 만들고 값을 덮어쓴 뒤, 끝나면 지우도록 모아 둔다.
        AttendanceRewardTableSO table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();
        JsonUtility.FromJsonOverwrite(json.ToString(), table);
        _tables.Add(table);
        return table;
    }

    private AttendanceRewardTableSO CreateTableWithRowCount(int rowCount)
    {
        // 양이 모두 10인 젬 보상을 rowCount줄 만든다.
        var types = new CurrencyType[rowCount];
        var amounts = new double[rowCount];
        for (int i = 0; i < rowCount; i++)
        {
            types[i] = CurrencyType.Gem;
            amounts[i] = 10;
        }
        return CreateTable(types, amounts);
    }

    private AttendanceRewardTableSO CreateTableWithAmount(int index, double amount)
    {
        // spec-fixed.md '보상' 절의 7줄에서 index번째 줄의 양만 바꿔 만든다.
        var amounts = (double[])SpecAmounts.Clone();
        amounts[index] = amount;
        return CreateTable(SpecTypes, amounts);
    }

    private static string CreateRowJson(CurrencyType type, double amount)
    {
        // 보상 한 줄을 JSON으로 적는다. 소수점이 나라 설정에 흔들리지 않게 InvariantCulture를 쓴다.
        return "{"
            + $"\"_currencyType\":{(int)type},"
            + $"\"_amount\":{amount.ToString("R", CultureInfo.InvariantCulture)}"
            + "}";
    }

    private static void SetAmountBySerializedObject(AttendanceRewardTableSO table, int index, double amount)
    {
        // index번째 줄의 _amount를 SerializedObject로 바꾼다.
        var serializedTable = new SerializedObject(table);
        serializedTable.FindProperty("_rewards").GetArrayElementAtIndex(index).FindPropertyRelative("_amount").doubleValue = amount;
        serializedTable.ApplyModifiedPropertiesWithoutUndo();
    }
}
