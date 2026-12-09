using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// 룰렛 설정이 스펙 표의 기본 값을 갖고, 잘못된 값을 Validate로 막는지 확인하는 테스트.
public class RouletteSettingsTests
{
    // spec-fixed.md '보상과 설정 값' 절의 칸별 젬 개수.
    private static readonly int[] SpecGemAmounts = { 1, 2, 3, 5, 10, 30 };

    // 테스트에서 만든 설정. 끝나면 지운다.
    private readonly List<RouletteSettingsSO> _settings = new List<RouletteSettingsSO>();

    [TearDown]
    public void TearDown()
    {
        // 만든 설정을 모두 지운다.
        foreach (RouletteSettingsSO settings in _settings)
        {
            UnityEngine.Object.DestroyImmediate(settings);
        }
        _settings.Clear();
    }

    [Test]
    public void 새로_만든_설정의_칸별_젬_개수는_스펙_표와_같다()
    {
        // 준비: 기본 값 그대로 설정을 만든다.
        RouletteSettingsSO settings = CreateSettings();

        // 실행: 칸별 젬 개수를 읽는다.
        IReadOnlyList<int> gemAmounts = settings.GemAmounts;

        // 확인: 0번 칸부터 1, 2, 3, 5, 10, 30이어야 한다.
        Assert.That(gemAmounts, Is.EqualTo(SpecGemAmounts));
    }

    [Test]
    public void 새로_만든_설정의_하루_무료_횟수는_3이다()
    {
        // 준비와 실행: 기본 값 그대로 설정을 만들어 하루 무료 횟수를 읽는다.
        int dailyFreeCount = CreateSettings().DailyFreeCount;

        // 확인: 3이어야 한다.
        Assert.That(dailyFreeCount, Is.EqualTo(3));
    }

    [Test]
    public void 새로_만든_설정의_회전_시간은_3초다()
    {
        // 준비와 실행: 기본 값 그대로 설정을 만들어 회전 시간을 읽는다.
        float spinDuration = CreateSettings().SpinDuration;

        // 확인: 3이어야 한다.
        Assert.That(spinDuration, Is.EqualTo(3f));
    }

    [Test]
    public void 실제_RouletteSettings_에셋은_스펙_표의_값을_갖는다()
    {
        // 준비: 기획 값이 든 실제 에셋을 읽는다.
        RouletteSettingsSO asset = AssetDatabase.LoadAssetAtPath<RouletteSettingsSO>("Assets/07_Data/RouletteSettings.asset");

        // 확인: 에셋이 있고 칸별 젬 개수·하루 횟수·회전 시간이 스펙 표와 같아야 한다.
        Assert.That(asset, Is.Not.Null);
        Assert.That(asset.GemAmounts, Is.EqualTo(SpecGemAmounts));
        Assert.That(asset.DailyFreeCount, Is.EqualTo(3));
        Assert.That(asset.SpinDuration, Is.EqualTo(3f));
    }

    [Test]
    public void 기본_값을_검사하면_예외를_던지지_않는다()
    {
        // 준비: 기본 값 그대로 설정을 만든다.
        RouletteSettingsSO settings = CreateSettings();

        // 실행: 검사한다.
        TestDelegate validate = () => settings.Validate();

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(validate);
    }

