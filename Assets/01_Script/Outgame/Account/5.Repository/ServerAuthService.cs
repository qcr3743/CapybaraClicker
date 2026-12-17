using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using Cysharp.Threading.Tasks;

// 가입·로그인 요청 때 서버로 보내는 JSON 본문.
public class AccountServerRequest
{
    // JsonUtility가 필드 이름을 JSON 키로 쓰므로 서버 키에 맞춰 public 소문자 필드로 둔다.
    public string email;
    public string password;

    public AccountServerRequest(string email, string password)
    {
        // 보낼 이메일과 비밀번호를 담는다.
        this.email = email;
        this.password = password;
    }
}

// 게임 서버 API로 가입·로그인을 처리하는 인증 서비스.
public class ServerAuthService : IAuthService
{
    public async UniTask<AuthResult> LogIn(Account account)
    {
        // 이메일과 비밀번호를 JSON으로 바꾼다.
        AccountServerRequest requestData = new AccountServerRequest(account.Email, account.Password);
        string data = JsonUtility.ToJson(requestData);

        // 서버에 로그인을 요청하고 응답을 기다린다.
        ServerResponse response = await ServerApi.PostAsync("/auth/login", data);

        // 성공 응답이면 로그인에 성공한다.
        if (response.IsSuccess)
        {
            LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response.Body);
            return new AuthResult(true, null, loginResponse.email, loginResponse.access_token);
        }

        // 401이면 비밀번호가 틀린 것으로 본다.
        if (response.StatusCode == 401)
        {
            return new AuthResult(false, AuthFailReason.WrongPassword);
        }

        // 그 밖의 실패는 이유 없이 실패로 돌려준다.
        return new AuthResult(false, null);
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        // 이메일과 비밀번호를 JSON으로 바꾼다.
        AccountServerRequest requestData = new AccountServerRequest(account.Email, account.Password);
        string data = JsonUtility.ToJson(requestData);

        // 서버에 가입을 요청하고 응답을 기다린다.
        ServerResponse response = await ServerApi.PostAsync("/auth/register", data);

        // 성공 응답이면 가입에 성공한다.
        if (response.IsSuccess)
        {
            // 응답 본문에서 이메일과 액세스 토큰을 꺼낸다.
            LoginResponse loginResponse = JsonUtility.FromJson<LoginResponse>(response.Body);
            return new AuthResult(true, null, loginResponse.email, loginResponse.access_token);
        }

        // 400이면 이미 가입된 이메일로 본다.
        if (response.StatusCode == 400)
        {
            return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
        }

        // 그 밖의 실패는 이유 없이 실패로 돌려준다.
        return new AuthResult(false, null);
    }

    public void LogOut()
    {
        // 서버 로그아웃 API가 아직 없어서 할 일이 없다.
    }
}
