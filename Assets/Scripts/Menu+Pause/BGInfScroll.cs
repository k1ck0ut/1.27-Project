using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    public float speed = 0.1f;

    [SerializeField]
    private Renderer bgRenderer;

    void Update()
    {
        Vector2 offset = new Vector2(speed * Time.deltaTime, 0);
        bgRenderer.material.mainTextureOffset += offset;
    }
}
