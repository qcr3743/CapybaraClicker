// 가입과 로그인, 로그아웃을 맡는 인증 서비스의 약속.
using Cysharp.Threading.Tasks;

public interface IAuthService
{
    // 계정으로 로그인한다.
    UniTask<AuthResult> LogIn(Account account);

    // 새 계정을 가입시킨다.
    UniTask<AuthResult> Register(Account account);

    // 로그아웃한다.
    void LogOut();
}
