using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Networking;

// 서버 주소에서 출석 보상표 CSV를 받아 AttendanceReward 목록으로 돌려주는 저장소
public class ServerAttendanceRewardRepository : IAttendanceRewardRepository
{
    // 응답을 기다리는 시간(초)
    private const int TimeoutSeconds = 10;

    // 보상표 CSV를 받을 주소
    private readonly string _url;

    // 보상표 CSV를 받을 주소를 담는다
    public ServerAttendanceRewardRepository(string url)
    {
        // 주소가 없으면 어디서 받을지 알 수 없으므로 만들지 않는다
        if (string.IsNullOrEmpty(url))
        {
            throw new ArgumentException("보상표를 받으려면 주소가 필요합니다.", nameof(url));
        }

        // 받을 주소를 담는다
        _url = url;
    }

    // 주소에서 CSV를 받아 읽고 AttendanceReward 목록으로 바꿔 돌려준다
    public async Awaitable<IReadOnlyList<AttendanceReward>> LoadAsync(CancellationToken cancellationToken)
    {
        // 주소로 보낼 요청을 만들고 기다리는 시간을 정한다
        using UnityWebRequest request = UnityWebRequest.Get(_url);
        request.timeout = TimeoutSeconds;

        // 받는 중에 취소되면 요청을 멈추고, 응답을 기다린다
        using (cancellationToken.Register(request.Abort))
        {
            await request.SendWebRequest();
        }
        cancellationToken.ThrowIfCancellationRequested();

        // 받지 못했으면 이유를 담아 알린다
        if (request.result != UnityWebRequest.Result.Success)
        {
            throw new InvalidOperationException($"출석 보상표를 받지 못했습니다. ({_url}, 응답 코드 {request.responseCode}, {request.error})");
        }

        // 받은 CSV 글을 줄 그릇으로 읽는다
        IReadOnlyList<AttendanceRewardRow> rows = AttendanceRewardCsvParser.Parse(request.downloadHandler.text);

        // 줄마다 도메인 보상으로 바꿔 돌려준다
        var rewards = new List<AttendanceReward>(rows.Count);
        foreach (AttendanceRewardRow row in rows)
        {
            rewards.Add(new AttendanceReward(row.Day, row.Type, row.Amount));
        }
        return rewards;
    }
}
