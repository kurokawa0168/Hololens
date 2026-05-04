using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFeed : MonoBehaviour
{
    public WebCamTexture cam;
    public Renderer targetRenderer;

    void Start()
    {
        cam = new WebCamTexture();
        targetRenderer.material.mainTexture = cam;
        cam.Play();
    }
}