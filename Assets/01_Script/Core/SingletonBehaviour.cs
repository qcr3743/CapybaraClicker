using UnityEngine;

// 씬에 하나만 있는 MonoBehaviour를 Instance로 꺼내 쓰게 하는 싱글톤 베이스 클래스
public abstract class SingletonBehaviour<T> : MonoBehaviour where T : SingletonBehaviour<T>
{
    private static T _instance;
    public static T Instance => _instance;

    protected virtual void Awake()
    {
        // 이미 다른 인스턴스가 있으면 자신을 제거한다
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        // 자신을 유일한 인스턴스로 등록한다
        _instance = (T)this;
    }
}
