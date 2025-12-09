using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour, IClick
{
    public void OnClicked(Vector3 clickPosition)
    {
        Debug.Log("Item Clicked");
        EventManager.Instance.TriggerEvent<Vector3>("CameraFocus", transform.position);
    }

    public void OnHoverEnter()
    {
        Debug.Log("Item Hover Enter");
    }

    public void OnHoverExit()
    {
        Debug.Log("Item Hover Exit");
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
