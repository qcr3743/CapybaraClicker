using UnityEngine;
using UnityEngine.Networking;

public class RewardTableTest : MonoBehaviour
{
    private async void Start()
    {
        ServerResponse response = await ServerApi.GetAsync("/tables/attendance_reward");
        
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(response.Body);
        
         foreach (AttendanceRewardDTO reward in table.rewards)
        {
            Debug.Log("--------------------");
            Debug.Log($"{reward.type}: {reward.amount}");
        }
    }
}
