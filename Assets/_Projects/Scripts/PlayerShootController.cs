using UnityEngine;

public class PlayerShootController : MonoBehaviour
{
    [Header("Setting Gun")]

    [SerializeField] GameObject _prefabBullet;
    [SerializeField] private float _fireRate = 1f;
    [SerializeField] private float _speedBullet = 2f;
    private float _deltaFireRate;
    private Vector3 _positionMouse;
    Camera _cam;
    void Awake()
    {
        _cam = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && _deltaFireRate >= _fireRate)
        {
            Vector3 positionScreenMouse = Input.mousePosition;
            _positionMouse = _cam.ScreenToWorldPoint(positionScreenMouse);
            _positionMouse.y = gameObject.transform.position.y;


            Shot();

            _deltaFireRate = 0;
        }
    }

    private void FixedUpdate()
    {
        _deltaFireRate = _deltaFireRate + Time.deltaTime;
    }
    public void Shot()
    {
        GameObject bullet = Instantiate(_prefabBullet);
        bullet.transform.position = gameObject.transform.position;
        bullet.GetComponent<Bullet>().MoveBullet(_positionMouse.normalized, _speedBullet);

    }
}
