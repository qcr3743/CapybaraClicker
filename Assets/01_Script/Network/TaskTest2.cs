using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public class TaskTest2 : MonoBehaviour
{
    private void Start()
    {
        //Debug.Log("1. 주문 받기");
        //Debug.Log("3. 다음 손님 받기");
        Debug.Log("어서오고");
    }
    
    private async void Update()
    {
        Cube.Rotate(new Vector3(0, 0, 90f * Time.deltaTime));
        if (Pointer.current.press.wasReleasedThisFrame)
        {
            // Task: 현재 해야 할 작업(함수)을 나타내는 클래스
            // Task - 반환값이 없는 작업
            // Task<T> - T를 반환하는 작업
            // Task<long> task1 = new Task<long>(MakeCoffee);
            // task1.Start(); // 실행을 비동기로 실행 -? 미래에 완료될 내용

            // 태스크 실행 방식 2
            // 태스크의 장점은 비동기 함수를 동기 함수처럼 쓸 수 있다
            long result = await Task.Run(MakeCoffee);
            Debug.Log("-----------------");
            Debug.Log(result);
            
            
            // Task의 장점
            // - 비동기를 동기처럼 실행할 수 있음 
            // - 결과값 반환 가능
            // - 단점
            // - Task 실행 내부에서 MonoBehaviour를 건들면 안됨
            // - 이유: MonoBehaviour는 유니티의 메인 쓰레드에서 실행되는
            // - 이벤트 루프 내에서만 안전하게 조작 되도록 설계됨
        }
    }

    private long MakeCoffee()
    {
        long sum = 0;

        for (long i = 0; i < 1000; i++)
        {
            sum += i;
        }
        Debug.Log("2. 커피가 완성돼었습니다");

        return sum;
    }
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    public Transform Cube;
}
