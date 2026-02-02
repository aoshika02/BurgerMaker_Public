using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OutChacker : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Hit: {other.name}, Tag:{other.tag}, Layer:{LayerMask.LayerToName(other.gameObject.layer)}");
        if (other.gameObject.CompareTag("Food"))
        {
            Debug.Log("Out Chack!");
            GameManager.Instance.GameEnd();
        }
    }
}
