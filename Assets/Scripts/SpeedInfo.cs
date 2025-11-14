using TMPro;
using UnityEngine;

public class SpeedUI : MonoBehaviour
{
    public Rigidbody2D rb;
    public TextMeshProUGUI speedText;

    void Update()
    {
        if (rb == null || speedText == null) return;

        float speed = Mathf.Abs(rb.linearVelocity.x);
        speedText.text = "Speed: " + speed.ToString("F1");
    }
}
