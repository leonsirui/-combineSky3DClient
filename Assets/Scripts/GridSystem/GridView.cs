using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridView : MonoBehaviour, IClick
{
    public Vector3Int _gridPosition;
    public Sprite _gridSprite;
    public BoxCollider _boxCollider;
    /// <summary>
    /// 网格的渲染组件引用
    /// </summary>
    public SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer.enabled = false;
        _boxCollider.enabled = false;
    }
    /// <summary>
    /// 初始化网格视图
    /// </summary>
    /// <param name="gridPosition">网格位置</param>
    /// <param name="gridSprite">网格精灵</param>
    public void Initialize(Vector3Int gridPosition)
    {
        _gridPosition = gridPosition;
    }
    /// <summary>
    /// 当鼠标悬停在网格上时调用
    /// 用SpriteRenderer显示网格
    /// </summary>
    public void OnHoverEnter()
    {
        EventManager.Instance.TriggerEvent<Vector3Int>("PlacementPositionUpdate", _gridPosition);
    }

    /// <summary>
    /// 当鼠标离开网格时调用
    /// 禁用SpriteRenderer隐藏网格
    /// </summary>
    public void OnHoverExit()
    {
        
    }

    /// <summary>
    /// 当网格悬停点击时调用
    /// </summary>
    /// <param name="clickPosition">点击位置</param>
    public void OnClicked(Vector3 clickPosition)
    {
        
    }

    /// <summary>
    /// 显示网格
    /// </summary>
    public void Show()
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.enabled = true;
        }
        if (_boxCollider != null)
        {
            _boxCollider.enabled = true;
        }
    }

    /// <summary>
    /// 隐藏网格
    /// </summary>
    public void Hide()
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.enabled = false;
        }
        if (_boxCollider != null)
        {
            _boxCollider.enabled = false;
        }
    }
}
