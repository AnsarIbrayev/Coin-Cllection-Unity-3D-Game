using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    // Измени эту строку в CameraFollow.cs:
    public Vector3 offset = new Vector3(0, 1.5f, -4f);

    void LateUpdate()
    {
        if (target != null)
        {
            transform.position = target.position + offset;
            transform.LookAt(target.position + Vector3.up * 1.5f); // Добавь это
        }
    }
}