using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

// 로그인 화면에서 이메일·비밀번호 입력을 받고, 성공하면 로딩 화면을 보이며 GameScene을 여는 UI 클래스.
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private CanvasGroup _loginPanelCanvasGroup;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    private readonly EmailSpecification _emailSpecification = new EmailSpecification();
    private readonly PasswordSpecification _passwordSpecification = new PasswordSpecification();
    private LogInOrRegisterUseCase _logInOrRegisterUseCase;
    private bool _isLoading;

    private void Start()
    {
        // 가입·로그인 유스케이스를 만든다.
        _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

        // 처음에는 안내 글을 비우고 로딩 화면을 숨긴다.
        _messageText.text = string.Empty;
        _loadingPanel.SetActive(false);

        // 로그인 버튼 클릭을 받을 함수를 연결한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);

        // 두 칸의 글자가 바뀔 때마다 규칙을 검사하도록 연결한다.
        _emailInput.onValueChanged.AddListener(OnInputChanged);
        _passwordInput.onValueChanged.AddListener(OnInputChanged);

        // 처음 입력 상태로 로그인 버튼을 켜거나 끈다.
        ValidateInputs();
    }

    private void OnDestroy()
    {
        // 연결한 버튼 클릭 함수와 입력 검사 함수를 해제한다.
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        _emailInput.onValueChanged.RemoveListener(OnInputChanged);
        _passwordInput.onValueChanged.RemoveListener(OnInputChanged);
    }

    private void OnInputChanged(string _)
    {
        // 글자가 바뀌면 두 칸을 다시 검사한다.
        ValidateInputs();
    }

    private void ValidateInputs()
    {
        // 두 칸이 각 명세를 지키는지 본다.
        string email = _emailInput.text;
        string password = _passwordInput.text;
        bool isEmailValid = _emailSpecification.IsSatisfiedBy(email);
        bool isPasswordValid = _passwordSpecification.IsSatisfiedBy(password);

        // 둘 다 지킬 때만 로그인 버튼을 켠다.
        _loginButton.interactable = isEmailValid && isPasswordValid;

        // 글자를 적었는데 틀린 칸이 있으면 이메일부터 이유를 보이고, 아니면 안내 글을 비운다.
        if (!isEmailValid && !string.IsNullOrEmpty(email))
        {
            _messageText.text = _emailSpecification.ErrorMessage;
        }
        else if (!isPasswordValid && !string.IsNullOrEmpty(password))
        {
            _messageText.text = _passwordSpecification.ErrorMessage;
        }
        else
        {
            _messageText.text = string.Empty;
        }
    }

    private async void OnLoginButtonClicked()
    {
        // 이미 게임 씬을 불러오는 중이면 다시 처리하지 않는다.
        if (_isLoading)
        {
            return;
        }

        // 첫 요청을 보내기 전에 로그인 화면의 입력을 모두 잠근다.
        SetInputLocked(true);

        try
        {
            // 두 칸의 글자를 유스케이스에 넘겨 가입하거나 로그인한다.
            AuthResult result = await _logInOrRegisterUseCase.Execute(_emailInput.text, _passwordInput.text);

            // 실패하면 이유를 한국어로 보여 주고 다시 입력할 수 있게 잠금을 푼다.
            if (!result.IsSuccess)
            {
                _messageText.text = GetFailMessage(result.FailReason);
                SetInputLocked(false);
                return;
            }

            // 성공하면 로그인한 이메일을 안내 글과 Console에 남긴다.
            string message = $"로그인 성공! {AccountManager.Instance.Email}";
            _messageText.text = message;
            Debug.Log(message);

            // 서버에서 플레이어 데이터를 불러온다.
            await PlayerDataManager.Instance.LoadAsync();

            // 로딩 화면을 보이며 게임 씬을 불러온다. 씬을 옮기므로 잠금은 풀지 않는다.
            StartCoroutine(LoadGameScene());
        }
        catch (Exception e)
        {
            // Todo. 여러 문제로 데이터 불러오기에 실패한다면
            // 1. 3번 정도 재시도
            // 2. 그래도 실패하면 안내 팝업과 함께 게임 재시작 유도
            // 3. 최악: 새 데이터로 덮어쓴다
            Debug.LogException(e);

            // 다시 시도할 수 있게 잠금을 푼다.
            SetInputLocked(false);
        }
    }

    private void SetInputLocked(bool isLocked)
    {
        // 다시 누르는 것을 막는 표시를 바꾼다.
        _isLoading = isLocked;

        // 로그인 패널 안의 입력칸과 버튼을 한꺼번에 잠그거나 푼다.
        _loginPanelCanvasGroup.interactable = !isLocked;
    }

    private IEnumerator LoadGameScene()
    {
        // 로그인 패널을 끄고 로딩 패널을 켠다.
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);
        SetProgress(0f);

        // 게임 씬을 비동기로 불러오기 시작한다.
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);

        // 다 불러올 때까지 매 프레임 진행률을 보인다. progress는 0.9까지 오른 뒤 씬 활성화 단계로 넘어간다.
        while (!operation.isDone)
        {
            SetProgress(Mathf.Clamp01(operation.progress / 0.9f));
            yield return null;
        }
    }

    private void SetProgress(float progress)
    {
        // 슬라이더와 「72%」 같은 글자로 진행률을 보인다.
        _progressSlider.value = progress;
        _progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
    }

    private static string GetFailMessage(AuthFailReason? reason)
    {
        // 실패 이유에 맞는 한국어 안내 글을 고른다.
        switch (reason)
        {
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입된 이메일입니다.";
            case AuthFailReason.AccountNotFound:
                return "가입되지 않은 계정입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            default:
                return "로그인에 실패했습니다.";
        }
    }
}
