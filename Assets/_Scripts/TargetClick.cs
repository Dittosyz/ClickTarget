using UnityEngine;

public class TargetClick : MonoBehaviour
{
    void OnMouseDown()
    {
        Debug.Log("da click trung muc tieu");

        GameManager manager = FindFirstObjectByType<GameManager>();

        manager.SpawnTarget();

        Destroy(gameObject);
    }
}
