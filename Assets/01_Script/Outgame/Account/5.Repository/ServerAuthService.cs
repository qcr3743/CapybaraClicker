using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class AccountServerRequest
{
    public string email;
    public string password;

    public AccountServerRequest(string email, string password)
    {
        this.email = email;
        this.password = password;
    }
}

public class ServerAuthService : IAuthService
{
    public async UniTask<AuthResult> LogIn(Account account)
    {
        AccountServerRequest requestData = new AccountServerRequest(account.Email, account.Password);
        string data = JsonUtility.ToJson(requestData);
        ServerResponse response = await ServerApi.PostAsync("/auth/login", data);
        
        if (response.IsSuccess)
        {
            return new AuthResult(true, null);
        }

        if (response.StatusCode == 401)
        {
            return new AuthResult(false, AuthFailReason.WrongPassword);
        }

        return new AuthResult(false, null);
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        AccountServerRequest requestData = new AccountServerRequest(account.Email, account.Password);
        string data = JsonUtility.ToJson(requestData);
        ServerResponse response = await ServerApi.PostAsync("/auth/register", data);
        
        if (response.IsSuccess)
        {
            return new AuthResult(true, null);
        }

        if (response.StatusCode == 400)
        {
            return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
        }

        return new AuthResult(false, null);
    }

    public void LogOut()
    {
        
    }
}
