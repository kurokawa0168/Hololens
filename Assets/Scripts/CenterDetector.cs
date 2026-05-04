using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CenterDetector : MonoBehaviour
{
    public float detectDistance = 3f;

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, detectDistance))
        {
            if (hit.collider.CompareTag("Detectable"))
            {
                Debug.Log("偵測到：" + hit.collider.name);
            }
        }
    }
}