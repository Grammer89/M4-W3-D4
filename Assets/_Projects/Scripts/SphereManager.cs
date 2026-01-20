using UnityEngine;

public class SphereManager : MonoBehaviour
{
    [SerializeField] private int _damage;
    private const string _tagPlayer = "Player";
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(_tagPlayer))
        {
            LifeController lifePlayer = other.gameObject.GetComponent<LifeController>();
            if (lifePlayer != null)
            {
                lifePlayer.TakeDamage(_damage);
            }
        }
    }
}
