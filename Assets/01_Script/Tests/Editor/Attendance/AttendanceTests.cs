using System;
using System.Collections.Generic;
using NUnit.Framework;

// 출석 기록이 받을 수 있는지·오늘 받을 칸·칸 상태를 출석 규칙대로 계산하는지 확인하는 테스트.
public class AttendanceTests
{
    // 테스트에서 고정한 오늘 날짜. 어제·내일·5일 전은 이 날짜에서 센다.
    private static readonly DateTime Today = new DateTime(2026, 3, 15);

    private static readonly DateTime Yesterday = Today.AddDays(-1);

    private static readonly DateTime Tomorrow = Today.AddDays(1);

    private static readonly DateTime FiveDaysAgo = Today.AddDays(-5);

    // ---------- Attendance 생성자 ----------

    [Test]
    public void 받은_칸_수_3_마지막_수령일_어제를_넣으면_ClaimedCount는_3이다()
    {
        // 준비와 실행: 받은 칸 수 3, 마지막 수령일 어제로 기록을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 확인: 받은 칸 수가 3이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일_어제를_넣으면_LastClaimedDate는_어제다()
    {
        // 준비와 실행: 받은 칸 수 3, 마지막 수령일 어제로 기록을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 확인: 마지막 수령일이 어제여야 한다.
        Assert.That(attendance.LastClaimedDate, Is.EqualTo(Yesterday));
    }

    [Test]
    public void 마지막_수령일에_null을_넣으면_LastClaimedDate는_null이다()
    {
        // 준비와 실행: 마지막 수령일 null로 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 확인: 마지막 수령일이 null이어야 한다.
        Assert.That(attendance.LastClaimedDate, Is.Null);
    }

    [Test]
    public void 받은_칸_수_0이면_예외를_던지지_않는다()
    {
        // 준비와 실행: 받은 칸 수 0으로 기록을 만든다.
        TestDelegate create = () => new Attendance(0, null);

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(create);
    }

    [Test]
    public void 받은_칸_수_7이면_예외를_던지지_않는다()
    {
        // 준비와 실행: 받은 칸 수 7로 기록을 만든다.
        TestDelegate create = () => new Attendance(7, Yesterday);

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(create);
    }

    [Test]
    public void 받은_칸_수_마이너스_1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비와 실행: 받은 칸 수 -1로 기록을 만든다.
        TestDelegate create = () => new Attendance(-1, null);

        // 확인: 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 받은_칸_수_8이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비와 실행: 받은 칸 수 8로 기록을 만든다.
        TestDelegate create = () => new Attendance(8, Yesterday);

        // 확인: 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    // ---------- Attendance.CanClaim ----------

    [Test]
    public void 받은_적_없는_기록_0_null이면_true를_돌려준다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_어제면_true를_돌려준다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_오늘이면_false를_돌려준다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 오늘인 기록을 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_5일_전이면_true를_돌려준다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 5일 전인 기록을 만든다.
        Attendance attendance = new Attendance(3, FiveDaysAgo);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_내일이면_false를_돌려준다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 내일인 기록을 만든다(시계를 뒤로 돌림).
        Attendance attendance = new Attendance(3, Tomorrow);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 마지막_수령일이_내일인_기록에_물은_뒤에도_ClaimedCount는_3_그대로다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 내일인 기록을 만든다.
        Attendance attendance = new Attendance(3, Tomorrow);

        // 실행: 오늘 받을 수 있는지 묻는다.
        attendance.CanClaim(Today);

        // 확인: 받은 칸 수가 3 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
    }

    [Test]
    public void 마지막_수령일이_내일인_기록에_물은_뒤에도_LastClaimedDate는_내일_그대로다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 내일인 기록을 만든다.
        Attendance attendance = new Attendance(3, Tomorrow);

        // 실행: 오늘 받을 수 있는지 묻는다.
        attendance.CanClaim(Today);

