using System.Collections;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

// Calculate/Add가 반환하는 JSON <-> Class 직렬화 객체
[System.Serializable]
public class CalculateResult
{
    public float result;
}


// 숫자 2개 입력칸과 연산 버튼 4개를 OnGUI로 그리고, 서버 /calculate/{연산}에 물어본 결과를 글자로 보여 주는 연습용 계산기.
public class UI_Calculate : MonoBehaviour
{
    // 계산 API의 앞부분. 버튼마다 뒤에 /add, /sub, /mul, /div가 붙는다.
    [SerializeField] private string _baseUrl = "http://127.0.0.1:8000/calculate";

    // 세로 화면에서 기본 GUI가 너무 작아서 키우는 배율.
    [SerializeField] private float _guiScale = 3f;

    private string _number1 = "1";
    private string _number2 = "2";
    private string _resultText = "Press a button";

    // 응답을 기다리는 동안 버튼을 막는다.
    private bool _isRequesting;

    private void OnGUI()
    {
        // 화면 전체를 배율만큼 키워서 그린다.
        GUI.matrix = Matrix4x4.Scale(new Vector3(_guiScale, _guiScale, 1f));

        GUILayout.BeginArea(new Rect(10, 10, 300, 400));

        // 숫자 2개를 입력받는다.
        GUILayout.Label("Number 1");
        _number1 = GUILayout.TextField(_number1);
        GUILayout.Label("Number 2");
        _number2 = GUILayout.TextField(_number2);

        // 버튼 4개. 누르면 그 연산의 경로로 서버에 요청한다.
        GUI.enabled = !_isRequesting;
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("+"))
        {
            RequestCalculate("add");
        }
        if (GUILayout.Button("-"))
        {
            RequestCalculate("sub");
        }
        if (GUILayout.Button("*"))
        {
            RequestCalculate("mul");
        }
        if (GUILayout.Button("/"))
        {
            RequestCalculate("div");
        }
        GUILayout.EndHorizontal();
        GUI.enabled = true;

        // 서버가 돌려준 결과(또는 실패 이유)를 글자로 보여 준다.
        GUILayout.Label("Result");
        GUILayout.Label(_resultText);

        GUILayout.EndArea();
    }

    private async Task RequestCalculate(string operation)
    {
        _isRequesting = true;
        _resultText = "...";

        // 1. 경로에 연산을, 쿼리에 두 숫자를 붙여 주소를 만든다. 예: /calculate/add?number1=1&number2=2
        string url = $"{_baseUrl}/{operation}?number1={UnityWebRequest.EscapeURL(_number1)}&number2={UnityWebRequest.EscapeURL(_number2)}";

        // 2. GET 요청을 보내고 응답을 비동기로 기다린다.
        using UnityWebRequest request = UnityWebRequest.Get(url);
        await request.SendWebRequest();

        // 3. 성공이면 받은 본문을 그대로, 실패면 실패 종류와 상태 코드, 서버가 보낸 이유를 적는다.
        if (request.result == UnityWebRequest.Result.Success)
        {
            string jsonText = request.downloadHandler.text;
            CalculateResult calculateResult = JsonUtility.FromJson<CalculateResult>(jsonText);
            _resultText = calculateResult.result.ToString();
        }
        else
        {
            _resultText = $"{request.result} ({request.responseCode})\n{request.downloadHandler.text}";
        }

        _isRequesting = false;
    }
}
