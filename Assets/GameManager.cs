using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    //Variables
    int coins;

    //References
    [SerializeField] TextMeshProUGUI coinsText;

    public void AddCoins()
    {
        coins += 1;
        coinsText.text = ("Coins: " +  coins).ToString();
    }
}
