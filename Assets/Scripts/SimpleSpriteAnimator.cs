using UnityEngine;

// Si el personaje tiene Animator (Animaciones/BitAnimator o ByteAnimator) solo le manda los parámetros;
// si no, anima por código con las listas de sprites (respaldo).
[RequireComponent(typeof(SpriteRenderer), typeof(PlayerController2D))]
public class SimpleSpriteAnimator : MonoBehaviour
{
    public Sprite[] idle, run, jump, action, hurt;
    public float idleFps = 7f, runFps = 12f, actionFps = 9f, hurtFps = 9f;
    public LayerMask pushMask;   // solo Byte: capa Crate (usa "action" para empujar)

    SpriteRenderer sprite;
    PlayerController2D player;
    Animator animator;
    bool usaAnimator;
    float actionUntil;

    static readonly int pSpeed = Animator.StringToHash("Speed");
    static readonly int pVelY = Animator.StringToHash("VelY");
    static readonly int pGrounded = Animator.StringToHash("Grounded");
    static readonly int pHurt = Animator.StringToHash("Hurt");
    static readonly int pAction = Animator.StringToHash("Action");

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        player = GetComponent<PlayerController2D>();
        animator = GetComponent<Animator>();
        usaAnimator = animator != null && animator.runtimeAnimatorController != null;
    }

    void Update()
    {
        if (player.ActionPressed && player.canUseNodes) actionUntil = Time.time + 6f / actionFps;

        bool pushing = player.canPush && player.MoveInput != 0f &&
                       Physics2D.Raycast(transform.position + Vector3.up * 0.5f,
                                         Vector2.right * player.Facing, 2.2f, pushMask).collider != null;

        if (usaAnimator)
        {
            animator.SetFloat(pSpeed, Mathf.Abs(player.MoveInput));
            animator.SetFloat(pVelY, player.VerticalSpeed);
            animator.SetBool(pGrounded, player.Grounded);
            animator.SetBool(pHurt, player.IsHurt);
            animator.SetBool(pAction, pushing || Time.time < actionUntil);
            return;
        }

        if (player.IsHurt) Play(hurt, hurtFps);
        else if (!player.Grounded) ShowJumpFrame();
        else if (pushing || Time.time < actionUntil) Play(action, actionFps);
        else if (player.MoveInput != 0f) Play(run, runFps);
        else Play(idle, idleFps);
    }

    void Play(Sprite[] frames, float fps)
    {
        if (frames == null || frames.Length == 0) return;
        sprite.sprite = frames[(int)(Time.time * fps) % frames.Length];
    }

    void ShowJumpFrame()
    {
        if (jump == null || jump.Length < 5) return;
        float vy = player.VerticalSpeed;
        int i = vy > 4f ? 1 : vy > 1f ? 2 : vy > -3f ? 3 : 4;
        sprite.sprite = jump[i];
    }
}
