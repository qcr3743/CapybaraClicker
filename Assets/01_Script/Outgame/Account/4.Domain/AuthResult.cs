// 가입이나 로그인이 성공했는지와, 실패했다면 그 이유를 담은 결과.
public class AuthResult
{
    // 성공했으면 true다.
    public bool IsSuccess { get; }

    // 실패한 이유다. 성공했으면 null이다.
    public AuthFailReason? FailReason { get; }
    
    public string Email { get; }
    public string AccessToken { get; }

    public AuthResult(bool isSuccess, AuthFailReason? failReason, string email = null, string accessToken = null)
    {
        // 성공 여부를 담는다.
        IsSuccess = isSuccess;

        // 성공했으면 실패 이유를 남기지 않는다.
        FailReason = isSuccess ? null : failReason;
        
        Email = email;
        AccessToken = accessToken;
    }
}
