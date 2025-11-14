using UnityEngine;

public class TimeStation : MonoBehaviour
{
    public float bonusTime = 10f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (Timer.instance != null)
            Timer.instance.AddTime(bonusTime);

        Destroy(gameObject);
    }
}
