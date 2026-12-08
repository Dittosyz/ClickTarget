using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject targetPerfab;
    void Start()
    {
        SpawnTarget();
    }

    public void SpawnTarget()
    {
        float x = Random.Range(-7f, 7f);
        float y = Random.Range(-3f, 3f);

        Vector3 vitri = new Vector3(x,y, 0);

        Instantiate(targetPerfab, vitri, Quaternion.identity);
    }


}
