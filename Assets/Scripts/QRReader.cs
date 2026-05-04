using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ZXing;

public class QRReader : MonoBehaviour
{
    // 確保你在 Inspector 面板有把 CameraFeed 的物件拖進來
    public CameraFeed cameraFeed; 
    private BarcodeReader reader;

    void Start()
    {
        reader = new BarcodeReader();
    }

    void Update()
    {
        // 檢查 1：確保 cameraFeed 腳本實例本身不是空的
        if (cameraFeed == null)
        {
            Debug.LogError("QRReader 找不到 CameraFeed 腳本！請檢查 Inspector 是否已拖入物件。");
            return;
        }

        // 檢查 2：確保 WebCamTexture 已經被初始化且正在運行
        if (cameraFeed.cam == null || !cameraFeed.cam.isPlaying) 
        {
            return; 
        }

        // 檢查 3：確保寬度正常（避免寬度為 0 或 16 的暫態）
        if (cameraFeed.cam.width < 100) return;

        try
        {
            // 獲取像素資料
            var pixels = cameraFeed.cam.GetPixels32();
            var width = cameraFeed.cam.width;
            var height = cameraFeed.cam.height;

            var result = reader.Decode(pixels, width, height);

            if (result != null)
            {
                Debug.Log("<color=green>QR內容：</color>" + result.Text);
            }
        }
        catch (System.Exception ex)
        {
            // 捕捉特定錯誤但不中斷程式
            Debug.LogWarning("解碼過程異常: " + ex.Message);
        }
    }
}