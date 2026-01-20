using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LifeController : MonoBehaviour
{
    [SerializeField] private int _hp;
    [SerializeField] private int _hpMax = 100;
    [SerializeField] private UnityEvent<int, int> _onChangeLife;
    [SerializeField] private UnityEvent _OnDefeated;
    // Start is called before the first frame update


    public int GetHp() => _hp;

    public void SetHp(int hp) => _hp = hp;

    public void TakeDamage(int damage)
    {
        if (_hp - damage < 0)
        {
            _hp = 0;
           
        }
        else
        {
            _hp -= damage;
            _onChangeLife.Invoke(_hp, _hpMax);
        }

        if( _hp == 0 )
        {
            _OnDefeated.Invoke();
        }


    }


}
