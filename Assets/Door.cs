using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    //Variables
    int coinsRequired = 5;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (Coin.coins >= coinsRequired)
        {
            if (collision.CompareTag("Player"))
            {
                SceneManager.LoadScene("ENDMENU");
            }
        }
        else
        {
            Debug.Log("need more coins");
        }
        
    }
}
