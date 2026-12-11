using System;
using NUnit.Framework;

// 서버 출석 보상표 저장소가 주소를 검사해 만들어지는지 확인하는 테스트.
public class ServerAttendanceRewardRepositoryTests
{
    [Test]
    public void 주소가_http_127_0_0_1_8000_tables_attendance_reward면_예외를_던지지_않는다()
    {
        // 준비와 실행: 로컬 서버 주소로 저장소를 만든다.
        TestDelegate create = () => new ServerAttendanceRewardRepository("http://127.0.0.1:8000/tables/attendance_reward");

        // 확인: 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(create);
    }

    [Test]
    public void url이_null이면_ArgumentException을_던진다()
    {
        // 준비와 실행: null 주소로 저장소를 만든다.
        TestDelegate create = () => new ServerAttendanceRewardRepository(null);

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }

    [Test]
    public void url이_빈_문자열이면_ArgumentException을_던진다()
    {
        // 준비와 실행: 빈 주소로 저장소를 만든다.
        TestDelegate create = () => new ServerAttendanceRewardRepository(string.Empty);

        // 확인: ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(create);
    }
}