        // 확인: 마지막 수령일이 내일 그대로여야 한다.
        Assert.That(attendance.LastClaimedDate, Is.EqualTo(Tomorrow));
    }

    [Test]
    public void 마지막_수령일이_오늘_00시00분이고_오늘이_같은_날_23시59분이면_false를_돌려준다()
    {
        // 준비: 마지막 수령일이 오늘 00:00인 기록을 만든다.
        Attendance attendance = new Attendance(3, Today);
        DateTime sameDayLate = Today.AddHours(23).AddMinutes(59);

        // 실행: 같은 날 23:59에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(sameDayLate);

        // 확인: 같은 날이므로 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 마지막_수령일이_어제_23시59분이고_오늘이_00시00분이면_true를_돌려준다()
    {
        // 준비: 마지막 수령일이 어제 23:59인 기록을 만든다.
        Attendance attendance = new Attendance(3, Today.AddMinutes(-1));

        // 실행: 오늘 00:00에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 날짜가 바뀌었으므로 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    // ---------- Attendance.GetTodayDay ----------

    [Test]
    public void 받은_적_없는_기록_0_null이면_1을_돌려준다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘 받을 칸을 묻는다.
        int todayDay = attendance.GetTodayDay(Today);

        // 확인: 1일차여야 한다.
        Assert.That(todayDay, Is.EqualTo(1));
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_어제면_4를_돌려준다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행: 오늘 받을 칸을 묻는다.
        int todayDay = attendance.GetTodayDay(Today);

        // 확인: 4일차여야 한다.
        Assert.That(todayDay, Is.EqualTo(4));
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_5일_전이면_4를_돌려준다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 5일 전인 기록을 만든다.
        Attendance attendance = new Attendance(3, FiveDaysAgo);

        // 실행: 오늘 받을 칸을 묻는다.
        int todayDay = attendance.GetTodayDay(Today);

        // 확인: 빠진 날이 있어도 다음 칸인 4일차여야 한다.
        Assert.That(todayDay, Is.EqualTo(4));
    }

    [Test]
    public void 받은_칸_수_6_마지막_수령일이_어제면_7을_돌려준다()
    {
        // 준비: 받은 칸 수 6, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(6, Yesterday);

        // 실행: 오늘 받을 칸을 묻는다.
        int todayDay = attendance.GetTodayDay(Today);

        // 확인: 7일차여야 한다.
        Assert.That(todayDay, Is.EqualTo(7));
    }

    // ---------- Attendance.GetSlotState ----------

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_어제면_1에서_3일차는_Claimed다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행: 1~3일차 상태를 묻는다.
        List<AttendanceSlotState> states = GetSlotStates(attendance, 1, 3);

        // 확인: 모두 받음이어야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.Claimed));
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_어제면_4일차는_Ready다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행: 4일차 상태를 묻는다.
        AttendanceSlotState state = attendance.GetSlotState(4, Today);

        // 확인: 오늘 받을 칸이어야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_어제면_5에서_7일차는_NotYet이다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행: 5~7일차 상태를 묻는다.
        List<AttendanceSlotState> states = GetSlotStates(attendance, 5, 7);

        // 확인: 모두 아직 아님이어야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.NotYet));
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_오늘이면_1에서_3일차는_Claimed다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 오늘인 기록을 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 1~3일차 상태를 묻는다.
        List<AttendanceSlotState> states = GetSlotStates(attendance, 1, 3);

        // 확인: 모두 받음이어야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.Claimed));
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_오늘이면_4에서_7일차는_NotYet이다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 오늘인 기록을 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 4~7일차 상태를 묻는다.
        List<AttendanceSlotState> states = GetSlotStates(attendance, 4, 7);

        // 확인: 모두 아직 아님이어야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.NotYet));
    }

    [Test]
    public void 받은_적_없는_기록_0_null이면_1일차는_Ready다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 1일차 상태를 묻는다.
        AttendanceSlotState state = attendance.GetSlotState(1, Today);

        // 확인: 오늘 받을 칸이어야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void 받은_적_없는_기록_0_null이면_2에서_7일차는_NotYet이다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 2~7일차 상태를 묻는다.
        List<AttendanceSlotState> states = GetSlotStates(attendance, 2, 7);

        // 확인: 모두 아직 아님이어야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.NotYet));
    }

    [Test]
    public void 받은_칸_수_6_마지막_수령일이_어제면_7일차는_Ready다()
    {
        // 준비: 받은 칸 수 6, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(6, Yesterday);

        // 실행: 7일차 상태를 묻는다.
        AttendanceSlotState state = attendance.GetSlotState(7, Today);

        // 확인: 오늘 받을 칸이어야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_내일이면_4일차는_NotYet이다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 내일인 기록을 만든다(시계를 뒤로 돌림).
        Attendance attendance = new Attendance(3, Tomorrow);

        // 실행: 4일차 상태를 묻는다.
        AttendanceSlotState state = attendance.GetSlotState(4, Today);

        // 확인: 오늘 받을 수 없으므로 아직 아님이어야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.NotYet));
    }

    [Test]
    public void day가_0이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비와 실행: 받은 칸 수 3, 마지막 수령일 어제인 기록에 0일차 상태를 묻는다.
        Attendance attendance = new Attendance(3, Yesterday);
        TestDelegate getSlotState = () => attendance.GetSlotState(0, Today);

        // 확인: 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(getSlotState);
    }

    [Test]
    public void day가_8이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비와 실행: 받은 칸 수 3, 마지막 수령일 어제인 기록에 8일차 상태를 묻는다.
        Attendance attendance = new Attendance(3, Yesterday);
        TestDelegate getSlotState = () => attendance.GetSlotState(8, Today);

        // 확인: 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(getSlotState);
    }

    // ---------- Attendance.TryClaim ----------

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_어제인_기록에_오늘_날짜로_수령하면_true를_돌려준다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행: 오늘 날짜로 수령한다.
        bool claimed = attendance.TryClaim(Today);

        // 확인: 수령에 성공해야 한다.
        Assert.That(claimed, Is.True);
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_어제인_기록에_오늘_날짜로_수령하면_ClaimedCount는_4가_된다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행: 오늘 날짜로 수령한다.
        attendance.TryClaim(Today);

        // 확인: 받은 칸 수가 4여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(4));
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_어제인_기록에_오늘_날짜로_수령하면_LastClaimedDate는_오늘이_된다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행: 오늘 날짜로 수령한다.
        attendance.TryClaim(Today);

        // 확인: 마지막 수령일이 오늘이어야 한다.
        Assert.That(attendance.LastClaimedDate, Is.EqualTo(Today));
    }

    [Test]
    public void 받은_적_없는_기록_0_null에_오늘_날짜로_수령하면_true를_돌려준다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘 날짜로 수령한다.
        bool claimed = attendance.TryClaim(Today);

        // 확인: 수령에 성공해야 한다.
        Assert.That(claimed, Is.True);
    }

    [Test]
    public void 받은_적_없는_기록_0_null에_오늘_날짜로_수령하면_ClaimedCount는_1이_된다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘 날짜로 수령한다.
        attendance.TryClaim(Today);

        // 확인: 받은 칸 수가 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 받은_적_없는_기록_0_null에_오늘_날짜로_수령하면_LastClaimedDate는_오늘이_된다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘 날짜로 수령한다.
        attendance.TryClaim(Today);

        // 확인: 마지막 수령일이 오늘이어야 한다.
        Assert.That(attendance.LastClaimedDate, Is.EqualTo(Today));
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_5일_전인_기록에_오늘_날짜로_수령하면_ClaimedCount는_4가_된다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 5일 전인 기록을 만든다.
        Attendance attendance = new Attendance(3, FiveDaysAgo);

        // 실행: 오늘 날짜로 수령한다.
        attendance.TryClaim(Today);

        // 확인: 빠진 날이 있어도 받은 칸 수가 4여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(4));
    }

    [Test]
    public void 마지막_수령일이_어제_23시59분인_기록에_오늘_00시00분으로_수령하면_true를_돌려준다()
    {
        // 준비: 마지막 수령일이 어제 23:59인 기록을 만든다.
        Attendance attendance = new Attendance(3, Today.AddMinutes(-1));

        // 실행: 오늘 00:00으로 수령한다.
        bool claimed = attendance.TryClaim(Today);

        // 확인: 날짜가 바뀌었으므로 수령에 성공해야 한다.
        Assert.That(claimed, Is.True);
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_어제인_기록에_오늘_15시30분으로_수령하면_LastClaimedDate는_시각_없는_오늘_날짜_00시00분이_된다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);
        DateTime todayAfternoon = Today.AddHours(15).AddMinutes(30);

        // 실행: 오늘 15:30으로 수령한다.
        attendance.TryClaim(todayAfternoon);

        // 확인: 마지막 수령일이 시각 없는 오늘 날짜(00:00)여야 한다.
        Assert.That(attendance.LastClaimedDate, Is.EqualTo(Today));
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_오늘인_기록에_오늘_날짜로_수령하면_false를_돌려준다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 오늘인 기록을 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 오늘 날짜로 수령한다.
        bool claimed = attendance.TryClaim(Today);

        // 확인: 오늘 이미 받았으므로 수령에 실패해야 한다.
        Assert.That(claimed, Is.False);
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_오늘인_기록에_오늘_날짜로_수령한_뒤에도_ClaimedCount는_3_그대로다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 오늘인 기록을 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 오늘 날짜로 수령한다.
        attendance.TryClaim(Today);

        // 확인: 받은 칸 수가 3 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_오늘인_기록에_오늘_날짜로_수령한_뒤에도_LastClaimedDate는_오늘_그대로다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 오늘인 기록을 만든다.
        Attendance attendance = new Attendance(3, Today);

        // 실행: 오늘 날짜로 수령한다.
        attendance.TryClaim(Today);

        // 확인: 마지막 수령일이 오늘 그대로여야 한다.
        Assert.That(attendance.LastClaimedDate, Is.EqualTo(Today));
    }

    [Test]
    public void 받은_적_없는_기록에_오늘_날짜로_수령한_뒤_같은_날_다시_수령하면_두_번째는_false를_돌려준다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘 날짜로 수령한 뒤 같은 날 다시 수령한다.
        attendance.TryClaim(Today);
        bool secondClaimed = attendance.TryClaim(Today);

        // 확인: 두 번째 수령은 실패해야 한다.
        Assert.That(secondClaimed, Is.False);
    }

    [Test]
    public void 받은_적_없는_기록에_오늘_날짜로_두_번_수령해도_ClaimedCount는_1이다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘 날짜로 두 번 수령한다.
        attendance.TryClaim(Today);
        attendance.TryClaim(Today);

        // 확인: 받은 칸 수가 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_내일인_기록에_오늘_날짜로_수령하면_false를_돌려준다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 내일인 기록을 만든다(시계를 뒤로 돌림).
        Attendance attendance = new Attendance(3, Tomorrow);

        // 실행: 오늘 날짜로 수령한다.
        bool claimed = attendance.TryClaim(Today);

        // 확인: 수령에 실패해야 한다.
        Assert.That(claimed, Is.False);
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_내일인_기록에_오늘_날짜로_수령한_뒤에도_ClaimedCount는_3_그대로다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 내일인 기록을 만든다(시계를 뒤로 돌림).
        Attendance attendance = new Attendance(3, Tomorrow);

        // 실행: 오늘 날짜로 수령한다.
        attendance.TryClaim(Today);

        // 확인: 받은 칸 수가 3 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_내일인_기록에_오늘_날짜로_수령한_뒤에도_LastClaimedDate는_내일_그대로다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 내일인 기록을 만든다(시계를 뒤로 돌림).
        Attendance attendance = new Attendance(3, Tomorrow);

        // 실행: 오늘 날짜로 수령한다.
        attendance.TryClaim(Today);

        // 확인: 마지막 수령일이 내일 그대로여야 한다.
        Assert.That(attendance.LastClaimedDate, Is.EqualTo(Tomorrow));
    }

    // ---------- Attendance.GetSlotState (수령 뒤) ----------

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_어제인_기록에_오늘_수령한_뒤_1에서_4일차는_Claimed다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행: 오늘 수령한 뒤 1~4일차 상태를 묻는다.
        attendance.TryClaim(Today);
        List<AttendanceSlotState> states = GetSlotStates(attendance, 1, 4);

        // 확인: 모두 받음이어야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.Claimed));
    }

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_어제인_기록에_오늘_수령한_뒤_5에서_7일차는_NotYet이다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행: 오늘 수령한 뒤 5~7일차 상태를 묻는다.
        attendance.TryClaim(Today);
        List<AttendanceSlotState> states = GetSlotStates(attendance, 5, 7);

        // 확인: 모두 아직 아님이어야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.NotYet));
    }

    [Test]
    public void 받은_적_없는_기록에_오늘_수령한_뒤_1일차는_Claimed다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘 수령한 뒤 1일차 상태를 묻는다.
        attendance.TryClaim(Today);
        AttendanceSlotState state = attendance.GetSlotState(1, Today);

        // 확인: 받음이어야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Claimed));
    }

    [Test]
    public void 받은_적_없는_기록에_오늘_수령한_뒤_2에서_7일차는_NotYet이다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘 수령한 뒤 2~7일차 상태를 묻는다.
        attendance.TryClaim(Today);
        List<AttendanceSlotState> states = GetSlotStates(attendance, 2, 7);

        // 확인: 모두 아직 아님이어야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.NotYet));
    }

    // ---------- Attendance.CanClaim (수령 뒤) ----------

    [Test]
    public void 받은_칸_수_3_마지막_수령일이_어제인_기록에_오늘_수령한_뒤_같은_날_물으면_false를_돌려준다()
    {
        // 준비: 받은 칸 수 3, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(3, Yesterday);

        // 실행: 오늘 수령한 뒤 같은 날 받을 수 있는지 묻는다.
        attendance.TryClaim(Today);
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    // ---------- Attendance.TryClaim (7일차 뒤 순환) ----------

    [Test]
    public void 받은_칸_수_6_마지막_수령일이_어제인_기록에_오늘_날짜로_수령하면_ClaimedCount는_7이_된다()
    {
        // 준비: 받은 칸 수 6, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(6, Yesterday);

        // 실행: 오늘 날짜로 수령한다.
        attendance.TryClaim(Today);

        // 확인: 받은 칸 수가 7이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void 받은_칸_수_6_마지막_수령일이_어제인_기록에_오늘_날짜로_수령하면_true를_돌려준다()
    {
        // 준비: 받은 칸 수 6, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(6, Yesterday);

        // 실행: 오늘 날짜로 수령한다.
        bool claimed = attendance.TryClaim(Today);

        // 확인: 수령에 성공해야 한다.
        Assert.That(claimed, Is.True);
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_어제인_기록에_오늘_날짜로_수령하면_ClaimedCount는_1이_된다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(7, Yesterday);

        // 실행: 오늘 날짜로 수령한다.
        attendance.TryClaim(Today);

        // 확인: 다음 바퀴의 1일차를 받았으므로 받은 칸 수가 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_어제인_기록에_오늘_날짜로_수령하면_LastClaimedDate는_오늘이_된다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(7, Yesterday);

        // 실행: 오늘 날짜로 수령한다.
        attendance.TryClaim(Today);

        // 확인: 마지막 수령일이 오늘이어야 한다.
        Assert.That(attendance.LastClaimedDate, Is.EqualTo(Today));
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_어제인_기록에_오늘_날짜로_수령하면_true를_돌려준다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(7, Yesterday);

        // 실행: 오늘 날짜로 수령한다.
        bool claimed = attendance.TryClaim(Today);

        // 확인: 수령에 성공해야 한다.
        Assert.That(claimed, Is.True);
    }

    [Test]
    public void 받은_적_없는_기록_0_null에_하루씩_날짜를_넘기며_7번_수령하면_ClaimedCount는_7이다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘부터 하루씩 날짜를 넘기며 7번 수령한다.
        ClaimEachDay(attendance, 7);

        // 확인: 받은 칸 수가 7이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void 받은_적_없는_기록_0_null에_하루씩_날짜를_넘기며_8번_수령하면_ClaimedCount는_1이다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘부터 하루씩 날짜를 넘기며 8번 수령한다.
        ClaimEachDay(attendance, 8);

        // 확인: 8번째는 다음 바퀴의 1일차이므로 받은 칸 수가 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_5일_전인_기록에_오늘_날짜로_수령하면_ClaimedCount는_1이_된다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 5일 전인 기록을 만든다.
        Attendance attendance = new Attendance(7, FiveDaysAgo);

        // 실행: 오늘 날짜로 수령한다.
        attendance.TryClaim(Today);

        // 확인: 빠진 날이 있어도 다음 바퀴의 1일차를 받으므로 받은 칸 수가 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_오늘인_기록에_오늘_날짜로_수령하면_false를_돌려준다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 오늘인 기록을 만든다.
        Attendance attendance = new Attendance(7, Today);

        // 실행: 오늘 날짜로 수령한다.
        bool claimed = attendance.TryClaim(Today);

        // 확인: 오늘 이미 받았으므로 수령에 실패해야 한다.
        Assert.That(claimed, Is.False);
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_오늘인_기록에_오늘_날짜로_수령한_뒤에도_ClaimedCount는_7_그대로다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 오늘인 기록을 만든다.
        Attendance attendance = new Attendance(7, Today);

        // 실행: 오늘 날짜로 수령한다.
        attendance.TryClaim(Today);

        // 확인: 받은 칸 수가 7 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_내일인_기록에_오늘_날짜로_수령하면_false를_돌려준다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 내일인 기록을 만든다(시계를 뒤로 돌림).
        Attendance attendance = new Attendance(7, Tomorrow);

        // 실행: 오늘 날짜로 수령한다.
        bool claimed = attendance.TryClaim(Today);

        // 확인: 수령에 실패해야 한다.
        Assert.That(claimed, Is.False);
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_내일인_기록에_오늘_날짜로_수령한_뒤에도_ClaimedCount는_7_그대로다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 내일인 기록을 만든다(시계를 뒤로 돌림).
        Attendance attendance = new Attendance(7, Tomorrow);

        // 실행: 오늘 날짜로 수령한다.
        attendance.TryClaim(Today);

        // 확인: 받은 칸 수가 7 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    // ---------- Attendance.GetTodayDay (7일차 뒤 순환) ----------

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_어제면_1을_돌려준다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(7, Yesterday);

        // 실행: 오늘 받을 칸을 묻는다.
        int todayDay = attendance.GetTodayDay(Today);

        // 확인: 다음 바퀴의 1일차여야 한다.
        Assert.That(todayDay, Is.EqualTo(1));
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_오늘이면_1을_돌려준다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 오늘인 기록을 만든다.
        Attendance attendance = new Attendance(7, Today);

        // 실행: 오늘 받을 칸을 묻는다.
        int todayDay = attendance.GetTodayDay(Today);

        // 확인: 다음 바퀴의 1일차여야 한다.
        Assert.That(todayDay, Is.EqualTo(1));
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_5일_전이면_1을_돌려준다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 5일 전인 기록을 만든다.
        Attendance attendance = new Attendance(7, FiveDaysAgo);

        // 실행: 오늘 받을 칸을 묻는다.
        int todayDay = attendance.GetTodayDay(Today);

        // 확인: 빠진 날이 있어도 다음 바퀴의 1일차여야 한다.
        Assert.That(todayDay, Is.EqualTo(1));
    }

    // ---------- Attendance.GetSlotState (7일차 뒤 순환) ----------

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_오늘이면_1에서_7일차는_Claimed다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 오늘인 기록을 만든다.
        Attendance attendance = new Attendance(7, Today);

        // 실행: 1~7일차 상태를 묻는다.
        List<AttendanceSlotState> states = GetSlotStates(attendance, 1, 7);

        // 확인: 모두 받음이어야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.Claimed));
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_어제면_1일차는_Ready다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(7, Yesterday);

        // 실행: 1일차 상태를 묻는다.
        AttendanceSlotState state = attendance.GetSlotState(1, Today);

        // 확인: 다음 바퀴의 오늘 받을 칸이어야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_어제면_2에서_7일차는_NotYet이다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(7, Yesterday);

        // 실행: 2~7일차 상태를 묻는다.
        List<AttendanceSlotState> states = GetSlotStates(attendance, 2, 7);

        // 확인: 모두 아직 아님이어야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.NotYet));
    }

    [Test]
    public void 받은_칸_수_6_마지막_수령일이_어제인_기록에_오늘_수령한_뒤_1에서_7일차는_Claimed다()
    {
        // 준비: 받은 칸 수 6, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(6, Yesterday);

        // 실행: 오늘 수령한 뒤 1~7일차 상태를 묻는다.
        attendance.TryClaim(Today);
        List<AttendanceSlotState> states = GetSlotStates(attendance, 1, 7);

        // 확인: 모두 받음이어야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.Claimed));
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_어제인_기록에_오늘_수령한_뒤_1일차는_Claimed다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(7, Yesterday);

        // 실행: 오늘 수령한 뒤 1일차 상태를 묻는다.
        attendance.TryClaim(Today);
        AttendanceSlotState state = attendance.GetSlotState(1, Today);

        // 확인: 받음이어야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Claimed));
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_어제인_기록에_오늘_수령한_뒤_2에서_7일차는_NotYet이다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(7, Yesterday);

        // 실행: 오늘 수령한 뒤 2~7일차 상태를 묻는다.
        attendance.TryClaim(Today);
        List<AttendanceSlotState> states = GetSlotStates(attendance, 2, 7);

        // 확인: 모두 아직 아님이어야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.NotYet));
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_어제_23시59분이고_오늘이_00시00분이면_1일차는_Ready다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 어제 23:59인 기록을 만든다.
        Attendance attendance = new Attendance(7, Today.AddMinutes(-1));

        // 실행: 오늘 00:00에 1일차 상태를 묻는다.
        AttendanceSlotState state = attendance.GetSlotState(1, Today);

        // 확인: 날짜가 바뀌었으므로 오늘 받을 칸이어야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_내일이면_1에서_7일차는_Claimed다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 내일인 기록을 만든다(시계를 뒤로 돌림).
        Attendance attendance = new Attendance(7, Tomorrow);

        // 실행: 1~7일차 상태를 묻는다.
        List<AttendanceSlotState> states = GetSlotStates(attendance, 1, 7);

        // 확인: 오늘 받을 수 없으므로 모두 받음이어야 한다.
        Assert.That(states, Is.All.EqualTo(AttendanceSlotState.Claimed));
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_어제인_기록에_day_8을_물으면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비와 실행: 받은 칸 수 7, 마지막 수령일 어제인 기록에 8일차 상태를 묻는다.
        Attendance attendance = new Attendance(7, Yesterday);
        TestDelegate getSlotState = () => attendance.GetSlotState(8, Today);

        // 확인: 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(getSlotState);
    }

    // ---------- Attendance.CanClaim (7일차 뒤 순환) ----------

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_오늘이면_false를_돌려준다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 오늘인 기록을 만든다.
        Attendance attendance = new Attendance(7, Today);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 받은_칸_수_7_마지막_수령일이_어제면_true를_돌려준다()
    {
        // 준비: 받은 칸 수 7, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(7, Yesterday);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 받은_칸_수_6_마지막_수령일이_어제인_기록에_오늘_수령한_뒤_같은_날_물으면_false를_돌려준다()
    {
        // 준비: 받은 칸 수 6, 마지막 수령일 어제인 기록을 만든다.
        Attendance attendance = new Attendance(6, Yesterday);

        // 실행: 오늘 수령한 뒤 같은 날 받을 수 있는지 묻는다.
        attendance.TryClaim(Today);
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    // firstDay~lastDay일차 칸의 상태를 오늘 기준으로 차례대로 모은다.
    private static List<AttendanceSlotState> GetSlotStates(Attendance attendance, int firstDay, int lastDay)
    {
        var states = new List<AttendanceSlotState>();
        for (int day = firstDay; day <= lastDay; day++)
        {
            states.Add(attendance.GetSlotState(day, Today));
        }
        return states;
    }

    // 오늘부터 하루씩 날짜를 넘기며 count번 수령한다.
    private static void ClaimEachDay(Attendance attendance, int count)
    {
        for (int i = 0; i < count; i++)
        {
            attendance.TryClaim(Today.AddDays(i));
        }
    }
}
