using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
    protected Animator anim;
    protected Rigidbody2D rb;
    protected SpriteRenderer sr;
    protected Collider2D col;

    [Header("Stats")]
    [SerializeField] protected float speed = 5f;
    [SerializeField] public float jumpForce = 10f;
    [SerializeField] public int maxHealth = 3;
    [SerializeField] public int currentHealth;

    [Header("Collision & Visuals")]
    [SerializeField] private float groundCheckDistance;
    [SerializeField] LayerMask touchesGround;
    [SerializeField] private Material DamageMat;
    [SerializeField] private float damageFeedbackDuration = 0.2f;

    protected int facingDir = 1;
    protected bool MirarDerecha = true;
    private bool isGrounded;
    protected bool canMove = true;
    private bool canJump = true;

    [Header("Attack Details")]
    [SerializeField] protected float attackRadius;
    [SerializeField] protected Transform attackPoint;
    [SerializeField] protected LayerMask whatIstarget;

    protected virtual void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        currentHealth = maxHealth;
    }

    protected virtual void Update()
    {
        Movement();
        DarselaVuelta();
        Collisions();
        MoveAnimations();
    }
    public void CanMoveJump(bool enable)
    {
        canMove = enable;
        canJump = enable;
    }

    public virtual void TakeDamage()
    {
        currentHealth--;
        StartCoroutine(DamageFeedbackCo());
        if (currentHealth <= 0) Die();
    }

    private IEnumerator DamageFeedbackCo()
    {
        Material originalMat = sr.material;
        sr.material = DamageMat;
        yield return new WaitForSeconds(damageFeedbackDuration);
        sr.material = originalMat;
    }

    protected virtual void Die()
    {
        anim.enabled = false;
        col.enabled = false;
        rb.gravityScale = 12;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 15);
    }

    protected virtual void Movement()
    {
        if (canMove)
            rb.linearVelocity = new Vector2(Input.GetAxis("Horizontal") * speed, rb.linearVelocity.y);
        else
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        if (Input.GetButtonDown("Jump") && isGrounded && canJump)
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        if (Input.GetKeyDown(KeyCode.Mouse0) && isGrounded)
            Attack();
    }

    protected virtual void Attack()
    {
        if (isGrounded)
        {
            anim.SetTrigger("attack");
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    public void damageTargets()
    {
        Collider2D[] targets = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatIstarget);
        foreach (Collider2D target in targets)
        {
            Entity entity = target.GetComponent<Entity>();
            if (entity != null) entity.TakeDamage();
        }
    }

    protected void MoveAnimations()
    {
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
        anim.SetFloat("xVelocity", Mathf.Abs(rb.linearVelocity.x));
        anim.SetBool("isGrounded", isGrounded);
    }

    protected virtual void DarselaVuelta()
    {
        if (rb.linearVelocity.x > 0 && !MirarDerecha) Vuelta();
        else if (rb.linearVelocity.x < 0 && MirarDerecha) Vuelta();
    }

    public void Vuelta()
    {
        transform.Rotate(0, 180, 0);
        MirarDerecha = !MirarDerecha;
        facingDir *= -1;
    }

    protected virtual void Collisions()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, touchesGround);
    }
}