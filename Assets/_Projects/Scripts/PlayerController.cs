using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Player Setting")]
    [SerializeField] private float _speed = 5f;



    private Rigidbody _rb;
    private Vector3 _direction;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        _direction.x = Input.GetAxis("Horizontal");
        _direction.z = Input.GetAxis("Vertical");


    }

    public Vector3 GetDirection() => _direction;

    private void FixedUpdate()
    {
        _rb.MovePosition(_rb.position + _direction.normalized * _speed * Time.deltaTime);

    }
}
