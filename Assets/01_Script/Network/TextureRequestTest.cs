using UnityEngine;
using System.Collections;
using UnityEngine.Networking;
using UnityEngine.UI;

public class TextureRequestTest : MonoBehaviour
{
    [SerializeField] private string _url = "https://www.google.com/images/branding/googlelogo/2x/googlelogo_color_272x92dp.png";

    [SerializeField] private RawImage _rawImage;
    
    private void Start()
    {
        StartCoroutine(GetTexture());
    }
    
    private IEnumerator GetTexture()
    {
        // HTTP 웹서버는
        // 요청을 보내면
        // 응답을 주는 약속을 가지고있다
        
        // 1. 주소로 보낼 요청 객체를 만든다
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(_url);
        
        // 2. 요청을 보낸다. 응답을 비동기로 기다린다
        yield return request.SendWebRequest();
        
        // 요청이 실패했다면 이유를 확인한다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"이미지를 받지 못했습니다: {request.result}, {request.error}");
            yield break;
        }
        
        // 3. 받은 본문을 텍스처로 꺼내 화면의 RawImage에 넣는다
        Texture2D texture = DownloadHandlerTexture.GetContent(request);
        _rawImage.texture = texture;

        // 4. RawImage 크기를 받은 이미지 크기에 맞춘다
        _rawImage.SetNativeSize();
        Debug.Log($"받은 이미지 크기: {texture.width} x {texture.height}");
    }
}
