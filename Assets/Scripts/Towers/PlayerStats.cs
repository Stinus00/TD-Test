using UnityEngine;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    public int money = 0;
    public int lives = 20;

    private TextMeshProUGUI moneyText;
    private TextMeshProUGUI livesText;

    private void Start()
    {
        UpdateUI();
    }

    private void OnValidate()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        if(moneyText == null)
        {
            moneyText = GameObject.Find("Money Text").GetComponent<TextMeshProUGUI>();
        }
        if(livesText == null)
        {
            livesText = GameObject.Find("Lives Text").GetComponent<TextMeshProUGUI>();
        }

        if (moneyText != null)
            moneyText.text = "$ " + money.ToString();

        if (livesText != null)
            livesText.text = "<3 " + lives.ToString();
    }

    public void AddMoney(int amount)
    {
        money += amount;

        UpdateUI();
    }

    public void SpendMoney(int amount)
    {
        if(CanAfford(amount))
        {
            money -= amount;
        }

        UpdateUI();
    }

    public int GetMoney()
    {
        return money;
    }

    public int GetLives()
    {
        return lives;
    }

    public bool CanAfford(int amount)
    {
        return money >= amount;
    }

    public void LoseLives(int amount)
    {
        lives -= amount;
        if (lives <= 0)
        {
            // Game Over logic here
            Debug.Log("Game Over!");
        }

        UpdateUI();
    }

    public void AddLives(int amount)
    {
        lives += amount;

        UpdateUI();
    }

    public void ResetStats()
    {
        money = 0;
        lives = 20;

        UpdateUI();
    }

    public void SetStats(
        int money,
        int lives
    )
    {
        this.money = money;
        this.lives = lives;

        UpdateUI();
    }
}
