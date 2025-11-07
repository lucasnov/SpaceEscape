using UnityEngine;

public class DestroiAsteroide : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Coletavel"))
        {
            Destroy(other.gameObject);
        }
    }
}
