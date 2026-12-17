using UnityEngine;

// Savunduğumuz kale. Düşman kalenin Trigger alanına girince can azalır.
public class PlayerBase : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<Enemy>().ReachBase();
        }
    }
}
