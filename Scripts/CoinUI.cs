
using UnityEngine;
using TMPro;

public class CoinUI : MonoBehaviour
{
    public TMP_Text coinText;

    private int previousCoins = -1;

    private void Update()
    {
        if (GameManager.Singleton == null || coinText == null)
            return;

        int currentCoins = GameManager.Singleton.coins;

        if (currentCoins != previousCoins)
        {
            coinText.text = "COINS: " + currentCoins;
            previousCoins = currentCoins;
        }
    }
}
