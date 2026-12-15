using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using Cysharp.Threading.Tasks;

// 계정을 이 기기의 PlayerPrefs에 저장해 가입·로그인·로그아웃을 처리하는 인증 서비스.
public class LocalAuthService : IAuthService
{
    private const string PasswordKeyPrefix = "Account_Password_";
    private const string LoggedInEmailKey = "Account_LoggedInEmail";

    public UniTask<AuthResult> LogIn(Account account)
    {
        // 가입된 이메일이 아니면 실패한다.
        string passwordKey = PasswordKeyPrefix + account.Email;
        if (!PlayerPrefs.HasKey(passwordKey))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.AccountNotFound));
        }

        // 저장된 비밀번호 해시와 다르면 실패한다.
        if (PlayerPrefs.GetString(passwordKey) != HashPassword(account.Password))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.WrongPassword));
        }

        // 로그인한 이메일을 적어 두고 디스크에 바로 쓴다.
        PlayerPrefs.SetString(LoggedInEmailKey, account.Email);
        PlayerPrefs.Save();

        return UniTask.FromResult(new AuthResult(true, null));
    }

    public UniTask<AuthResult> Register(Account account)
    {
        // 이미 가입된 이메일이면 실패한다.
        string passwordKey = PasswordKeyPrefix + account.Email;
        if (PlayerPrefs.HasKey(passwordKey))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.EmailAlreadyExists));
        }

        // 비밀번호는 그대로 두지 않고 해시로 바꿔 저장한다.
        PlayerPrefs.SetString(passwordKey, HashPassword(account.Password));
        PlayerPrefs.Save();

        return UniTask.FromResult(new AuthResult(true, null));
    }

    public void LogOut()
    {
        // 로그인한 이메일 기록을 지우고 디스크에 바로 쓴다.
        PlayerPrefs.DeleteKey(LoggedInEmailKey);
        PlayerPrefs.Save();
    }

    private static string HashPassword(string password)
    {
        // 비밀번호를 SHA-256으로 바꿔 16진수 문자열로 돌려준다.
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(hash).Replace("-", string.Empty);
        }
    }
}
