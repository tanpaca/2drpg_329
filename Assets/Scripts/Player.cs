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

    [SerializeField]
    private Animator anim;

    [SerializeField]
    private bool canMove;
    public bool CanMove { get { return canMove; } set { canMove = value; } }

    private void Awake()
    {
        instance = this;
        canMove = true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DontDestroyOnLoad(gameObject);

        rb = GetComponent<Rigidbody2D>();
        MoveAction = InputSystem.actions.FindAction("Move");

        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    private void Move()
    {
        if (!canMove)
            return;

        MoveValue = MoveAction.ReadValue<Vector2>();
        rb.linearVelocity = MoveValue * MoveSpeed;

        anim.SetFloat("MoveX", MoveValue.x);
        anim.SetFloat("MoveY", MoveValue.y);

        if(MoveValue.x == -1f || MoveValue.x == 1f || MoveValue.y == -1f || MoveValue.y == 1f)
        {
            anim.SetFloat("LastMoveX", MoveValue.x);
            anim.SetFloat("LastMoveY", MoveValue.y);
        }    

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
