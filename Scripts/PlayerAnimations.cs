using UnityEngine;

public class EntityAnimations : MonoBehaviour
{
    private Entity entity;
    
    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }

    private void cantMoveJump()
    {
        entity.CanMoveJump(false);
    }

    private void canMoveJump()
    {
        entity.CanMoveJump(true); 
    }

    private void StartAttack()
    {
    }

    public void damageEnemies()
    {
        entity.damageTargets();
    }
}