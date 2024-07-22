using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIHandler : MonoBehaviour
{
    [SerializeField] private GameObject defeat;

    public void SetVisibilityDefeat(bool value)
    {
        defeat.SetActive(value);
    }
}
