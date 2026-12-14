using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

// 출석 보상 테이블을 게임 서버에서 받아 AttendanceReward 목록으로 바꿔 주는 저장소
public class ServerAttendanceRewardRepository : IAttendanceRewardRepository
{
    // 응답을 기다리는 최대 시간(초)
    private const int TimeoutSeconds = 5;

    // 출석 보상 테이블을 받는 주소
    private readonly string _url;

    public ServerAttendanceRewardRepository(string url)
    {
        _url = url;
    }

    public async Awaitable<IReadOnlyList<AttendanceReward>> LoadRewardsAsync()
    {
        // 서버에 요청을 보내고 응답을 기다린다
        using UnityWebRequest request = UnityWebRequest.Get(_url);
        request.timeout = TimeoutSeconds;
        await request.SendWebRequest();

        // 요청이 실패했으면 이유를 남기고 null을 돌려준다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogWarning($"{nameof(ServerAttendanceRewardRepository)}: 출석 보상 테이블을 받지 못했습니다. ({request.result}, {request.error})");
            return null;
        }

        // 받은 JSON을 보상 목록으로 바꾼다
        return Parse(request.downloadHandler.text);
    }

    private static IReadOnlyList<AttendanceReward> Parse(string json)
    {
        // JSON을 DTO로 읽는다. JSON 형식이 아니면 읽을 수 없는 것으로 본다
        AttendanceRewardTableDTO table;
        try
        {
            table = JsonUtility.FromJson<AttendanceRewardTableDTO>(json);
        }
        catch (ArgumentException exception)
        {
            Debug.LogWarning($"{nameof(ServerAttendanceRewardRepository)}: 응답이 JSON이 아닙니다. ({exception.Message})");
            return null;
        }

        // 보상 목록이 없으면 읽을 수 없는 것으로 본다
        if (table == null || table.rewards == null)
        {
            Debug.LogWarning($"{nameof(ServerAttendanceRewardRepository)}: 응답에 보상 목록이 없습니다.");
            return null;
        }

        // 서버가 순서를 섞어 보내도 1일차부터 놓이도록 정렬한다
        table.rewards.Sort((a, b) => a.day.CompareTo(b.day));

        // 줄마다 일차와 재화 종류를 확인하고 AttendanceReward로 바꾼다
        List<AttendanceReward> rewards = new List<AttendanceReward>();
        foreach (AttendanceRewardDTO dto in table.rewards)
        {
            // 일차가 빠지거나 겹쳤거나, 모르는 재화 종류면 읽을 수 없는 것으로 본다
            if (dto.day != rewards.Count + 1 || !Enum.TryParse(dto.type, out CurrencyType currencyType))
            {
                Debug.LogWarning($"{nameof(ServerAttendanceRewardRepository)}: 보상 줄을 읽을 수 없습니다. (day = {dto.day}, type = {dto.type})");
                return null;
            }

            rewards.Add(new AttendanceReward(currencyType, dto.amount));
        }

        return rewards;
    }
}
