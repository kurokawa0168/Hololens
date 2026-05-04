using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QRScanner : MonoBehaviour
{
    public SeatManager seatManager;

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.CompareTag("QR"))
            {
                string seatId = hit.collider.name.Replace("Seat_", "");
                string status = seatManager.GetSeatStatus(seatId);

                Debug.Log("掃到：" + seatId + " 狀態：" + status);

                Renderer renderer = hit.collider.GetComponent<Renderer>();

                if (status == "Green") renderer.material.color = Color.green;
                else if (status == "Red") renderer.material.color = Color.red;
                else renderer.material.color = Color.yellow;
            }
        }
    }
}