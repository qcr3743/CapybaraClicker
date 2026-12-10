using UnityEngine;
using System.Collections;
using UnityEngine.Networking;
//http 서버가 제공하는 텍스트를 받아온다
public class TextRequest : MonoBehaviour
{
    [SerializeField] private string _url = "https://www.google.com/humans.txt";
    
    private void Start()
    {
        StartCoroutine(GetText());
    }
    
    private IEnumerator GetText()
    {
        // HTTP 웹서버는
        // 요청을 보내면
        // 응답을 주는 약속을 가지고있다
        
        // 1. 주소로 보낼 요청 객체를 만든다
        UnityWebRequest request = UnityWebRequest.Get(_url);
        
        // 2. 요청을 보낸다. 응답을 비동기로 기다린다
        yield return request.SendWebRequest();
        
        // 요청이 실패했다면 이유를 확인한다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"글자를 받지 못했습니다: {request.result}, {request.error}");
            yield break;
        }
        
        // 3. 받은 본문을 글자로 읽어 Console에 찍는다
        Debug.Log($"받은 글자: {request.downloadHandler.text}");
    }
}