    [Test]
    public void 칸이_5개면_검사에서_InvalidOperationException을_던진다()
    {
        // 준비: 칸 5개짜리 설정을 만든다.
        RouletteSettingsSO settings = CreateSettings();
        SetGemAmounts(settings, new[] { 1, 2, 3, 5, 10 });

        // 실행: 검사한다.
        TestDelegate validate = () => settings.Validate();

        // 확인: InvalidOperationException이 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 칸이_7개면_검사에서_InvalidOperationException을_던진다()
    {
        // 준비: 칸 7개짜리 설정을 만든다.
        RouletteSettingsSO settings = CreateSettings();
        SetGemAmounts(settings, new[] { 1, 2, 3, 5, 10, 30, 50 });

        // 실행: 검사한다.
        TestDelegate validate = () => settings.Validate();

        // 확인: InvalidOperationException이 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 젬_개수가_0인_칸이_있으면_검사에서_InvalidOperationException을_던진다()
    {
        // 준비: 2번 칸 젬 개수가 0인 설정을 만든다.
        RouletteSettingsSO settings = CreateSettings();
        SetGemAmounts(settings, new[] { 1, 2, 0, 5, 10, 30 });

        // 실행: 검사한다.
        TestDelegate validate = () => settings.Validate();

        // 확인: InvalidOperationException이 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 젬_개수가_음수인_칸이_있으면_검사에서_InvalidOperationException을_던진다()
    {
        // 준비: 5번 칸 젬 개수가 -1인 설정을 만든다.
        RouletteSettingsSO settings = CreateSettings();
        SetGemAmounts(settings, new[] { 1, 2, 3, 5, 10, -1 });

        // 실행: 검사한다.
        TestDelegate validate = () => settings.Validate();

        // 확인: InvalidOperationException이 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 젬_개수가_1인_칸만_있어도_검사에서_예외를_던지지_않는다()
    {
        // 준비: 모든 칸이 1인 설정을 만든다. 1은 허용하는 가장 작은 값이다.
        RouletteSettingsSO settings = CreateSettings();
        SetGemAmounts(settings, new[] { 1, 1, 1, 1, 1, 1 });

        // 실행: 검사한다.
        TestDelegate validate = () => settings.Validate();

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(validate);
    }

    [Test]
    public void 하루_무료_횟수가_0이면_검사에서_InvalidOperationException을_던진다()
    {
        // 준비: 하루 무료 횟수 0인 설정을 만든다.
        RouletteSettingsSO settings = CreateSettings();
        SetDailyFreeCount(settings, 0);

        // 실행: 검사한다.
        TestDelegate validate = () => settings.Validate();

        // 확인: InvalidOperationException이 나야 한다.
        Assert.Throws<InvalidOperationException>(validate);
    }

    [Test]
    public void 하루_무료_횟수가_1이면_검사에서_예외를_던지지_않는다()
    {
        // 준비: 하루 무료 횟수 1인 설정을 만든다. 1은 허용하는 가장 작은 값이다.
        RouletteSettingsSO settings = CreateSettings();
        SetDailyFreeCount(settings, 1);

        // 실행: 검사한다.
        TestDelegate validate = () => settings.Validate();

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(validate);
    }

    [Test]
    public void 검사_예외_메시지에_어긴_칸_번호가_들어_있다()
    {
        // 준비: 4번 칸 젬 개수가 0인 설정을 만든다.
        RouletteSettingsSO settings = CreateSettings();
        SetGemAmounts(settings, new[] { 1, 2, 3, 5, 0, 30 });

        // 실행: 검사해서 나는 예외를 받는다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => settings.Validate());

        // 확인: 메시지에 4번 칸이 들어 있어야 한다.
        Assert.That(exception.Message, Does.Contain("4번 칸"));
    }

    // 기본 값 그대로 설정을 만들고 목록에 담아 끝날 때 지운다.
    private RouletteSettingsSO CreateSettings()
    {
        RouletteSettingsSO settings = ScriptableObject.CreateInstance<RouletteSettingsSO>();
        _settings.Add(settings);
        return settings;
    }

    // 칸별 젬 개수를 SerializedObject로 바꾼다.
    private static void SetGemAmounts(RouletteSettingsSO settings, int[] gemAmounts)
    {
        var serialized = new SerializedObject(settings);
        SerializedProperty array = serialized.FindProperty("_gemAmounts");
        array.arraySize = gemAmounts.Length;
        for (int i = 0; i < gemAmounts.Length; i++)
        {
            array.GetArrayElementAtIndex(i).intValue = gemAmounts[i];
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    // 하루 무료 횟수를 SerializedObject로 바꾼다.
    private static void SetDailyFreeCount(RouletteSettingsSO settings, int dailyFreeCount)
    {
        var serialized = new SerializedObject(settings);
        serialized.FindProperty("_dailyFreeCount").intValue = dailyFreeCount;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
