using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState {
    Intro,
    Playing,
    Dead
}
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float gameStartTime;
    public int lives = 3;

    [Header("References")]
    public GameObject introUI;
    public GameObject enemySpawner;
    public GameObject foodSpawner;
    public GameObject goldenSpawner;
    public GameObject deadUI;
    public TMP_Text scoreText;
    public TMP_Text highScoreText;


    public Player player;

    public GameState gameState = GameState.Intro;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;        
    }

    private void Start()
    {
        if (player == null)
            player = GameObject.Find("Player").GetComponent<Player>();

        if (introUI == null || enemySpawner == null || foodSpawner == null || goldenSpawner == null || deadUI == null || scoreText == null)
        {
            introUI = GameObject.Find("IntroUI");
            deadUI = GameObject.Find("DeadUI");
            enemySpawner = GameObject.Find("Enemy Spawner");
            foodSpawner = GameObject.Find("Food Spawner");
            goldenSpawner = GameObject.Find("Gold Spawner");
            scoreText = GameObject.Find("Score").GetComponent<TMP_Text>();
            highScoreText = GameObject.Find("HighScore").GetComponent<TMP_Text>();
        }

        AllOff();
        introUI.SetActive(true);
    }

    private void Update()
    {
        if (gameState == GameState.Playing)
        {
            scoreText.text = $"Score: {Mathf.FloorToInt(CalculateScore())}";
        } 
        else if (gameState == GameState.Dead)
        {
            highScoreText.text = $"High Score: {Mathf.FloorToInt(GetHighScore())}";
        }

        if (gameState == GameState.Intro && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
        {
            gameState = GameState.Playing;
            AllOn();
            introUI.SetActive(false);
            deadUI.SetActive(false);

            gameStartTime = Time.time;
        }

        if (gameState == GameState.Playing && lives == 0)
        {
            player.KillPlayer();
            AllOff();
            deadUI.SetActive(true);
            gameState = GameState.Dead;
            SaveHighScore();
        }

        if (gameState == GameState.Dead && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButton(0)))
        {
            SceneManager.LoadScene("Main");
        }
    }

    public void AllOff()
    {
        introUI.SetActive(false);
        enemySpawner.SetActive(false);
        foodSpawner.SetActive(false);
        goldenSpawner.SetActive(false);
        deadUI.SetActive(false);
    }

    public void AllOn()
    {
        introUI.SetActive(true);
        enemySpawner.SetActive(true);
        foodSpawner.SetActive(true);
        goldenSpawner.SetActive(true);
        deadUI.SetActive(true);
    }

    public float CalculateGameSpeed()
    {
        if (gameState != GameState.Playing)
            return 3f;

        float speed = 3f + (0.5f * Mathf.Floor(CalculateScore() / 10f));
        
        return Mathf.Min(speed, 20f);
    }

    private float CalculateScore()
    {
        return Time.time - gameStartTime;
    }

    private void SaveHighScore()
    {
        int score = Mathf.FloorToInt(CalculateScore());
        int currentHighScore = PlayerPrefs.GetInt("highScore");

        if (score > currentHighScore)
        {
            PlayerPrefs.SetInt("highScore", score);
            PlayerPrefs.Save();
        }
    }

    int GetHighScore()
    {
        return PlayerPrefs.GetInt("highScore");
    }
}
