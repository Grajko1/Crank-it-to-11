using System.Runtime.InteropServices;
using UnityEngine;

public class JumpPad : MonoBehaviour 
{
    public float jumpForce;
    public Vector3 direction;

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.TryGetComponent(out Rigidbody rb))
        {
            FindAnyObjectByType<AudioManager>().PlaySfx("Jump Pad");
            rb.AddForce(direction * jumpForce);
        }
    }
}