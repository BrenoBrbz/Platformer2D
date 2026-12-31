using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D myRigidbody;
    private Animator animator;

    [Header("Configuração")]
    public SOPlayerSetup setup;

    private Vector3 originalScale;
    private bool hasJumped = false;

    [Header("Vida")]
    public HealthBase healthBase;
    public float timeToDestroy = 1f;
    public string triggerDeath = "Death";

    private void Awake()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        healthBase = GetComponent<HealthBase>();

        if (healthBase != null)
            healthBase.OnKill += OnPlayerKill;
    }

    private void Start()
    {
        originalScale = transform.localScale;
        myRigidbody.gravityScale = setup.gravityScale;
    }

    private void Update()
    {
        Walk();
        Jump();
    }

    private void Walk()
    {
        float move = 0f;

        if (Input.GetKey(KeyCode.A))
        {
            move = -setup.speed;
            Flip(-1f);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            move = setup.speed;
            Flip(1f);
        }

        // Aplica movimento horizontal
        myRigidbody.linearVelocity = new Vector2(move, myRigidbody.linearVelocity.y);

        // Animação de andar
        if (animator != null && !hasJumped)
            animator.SetBool("isWalking", move != 0);
    }

    private void Flip(float direction)
    {
        transform.localScale = new Vector3(
            Mathf.Abs(originalScale.x) * direction,
            transform.localScale.y,
            transform.localScale.z
        );
    }

    private void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !hasJumped)
        {
            myRigidbody.linearVelocity = new Vector2(myRigidbody.linearVelocity.x, setup.forceJump);
            hasJumped = true;

            if (animator != null)
            {
                animator.SetBool("isWalking", false);
                animator.SetBool("isJumping", true);
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!hasJumped || myRigidbody.linearVelocity.y > 0.01f) return;

        // Só conta como chão se o contato vier de baixo
        if (collision.GetContact(0).normal.y > 0.5f)
        {
            hasJumped = false;

            if (animator != null)
                animator.SetBool("isJumping", false);
        }
    }

    private void OnPlayerKill()
    {
        healthBase.OnKill -= OnPlayerKill;

        if (animator != null)
            animator.SetTrigger(triggerDeath);

        Destroy(gameObject, timeToDestroy);
    }

    private void OnDestroy()
    {
        if (healthBase != null)
            healthBase.OnKill -= OnPlayerKill;
    }
}