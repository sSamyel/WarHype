using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum SelectionState
{
    UnitsSelected,
    Frame,
    Other
}

public class Managment : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] SelectableObject _howered;
    public List<SelectableObject> ListOfSelected = new List<SelectableObject>();

    [SerializeField] private Image _frameImage;
    private Vector2 _frameStart;
    private Vector2 _frameEnd;

    [SerializeField] private SelectionState _currentSelectionState;


    private void Update()
    {
        Ray ray = _camera.ScreenPointToRay(Input.mousePosition);
        Debug.DrawRay(ray.origin, ray.direction * 10f, Color.red);

        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.GetComponent<SelectableCollider>())
            {
                SelectableObject hitSelectable = hit.collider.GetComponent<SelectableCollider>().SelectableObject;
                if (_howered)
                {
                    if (_howered == hitSelectable)
                    {
                        _howered.OnUnHover();
                        _howered = hitSelectable;
                        _howered.OnHover();
                    }
                }
                else
                {
                    _howered = hitSelectable;
                    _howered.OnHover();
                }
            }
            else
            {
                UnhovertCurrent();
            }
        }
        else
        {
            UnhovertCurrent();
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (_howered)
            {
                if (Input.GetKey(KeyCode.LeftControl) == false)
                {
                    UnselectAll();
                }
                _currentSelectionState = SelectionState.UnitsSelected;
                Select(_howered);
            }
        }

        if (_currentSelectionState == SelectionState.UnitsSelected)
        {
            if (Input.GetMouseButtonUp(0))
            {

                if (hit.collider.tag == "Ground")
                {
                    int rowNumber = Mathf.CeilToInt(Mathf.Sqrt(ListOfSelected.Count));

                    for (int i = 0; i < ListOfSelected.Count; i++)
                    {
                        int row = i / rowNumber;
                        int column = i % rowNumber;

                        Vector3 point = hit.point + new Vector3(row, 0f, column);

                        ListOfSelected[i].WhenClickOnGround(point);
                    }
                }
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            UnselectAll();
        }


        //Выделение рамкой

        if (Input.GetMouseButtonDown(0))
        {
            _frameStart = Input.mousePosition;
        }

        if (Input.GetMouseButton(0))
        {

            _frameEnd = Input.mousePosition;

            Vector2 min = Vector2.Min(_frameStart, _frameEnd);
            Vector2 max = Vector2.Max(_frameStart, _frameEnd);

            Vector2 size = max - min;

            if(size.magnitude > 10)
            {

                _frameImage.enabled = true;

                _frameImage.rectTransform.anchoredPosition = min;

                _frameImage.rectTransform.sizeDelta = size;

                Rect rect = new Rect(min, size);

                UnselectAll();
                Building[] allUnit = FindObjectsOfType<Building>();
                for (int i = 0; i < allUnit.Length; i++)
                {
                    Vector2 screenPosition = _camera.WorldToScreenPoint(allUnit[i].transform.position);
                    if (rect.Contains(screenPosition))
                    {
                        Select(allUnit[i]);
                    }
                }

                _currentSelectionState = SelectionState.Frame;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            _frameImage.enabled = false;
            if (ListOfSelected.Count > 0)
            {
                _currentSelectionState = SelectionState.UnitsSelected;
            }
            else
            {
                _currentSelectionState= SelectionState.Other;
            }
        }

    }


    private void Select(SelectableObject selectableObject)
    {
        if (ListOfSelected.Contains(selectableObject) == false)
        {
            ListOfSelected.Add(selectableObject);
            selectableObject.Select();
        }
    }

    public void Unselect(SelectableObject selectableObject)
    {
        if (ListOfSelected.Contains(selectableObject))
        {
            ListOfSelected.Remove(selectableObject);
        }
    }

    private void UnselectAll()
    {
        for (int i = 0; i < ListOfSelected.Count; i++)
        {
            ListOfSelected[i].Unselect();
        }
        ListOfSelected.Clear();
        _currentSelectionState = SelectionState.Other;
    }

    private void UnhovertCurrent()
    {
        if (_howered)
        {
            _howered.OnUnHover();
            _howered = null;
        }
    }





}
