using UnityEngine;

public class Bomb : MonoBehaviour
{
    public GameObject explosionPrefab;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Destroy(gameObject, 5f); // óéÇøÇΩå„é©ìÆçÌèú
    }

    void OnCollisionEnter(Collision collision)
    {
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);

        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("gameover");
            FindObjectOfType<GameManager>().GameOver();
        }

        Destroy(gameObject);
    }
}
