using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class APIManager : MonoBehaviour
{
    // Giả sử API nằm ở địa chỉ này (bạn hỏi backend để thay đường link thật)
    private string saveUrl = "";

    public void SaveGame(int currentGold, int heroLevel, int weaponLevel, int currentStage)
    {
        // 1. Đóng gói dữ liệu
        PlayerSaveData dataToSave = new PlayerSaveData
        {
            gold = currentGold,
            hero_level = heroLevel,
            weapon_level = weaponLevel,
            stage = currentStage
        };

        // 2. Chuyển thành chuỗi JSON
        string json = JsonUtility.ToJson(dataToSave);

        // 3. Gọi tiến trình gửi đi
        StartCoroutine(SendSaveRequest(json));
    }

    private IEnumerator SendSaveRequest(string jsonData)
    {
        // Tạo request POST
        UnityWebRequest request = new UnityWebRequest(saveUrl, "POST");
        
        // Đính kèm dữ liệu JSON vào thân (body) của request
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        
        // Định nghĩa loại dữ liệu gửi đi là JSON
        request.SetRequestHeader("Content-Type", "application/json");

        // Chờ dữ liệu bay tới Server Lab1_BackEnd và đợi phản hồi
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Lưu thành công! Backend trả lời: " + request.downloadHandler.text);
            // Tại đây bạn có thể hiển thị một icon "Đã lưu" nhỏ trên góc màn hình UI
        }
        else
        {
            Debug.LogError("Lỗi lưu game: " + request.error);
        }
    }
}