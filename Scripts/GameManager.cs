using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Character
    public Character selectedCharacter;

    // Coins
    [HideInInspector] public TMP_Text coinText;
    public int coins;

    // Coin limit
    [SerializeField] private int coinLimit = 20;

    // Scenes
    [SerializeField] private string endGameScene = "EndGameScene";

    // Singleton
    public static GameManager Singleton;

    private bool gameEnded = false;

    private void Awake()
    {
        if (Singleton != null && Singleton != this)
        {
            Destroy(gameObject);
            return;
        }

        Singleton = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        coins = 0;
        gameEnded = false;

        UpdateCoinText();
    }

    private void Update()
    {
        // Check if the player has reached 20 coins
        if (!gameEnded && coins >= coinLimit)
        {
            EndGame();
        }
    }

    public void AddCoins(int amount)
    {
        if (gameEnded)
            return;

        coins += amount;

        if (coins > coinLimit)
        {
            coins = coinLimit;
        }

        UpdateCoinText();

        if (coins >= coinLimit)
        {
            EndGame();
        }
    }

    public void UpdateCoinText()
    {
        if (coinText != null)
        {
            coinText.text = "COINS: " + coins;
        }
    }

    private void EndGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        // Unlock cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Reset coins
        coins = 0;

        // Clear old coin UI reference
        coinText = null;

        // Go to the end game scene
        SceneManager.LoadScene(endGameScene);
    }

    public void ResetCoins()
    {
        coins = 0;
        gameEnded = false;

        UpdateCoinText();
    }
}