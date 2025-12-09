using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IClick
{
    void OnClicked(Vector3 clickPosition);
    void OnHoverEnter();
    void OnHoverExit();
}
