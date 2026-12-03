using DG.Tweening;
using Lean.Pool;
using TMPro;
using UnityEngine;

// 맞은 자리에 대미지 숫자를 띄워 튀어나오고 떠오르며 흐려진 뒤 풀로 돌아가게 하는 클래스
public class DamageFloater : MonoBehaviour, IPoolable
{
    [Header("글자")]
    [SerializeField] private TextMeshPro _damageText;

    [Header("색과 크기")]
    [SerializeField] private Color _manualColor = Color.white;
    [SerializeField] private float _manualScale = 1f;
    [SerializeField] private Color _autoColor = new Color(0.53f, 0.81f, 0.98f);
    [SerializeField] private float _autoScale = 0.85f;

    [Header("튀어나오기")]
    [SerializeField] private float _popStartScale = 0.3f;
    [SerializeField] private float _popDuration = 0.2f;

    [Header("떠오르기")]
    [SerializeField] private float _riseHeight = 1f;
    [SerializeField] private float _riseDuration = 0.8f;

    [Header("흐려지기")]
    [SerializeField] private float _fadeDelay = 0.4f;
    [SerializeField] private float _fadeDuration = 0.4f;

    private Sequence _sequence;

    private void Awake()
    {
        // 글자 칸이 비어 있으면 오류로 알린다
        if (_damageText == null)
        {
            Debug.LogError($"{nameof(DamageFloater)}: Damage Text가 비어 있습니다.", this);
        }
    }

    public void Show(ClickInfo clickInfo)
    {
        // 손 클릭과 오리 공격에 따라 색과 크기를 고른다
        bool isManual = clickInfo.ClickType == ClickType.Manual;
        Color color = isManual ? _manualColor : _autoColor;
        float targetScale = isManual ? _manualScale : _autoScale;

        // 맞은 자리에 대미지 글자를 놓는다
        transform.position = clickInfo.HitPosition;
        transform.localScale = Vector3.one * (targetScale * _popStartScale);
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();
        _damageText.color = color;

        // 튀어나오기, 떠오르기, 흐려지기를 한 Sequence로 묶고 끝나면 풀로 돌려보낸다
        _sequence?.Kill();
        _sequence = DOTween.Sequence();
        _sequence.Insert(0f, transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));
        _sequence.Insert(0f, transform.DOMoveY(transform.position.y + _riseHeight, _riseDuration));
        _sequence.Insert(_fadeDelay, DOTween.To(() => _damageText.alpha, alpha => _damageText.alpha = alpha, 0f, _fadeDuration));
        _sequence.OnComplete(() => LeanPool.Despawn(this));
    }

    public void OnSpawn()
    {
        // 다시 꺼낼 때 초기화는 Show에서 위치·크기·글자·색을 모두 다시 정하므로 할 일이 없다
    }

    public void OnDespawn()
    {
        // 풀로 돌아갈 때 남은 Tween을 끊는다
        _sequence?.Kill();
        _sequence = null;
    }

    private void OnDestroy()
    {
        // 먼저 사라지면 남은 Tween을 끊는다
        _sequence?.Kill();
    }
}
