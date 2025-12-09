using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 点击系统
/// 负责处理玩家的点击输入并通知相应的游戏对象
/// </summary>
public class ClickSystem : MonoBehaviour
{
    private IClick _currentHoveredObject; // 当前悬停的对象
    private Camera _mainCamera; // 主相机引用

    /// <summary>
    /// 初始化点击系统
    /// </summary>
    void Awake()
    {
        _mainCamera = Camera.main;
        if (_mainCamera == null)
        {
            Debug.LogError("ClickSystem: 找不到主相机，请确保场景中有一个标记为MainCamera的相机");
        }
        Debug.Log("点击系统初始化完成");
    }

    /// <summary>
    /// 检测并处理点击事件
    /// 应该在每帧调用
    /// </summary>
    public void Update()
    {
        HandleHover();
        HandleClick();
    }

    /// <summary>
    /// 处理鼠标悬停
    /// </summary>
    private void HandleHover()
    {
        // 检查鼠标是否在UI上，如果是，则不处理游戏对象的悬停
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            // 如果之前有悬停的游戏对象，通知它鼠标离开
            if (_currentHoveredObject != null)
            {
                _currentHoveredObject.OnHoverExit();
                _currentHoveredObject = null;
            }
            return;
        }

        Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        IClick hoveredObject = null;

        // 检测射线是否击中了对象
        if (Physics.Raycast(ray, out hit))
        {
            // 尝试获取击中对象上的IClick组件
            hoveredObject = hit.collider.GetComponent<IClick>();
        }

        // 如果当前悬停的对象与之前不同，处理悬停切换
        if (hoveredObject != _currentHoveredObject)
        {
            // 通知之前的对象鼠标离开
            if (_currentHoveredObject != null)
            {
                _currentHoveredObject.OnHoverExit();
            }

            // 通知新对象鼠标进入
            if (hoveredObject != null)
            {
                hoveredObject.OnHoverEnter();
            }

            // 更新当前悬停对象
            _currentHoveredObject = hoveredObject;
        }
    }

    /// <summary>
    /// 处理点击事件
    /// </summary>
    private void HandleClick()
    {
        // 检查是否按下了左键
        if (Input.GetMouseButtonDown(0))
        {
            // 检查鼠标是否在UI上，如果是，则不处理游戏对象的点击
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // 检测射线是否击中了对象
            if (Physics.Raycast(ray, out hit))
            {
                // 尝试获取击中对象上的IClickable组件
                IClick clickable = hit.collider.GetComponent<IClick>();
                if (clickable != null)
                {
                    //GameEvent.Send("ClickedNewItem");
                    // 调用点击处理方法
                    clickable.OnClicked(hit.point);
                }
            }
        }
    }
}
