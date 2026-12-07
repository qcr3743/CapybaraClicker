using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 로그인 화면에서 이메일·비밀번호 입력을 받고 안내 글을 보여 주는 UI 클래스.
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    private void Start()
    {
        // 처음에는 안내 글을 비워 둔다.
        _messageText.text = string.Empty;

        // 로그인 버튼 클릭을 받을 함수를 연결한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnDestroy()
    {
        // 연결한 버튼 클릭 함수를 해제한다.
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
    }

    private void OnLoginButtonClicked()
    {
        // 로그인 버튼을 눌렀을 때 하는 일은 나중에 만든다.
        Debug.Log("로그인");
    }
}
