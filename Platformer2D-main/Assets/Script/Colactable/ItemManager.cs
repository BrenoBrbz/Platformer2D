using UnityEngine;

public class ItemManager : MonoBehaviour
{
    public static ItemManager Instance;

    public SOInt coins;
    public SOInt gems;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        ResetItems();
    }

    private void ResetItems()
    {
        coins.Set(0);
        gems.Set(0);
    }

    public void AddCoins(int amount = 1) => coins.Add(amount);

    public void AddGems(int amount = 1) => gems.Add(amount);
}