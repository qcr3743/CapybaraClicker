using UnityEngine;
using UnityEngine.Networking;

public class RewardTableTest : MonoBehaviour
{
    private async void Start()
    {
        using UnityWebRequest request = UnityWebRequest.Get("http://127.0.0.1:8000/tables/attendance_reward");
        await request.SendWebRequest();
        
        string jsonText = request.downloadHandler.text;
        Debug.Log(jsonText);
        
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(jsonText);
        foreach (AttendanceRewardDTO reward in table.rewards)
        {
            Debug.Log("--------------------");
            Debug.Log($"{reward.type}: {reward.amount}");
        }
    }
}
