using UnityEngine;

public class WaterDrop : MonoBehaviour
{
    void OnCollisionEnter2D()
    {
        Destroy(gameObject);
    }
}
