using UnityEngine;

public class ObjectToProtect : Entity
{
    [SerializeField] private Transform player;
    protected override void Update()
    {
        DarselaVuelta();
    }

    protected override void DarselaVuelta()
    {
        if (player.transform.position.x > transform.position.x && MirarDerecha == false)
            Vuelta();
        else if (player.transform.position.x < transform.position.x && MirarDerecha == true) 
            Vuelta();
    }

    protected override void Die()
    {
        base.Die();
        HUD.Instance.GameOver();
    }
}
