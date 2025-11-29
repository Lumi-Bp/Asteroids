using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Asteroid asteroidPrefab;
    public TextMeshProUGUI score;

    public int asteroidCount = 0;

    private int level = 0;


    public int scores = 0;

    public void AddScore(int amount)
    {
        scores += amount;
        score.text = scores.ToString();
    }
    private void Update()
    {
        if (asteroidCount == 0)
        {
            level++;
            // 1=>4, 2=>6, 3=>8, 4=>10 ...
            int numAsteroids = 2 + (2 * level);
            for (int i = 0; i < numAsteroids; i++)
            {
                SpawnAsteroid();
            }
        }
    }

    private void SpawnAsteroid()
    {
        float minX = -9.2f;
        float minY = -5.2f;
        Vector2 pos = new(0,0);

        if (pos.x < minX) { pos.x = -minX; }
        else if (pos.x > -minX) { pos.x = minX; }

        if (pos.y < minY) { pos.y = -minY; }
        else if (pos.y > -minY) { pos.y = minY; }

        // Which edge.
        int edge = Random.Range(0, 4);
        if (edge == 0)
        {
            pos = new Vector2(minX, minY);
        }
        else if (edge == 1)
        {
            pos = new Vector2(-minX, minY);
        }
        else if (edge == 2)
        {
            pos = new Vector2(minX, -minY);
        }
        else if (edge == 3)
        {
            pos = new Vector2(-minX, -minY);
        }

        // Create the asteroid.
        Asteroid asteroid = Instantiate(asteroidPrefab, pos, Quaternion.identity);
        asteroid.gameManager = this;
    }

    public void GameOver()
    {
        StartCoroutine(Restart());
    }

    private IEnumerator Restart()
    {
        Debug.Log("Game Over");

        // Wait
        yield return new WaitForSeconds(2f);

        // Restart
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        yield return null;
    }
}
