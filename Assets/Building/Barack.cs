using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Barack : Building
{
    [SerializeField] private Transform _spawn;

    public void CreateUnit(GameObject unitPrefab)
    {
        GameObject newUnit = Instantiate(unitPrefab, _spawn.position, Quaternion.identity);
        Vector3 position = _spawn.position + new Vector3(Random.Range(-2f,2f), 0f, Random.Range(-2f, 2f));
        newUnit.GetComponent<Building>().WhenClickOnGround(position);
    }
}
