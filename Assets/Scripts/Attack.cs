using UnityEngine;
using UnityEngine.InputSystem;

public class Attack : MonoBehaviour
{
    public Vector3 Offset1;
    public Vector3 Offset2;
    public GameObject Spit;
    public GameObject Poop;
    public GameObject Pee;
    public bool Peeing;

    void Update()
    {
        if(Keyboard.current.eKey.wasPressedThisFrame)
        {
            var SpitClone = Instantiate(Spit, transform.position + Offset1, Quaternion.identity);
            SpitClone.AddComponent<Rigidbody2D>();
            SpitClone.AddComponent<Attacks>();
            SpitClone.GetComponent<Attacks>().attackType = Attacks.AttackType.Spit;
            if(gameObject.GetComponentInChildren<SpriteRenderer>().color == Color.black)
            {
                SpitClone.GetComponent<SpriteRenderer>().color = Color.black;
            }
        }
        else if(Keyboard.current.shiftKey.wasPressedThisFrame)
        {
            var PoopClone = Instantiate(Poop, transform.position + Offset1, Quaternion.identity);
            PoopClone.AddComponent<Rigidbody2D>();
            PoopClone.AddComponent<Attacks>();
            PoopClone.GetComponent<Attacks>().attackType = Attacks.AttackType.Poop;
            if(gameObject.GetComponentInChildren<SpriteRenderer>().color == Color.black)
            {
                PoopClone.GetComponent<SpriteRenderer>().color = Color.black;
            }
        }
        else if (Peeing)
        {
            var PeeClone = Instantiate(Pee, transform.position + Offset2, Quaternion.identity);
            PeeClone.AddComponent<Rigidbody2D>();
            PeeClone.AddComponent<Attacks>();
            PeeClone.GetComponent<Attacks>().attackType = Attacks.AttackType.Pee;
            if(gameObject.GetComponentInChildren<SpriteRenderer>().color == Color.black)
            {
                PeeClone.GetComponent<SpriteRenderer>().color = Color.black;
            }
            Peeing = false;
        }
        else if(Keyboard.current.qKey.isPressed)
        {
            Peeing = true;
        }
        else if(Keyboard.current.qKey.wasReleasedThisFrame)
        {
            Peeing = false;
        }
    }
}
