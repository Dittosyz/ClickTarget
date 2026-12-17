
using UnityEngine;

public class TargetClick : MonoBehaviour
{
    void OnMouseDown()
    {
        GameManager manager = FindAnyObjectByType<GameManager>();
        manager.AddScore();
        Destroy(gameObject);
    }
}
