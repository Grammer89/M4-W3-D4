using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_LifeBarController : MonoBehaviour
{
    [SerializeField] Image _lifebarImage;


    public void ChangeLifeBar(int hp, int _maxHp)
    {
        _lifebarImage.fillAmount = (float)hp / _maxHp;
       


    }


}
