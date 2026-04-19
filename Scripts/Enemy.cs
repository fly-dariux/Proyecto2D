using UnityEngine;

public class Enemy : Entity
{
    private bool playerDetected;

    protected override void Movement()
    {
        if (canMove && !playerDetected)
            rb.linearVelocity = new Vector2(facingDir * speed, rb.linearVelocity.y);
        else
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }
    

    protected override void Update()
    {
        base.Update();
        Attack();
    }

    protected override void Collisions()
    {
        base.Collisions();
        playerDetected = Physics2D.OverlapCircle(attackPoint.position, attackRadius, whatIstarget);
    }

    protected override void Attack()
    {
        if (playerDetected && canMove)
            anim.SetTrigger("attack");
    }

    protected override void Die()
    {
        base.Die(); 
        HUD.Instance.AddKillCount();
    }
}
    
