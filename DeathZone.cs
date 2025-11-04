using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // optional: record high score
            var scoreManager = FindObjectOfType<GameScoreManager>();
            if (scoreManager != null)
                scoreManager.OnGameOver();

            // reload current scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
