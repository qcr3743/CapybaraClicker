using DG.Tweening;
using UnityEngine;

// 카피바라를 직접(수동) 클릭했을 때 카메라를 흔드는 피드백
public class CameraShakeFeedback : MonoBehaviour, IFeedback
{
    [Header("대상 (비우면 Main Camera)")]
    [SerializeField] private Transform _cameraTransform;

    [Header("흔들기 (DOShakePosition)")]
    [SerializeField] private float _shakeDuration = 0.15f;
    [SerializeField] private float _shakeStrength = 0.07f;
    [SerializeField] private int _shakeVibrato = 20;
    [SerializeField] private float _shakeRandomness = 90f;

    private Vector3 _originalPosition;

    private void Awake()
    {
        // 칸이 비어 있으면 Main Camera를 대상으로 쓴다
        if (_cameraTransform == null && Camera.main != null)
        {
            _cameraTransform = Camera.main.transform;
        }

        // 대상을 끝내 찾지 못하면 오류로 알린다
        if (_cameraTransform == null)
        {
            Debug.LogError($"{nameof(CameraShakeFeedback)}: Camera Transform이 비어 있고 Main Camera도 찾지 못했습니다.", this);
            return;
        }

        // 흔들기가 끝나면 돌아올 기준 위치를 저장한다
        _originalPosition = _cameraTransform.localPosition;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 오리의 자동 공격에는 흔들지 않는다
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 이전 흔들기를 끊고 기준 위치로 되돌린다
        _cameraTransform.DOKill();
        _cameraTransform.localPosition = _originalPosition;

        // 기준 위치에서 새로 흔든다 (2D 화면이라 z축은 흔들지 않는다)
        _cameraTransform.DOShakePosition(_shakeDuration, new Vector3(_shakeStrength, _shakeStrength, 0f), _shakeVibrato, _shakeRandomness, false, true);
    }
}
