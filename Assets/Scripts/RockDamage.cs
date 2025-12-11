using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RockDamage : MonoBehaviour
{
    public float damage = 40f;

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.collider.CompareTag("Player"))
            return;

        PlayerHealth hp = collision.collider.GetComponent<PlayerHealth>();
        if (hp == null)
            return;

        hp.TakeDamage(damage);
    }
}