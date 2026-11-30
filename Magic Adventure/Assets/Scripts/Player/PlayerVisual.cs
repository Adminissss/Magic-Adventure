using UnityEngine;

public class PlayerVisual : MonoBehaviour
{

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private const string ATTACK = "Attack";
    private const string IS_RUNNING = "IsRunning";
    [SerializeField] private Sword sword;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        animator.SetBool(IS_RUNNING, Player.Instance.IsRunning());
        AdjustPlayerFacingDirection();

    }

    private void Start()
    {
        sword.OnPlayerSwing += Player_OnSwordSwing;
    }

    private void Player_OnSwordSwing(object sender, System.EventArgs e)
    {
        animator.SetTrigger(ATTACK);
    }

    private void AdjustPlayerFacingDirection()
    {
        Vector3 mousePos = GameInput.Instance.GetMousePosition();
        Vector3 playerPosition = Player.Instance.GetPlayerScreenPosition();

        if (mousePos.x < playerPosition.x)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

}
