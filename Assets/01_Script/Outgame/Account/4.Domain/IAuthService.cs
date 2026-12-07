// 가입과 로그인, 로그아웃을 맡는 인증 서비스의 약속.

public interface IAuthService
{
    // 계정으로 로그인한다
    AuthResult SignIn(Account account);
    
    //새 계정을 가입시킨다
    AuthResult SignUp(Account account);
    
    //로그아웃
    void SignOut();
}