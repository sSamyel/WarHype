using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UnitButton : MonoBehaviour
{
    [SerializeField] private GameObject _unitPrefab;
    [SerializeField] private Text _priceText;
    [SerializeField] private Barack _barack;

    private void Start()
    {
        _priceText.text = _unitPrefab.GetComponent<Building>().Price.ToString();
    }

    public void TryBuy()
    {
        int price = _unitPrefab.GetComponent<Building>().Price;

        if (FindObjectOfType<Resources>().Money >= price)
        {
            FindObjectOfType<Resources>().Money -= price;

            _barack.CreateUnit(_unitPrefab);
        }
        else
        {
            Debug.Log("Мало денег");
        }
    }
}
