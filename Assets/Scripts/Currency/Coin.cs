using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1;
    public AudioClip pickupSound;
    public GameObject pickupEffect;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (CoinManager.instance != null)
            {
                CoinManager.instance.AddCoin(value);
            }

            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.AddCoinPoints();
            }

            if (pickupEffect != null)
                Instantiate(pickupEffect, transform.position, Quaternion.identity);

            if (pickupSound != null)
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);

            Destroy(gameObject);
        }
    }
}