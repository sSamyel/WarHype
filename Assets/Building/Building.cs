using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Building : SelectableObject
{
    public int Price;
    public int XSize = 3;
    public int ZSize = 3;

    private Color _startColor;
    [SerializeField] private Renderer _renderer;

    [SerializeField] private GameObject _menuObject;

    private void OnDrawGizmos()
    {
        float cellSize = FindObjectOfType<BuildingPlacer>().CellSize;

        for (int x = 0; x < XSize; x++)
        {
            for (int z = 0; z < ZSize; z++)
            {
                Gizmos.DrawWireCube(transform.position + new Vector3(x,0,z) * cellSize, new Vector3(1f, 0f, 1f) * cellSize);
            }
        }
    }

    public override void Start()
    {
        base.Start();
        _menuObject.SetActive(false);
    }

    public override void Select()
    {
        base.Select();
        _menuObject.SetActive(true);
    }

    public override void Unselect()
    {
        base.Unselect();
        _menuObject.SetActive(false);
    }

    public void DisplayUnacceptablePosition()
    {
        _renderer.material.color = Color.red;
    }

    public void DisplayAcceptablePosition()
    {
        _renderer.material.color = _startColor;
    }


}
