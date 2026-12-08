
using UnityEngine;

public class Coin : MonoBehaviour
{
    public enum CoinType
    {
        Normal,
        Ruby
    }

    [Header("Coin Type")]
    public CoinType coinType;

    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            int coinValue = coinType == CoinType.Ruby ? 2 : 1;

            GameManager.Singleton.AddCoins(coinValue);

            Destroy(gameObject);
        }
    }
}

