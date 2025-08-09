using TMPro;
using UnityEngine;

public class Coin : MonoBehaviour
{
    //Variables
    public static int coins;

    //References
    [SerializeField] TextMeshProUGUI coinsText;

    void Start()
    {
        coins = 0;
        coinsText.text = ("Coins: 0").ToString();
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameObject.SetActive(false);
            coins += 1;
            coinsText.text = ("Coins: " + coins).ToString();
        }
    }

}
