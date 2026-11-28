using UnityEngine;
using UnityEngine.SceneManagement;

public class HQHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public GameObject gameOverText;
    public GameObject winText;

    private bool gameEnded = false;

    void Start()
    {
        currentHealth = maxHealth;

        if (gameOverText != null)
            gameOverText.SetActive(false);

        if (winText != null)
            winText.SetActive(false);
    }

    void Update()
    {
        if (!gameEnded)
            return;

        if (Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    public void TakeDamage(int damage)
    {
        if (gameEnded)
            return;

        currentHealth -= damage;

        Debug.Log("HQ Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            LoseGame();
        }
    }

    public void WinGame()
    {
        gameEnded = true;

    gameOverText.SetActive(true);

    WaveSpawner spawner = FindObjectOfType<WaveSpawner>();

    if (spawner != null)
    {
        spawner.StopAllCoroutines();
        spawner.enabled = false;
    }

    EnemyMovement[] enemies =
        FindObjectsByType<EnemyMovement>(FindObjectsSortMode.None);

    foreach (EnemyMovement enemy in enemies)
    {
        enemy.enabled = false;
    }

    Debug.Log("Win Screen");
    }

    void LoseGame()
{
    gameEnded = true;

    gameOverText.SetActive(true);

    WaveSpawner spawner = FindObjectOfType<WaveSpawner>();

    if (spawner != null)
    {
        spawner.StopAllCoroutines();
        spawner.enabled = false;
    }

    EnemyMovement[] enemies =
        FindObjectsByType<EnemyMovement>(FindObjectsSortMode.None);

    foreach (EnemyMovement enemy in enemies)
    {
        enemy.enabled = false;
    }

    Debug.Log("Game Over");
}
}