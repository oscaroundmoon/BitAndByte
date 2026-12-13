using UnityEngine;

// Anima sin usar Animator: arrastra los 6 sprites de cada fila a su lista.
[RequireComponent(typeof(SpriteRenderer), typeof(PlayerController2D))]
public class SimpleSpriteAnimator : MonoBehaviour
{
    public Sprite[] idle, run, jump, action, hurt;
    public float idleFps = 7f, runFps = 12f, actionFps = 9f, hurtFps = 9f;
    public LayerMask pushMask;   // solo Byte: capa Crate (usa "action" para empujar)

    SpriteRenderer sprite;
    PlayerController2D player;
    float actionUntil;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        player = GetComponent<PlayerController2D>();
    }

    void Update()
    {
        if (player.ActionPressed && player.canUseNodes) actionUntil = Time.time + 6f / actionFps;

        bool pushing = player.canPush && player.MoveInput != 0f &&
                       Physics2D.Raycast(transform.position + Vector3.up * 0.5f,
                                         Vector2.right * player.Facing, 2.2f, pushMask).collider != null;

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
