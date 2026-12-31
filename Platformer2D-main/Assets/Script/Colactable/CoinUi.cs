using UnityEngine;
using TMPro;

public class CoinUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private SOInt counter;

    private void OnEnable()
    {
        counter.OnChanged += UpdateCoinText;
        UpdateCoinText(counter.value);
    }

    private void OnDisable()
    {
        counter.OnChanged -= UpdateCoinText;
    }

    private void UpdateCoinText(int amount)
    {
        coinText.text = amount.ToString();
    }
}