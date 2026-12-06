using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class TeleportZone : MonoBehaviour
{
    public Transform teleportPoint;

    void OnTriggerEnter(Collider other)
    {
        //Меняет позицию игрока на позицию другого телепорта
        other.transform.position = teleportPoint.position;
    }
}