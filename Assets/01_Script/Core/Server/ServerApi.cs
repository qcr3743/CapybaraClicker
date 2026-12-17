// 게임 API 서버에 요청을 보내고 응답을 반환하는 정적 클래스

using System;
using UnityEngine;
using UnityEngine.Networking;
using Cysharp.Threading.Tasks;

public class ServerApi
{
    // 서버 주소
    private const string BaseUrl = "http://127.0.0.1:8000";

    // 요청 하나가 응답을 기다리는 최대 시간(초)
    private const int TimeoutSeconds = 5;

    // 유니태스크란 기존 C# 태스크를 좀 더 유니티에 맞게 개조한 외부 라이브러리
    // - 클래스 대신 구조체를 씀으로써 매번 메모리 힙 할당 x
    // - 유니티 이벤트 사이클에 맞춘 여러 추가 비동기 함수들이 있음
    
    public async static UniTask<ServerResponse> GetAsync(string path, string token = null)
    {
        // 1. 주소와 경로를 합쳐서 최종 주소를 만듬   
        string finalUrl = BaseUrl + path;
        
        // 2. GET 요청을 보낸다
        using (UnityWebRequest request = UnityWebRequest.Get(finalUrl))
        {
            // 응답이 없으면 끊도록 타임아웃을 건다
            request.timeout = TimeoutSeconds;

            // 3. 요청을 보낸다 (비동기 함수라서 기다려야함)
            try
            {
                if (!string.IsNullOrEmpty(token))
                {
                    request.SetRequestHeader("Authorization", "Bearer " + token);
                }
                
                await request.SendWebRequest().ToUniTask();
            }

            catch (Exception e)
            {
                LogRequestFailure(path, request.responseCode, e.Message);
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }

    public async static UniTask<ServerResponse> PostAsync(string path, string json, string token = null)
    {
        // 1. 주소와 경로를 합쳐서 최종 주소를 만듬   
        string finalUrl = BaseUrl + path;
        
        // 2. POST 요청을 보낸다
        using (UnityWebRequest request = UnityWebRequest.Post(finalUrl, json, "application/json"))
        {
            // 응답이 없으면 끊도록 타임아웃을 건다
            request.timeout = TimeoutSeconds;
            
            if (!string.IsNullOrEmpty(token))
            {
                request.SetRequestHeader("Authorization", "Bearer " + token);
            }

            // 3. 요청을 보낸다 (비동기 함수라서 기다려야함)
            try
            {
                await request.SendWebRequest().ToUniTask();
            }

            catch(Exception e)
            {
                LogRequestFailure(path, request.responseCode, e.Message);
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }

    private static void LogRequestFailure(string path, long statusCode, string message)
    {
        // 4xx는 "이미 가입한 이메일"처럼 호출한 쪽이 상태 코드로 처리하는 실패라 경고로 남긴다
        if (statusCode >= 400 && statusCode < 500)
        {
            Debug.LogWarning($"서버 요청에 실패 했습니다.: {path}, {message}");
            return;
        }

        // 그 밖의 실패(연결 실패, 5xx)는 에러로 남긴다
        Debug.LogError($"서버 요청에 실패 했습니다.: {path}, {message}");
    }
}
