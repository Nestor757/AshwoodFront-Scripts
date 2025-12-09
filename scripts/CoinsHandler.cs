using UnityEngine;

public class CoinsHandler : MonoBehaviour
{
    [SerializeField] private float coins;

    public void AddCoins(float coinsCount)
    {
        coins += coinsCount;
    }

    public void SpendCoins(float coinsCount)
    {
        coins -= coinsCount;
    }

    public float GetCoins()
    {
        return coins;
    }
}
