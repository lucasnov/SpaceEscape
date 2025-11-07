using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public GameObject asteroidPrefab;
    public float spawnInterval = 0.6f;
    public float minX = -7f;   // Ajuste conforme o tamanho da sua cena
    public float maxX = 7f;
    public float spawnY = 5.25f;  // Posição no topo da tela

    void Start()
    {
        InvokeRepeating("SpawnAsteroid", 1f, spawnInterval);
    }

    void SpawnAsteroid()
    {
        float randomX = Random.Range(minX, maxX);
        Vector2 spawnPosition = new Vector2(randomX, spawnY);
        GameObject asteroid = Instantiate(asteroidPrefab, spawnPosition, Quaternion.identity);

        // Velocidade horizontal e vertical aleatória
        float minHorizontalSpeed = -2f;
        float maxHorizontalSpeed = 2f;
        float horizontalSpeed = Random.Range(minHorizontalSpeed, maxHorizontalSpeed);

        float minVerticalSpeed = -8f; // negativo, pois para baixo
        float maxVerticalSpeed = -2f;
        float verticalSpeed = Random.Range(minVerticalSpeed, maxVerticalSpeed);

        Rigidbody2D rb = asteroid.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(horizontalSpeed, verticalSpeed);
        }
    }

}
