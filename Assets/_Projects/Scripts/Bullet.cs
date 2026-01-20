using UnityEngine;


public class Bullet : MonoBehaviour
{
    [SerializeField] private float _damage;
    [SerializeField] Rigidbody _rb;

    // Start is called before the first frame update
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    public void MoveBullet(Vector3 direction, float speed)
    {
        _rb.velocity = direction * speed;
    }
}