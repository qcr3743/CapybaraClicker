using UnityEngine;

//일정 간격마다 카피바라를 자동으로 때린다
public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;

    private Capybara _capybara;
    private float _elapsed;

    private void Awake()
    {
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        HandleAutoHit();
    }

    private void HandleAutoHit()
    {
        //카피바라가 없으면 때리지 않는다
        if (_capybara == null)
        {
            return;
        }

        //경과 시간을 쌓고 간격이 차지 않았으면 기다린다
        _elapsed += Time.deltaTime;

        if (_elapsed < _interval)
        {
            return;
        }

        //경과 시간을 초기화하고 카피바라를 때린다
        _elapsed = 0f;
        _capybara.Hit(UpgradeManager.Instance.AutoPower, _capybara.transform.position, ClickType.Auto);
    }
}

