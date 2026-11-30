using UnityEngine;

public class Attacks : MonoBehaviour
{
    public enum AttackType
    {
        Spit,
        Poop,
        Pee
    }
    public AttackType attackType;
    void Update()
    {
        if(gameObject.transform.position.x > 17 || gameObject.transform.position.y < -5)
        {
            Destroy(gameObject);
        }
        gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
         if(attackType == AttackType.Spit)
        {
            gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.right * 10f, ForceMode2D.Impulse);
        }
        else if (attackType == AttackType.Poop)
        {
            gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.down * 10f, ForceMode2D.Impulse);
        }
        else if (attackType == AttackType.Pee)
        {
            gameObject.GetComponent<Rigidbody2D>().AddForce(Vector2.down * 10f, ForceMode2D.Impulse);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("wall"))
        {
            Destroy(other.gameObject);
        }
    }
}
