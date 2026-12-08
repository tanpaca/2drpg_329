using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rb;

    [SerializeField]
    private InputAction MoveAction;

    [SerializeField]
    private Vector2 MoveValue;

    [SerializeField]
    private int MoveSpeed;
    public static Player instance;

    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);

        rb = GetComponent<Rigidbody2D>();
        MoveAction = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    private void Move()
    {
        MoveValue = MoveAction.ReadValue<Vector2>();
        rb.linearVelocity = MoveValue * MoveSpeed;

        ClampPosition();
    }

    private void ClampPosition()
    {
        Vector3 downLeft = MapManager.instance.Themap.localBounds.min;
        Vector3 upRight = MapManager.instance.Themap.localBounds.max;

        float clampX = Mathf.Clamp(transform.position.x, downLeft.x, upRight.x);
        float clampY = Mathf.Clamp(transform.position.y, downLeft.y, upRight.y);

        transform.position = new Vector3(clampX, clampY, 0f);
    }
}
