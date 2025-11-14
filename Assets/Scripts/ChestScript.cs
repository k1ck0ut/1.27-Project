using UnityEngine;
using UnityEngine.InputSystem;

public class Chest : MonoBehaviour
{
    public float interactRange = 2f;
    public GameObject coinPrefab;
    public int coinAmount = 5;
    public Transform spawnPoint;
    public float force = 3f;

    private bool isOpened;
    private Transform playerTransform;
    private InputSystem_Actions inputActions;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
        var playerGO = GameObject.FindGameObjectWithTag("Player");
        if (playerGO != null)
            playerTransform = playerGO.transform;
    }

    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.Player.Interact.performed += OnInteract;
    }

    private void OnDisable()
    {
        inputActions.Player.Interact.performed -= OnInteract;
        inputActions.Disable();
    }

    private void OnInteract(InputAction.CallbackContext ctx)
    {
        if (isOpened || playerTransform == null)
            return;

        float dist = Vector2.Distance(transform.position, playerTransform.position);
        if (dist <= interactRange)
        {
            isOpened = true;
            SpawnCoins();
        }
    }

    private void SpawnCoins()
    {
        for (int i = 0; i < coinAmount; i++)
        {
            Vector3 offset = new Vector3(
                Random.Range(-0.4f, 0.4f),
                Random.Range(0.2f, 1f),
                0
            );
            var coin = Instantiate(coinPrefab, spawnPoint.position + offset, Quaternion.identity);
            var rb = coin.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                Vector2 randomForce = new Vector2(
                    Random.Range(-1f, 1f),
                    Random.Range(1f, 2f)
                ) * force;
                rb.AddForce(randomForce, ForceMode2D.Impulse);
            }
        }
    }
}
