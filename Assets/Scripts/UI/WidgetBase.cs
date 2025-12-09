using UnityEngine;

public abstract class WidgetBase : MonoBehaviour
{
    #region 私有字段
    [SerializeField] protected RectTransform _rectTransform; // RectTransform组件
    [SerializeField] protected string _itemSelfID; // 控件唯一标识
    #endregion

    /// <summary>
    /// 初始化方法，设置物品唯一标识
    /// </summary>
    /// <param name="itemSelfID">物品的唯一标识</param>
    public virtual void Initialize(string itemSelfID)
    {
        _itemSelfID = itemSelfID;
        RegisterEvents(); // 在设置ID后注册事件
    }

    /// <summary>
    /// 初始化组件
    /// </summary>
    protected virtual void Awake()
    {
        if (_rectTransform == null)
        {
            _rectTransform = GetComponent<RectTransform>();
            if (_rectTransform == null)
            {
                Debug.LogError($"在{gameObject.name}上未找到RectTransform组件！");
            }
        }
        // 不再在Awake中注册事件，改为在Initialize中注册
    }
    

    /// <summary>
    /// 设置UI元素的位置
    /// </summary>
    /// <param name="position">要设置的位置坐标</param>
    public virtual void SetPosition(Vector2 position)
    {
        // 验证RectTransform组件是否存在
        if (_rectTransform == null)
        {
            Debug.LogError($"在{gameObject.name}上RectTransform组件未找到，无法设置位置！");
            return;
        }

        // 设置RectTransform的位置
        _rectTransform.localPosition = position;
    }

    /// <summary>
    /// 销毁当前物体
    /// </summary>
    public virtual void Destroy()
    {
        // 先移除事件监听，避免内存泄漏
        UnregisterEvents();
        Destroy(gameObject);
    }

    #region 事件监听方法
    /// <summary>
    /// 注册事件监听
    /// </summary>
    public abstract void RegisterEvents();

    /// <summary>
    /// 移除事件监听
    /// </summary>
    public abstract void UnregisterEvents();
    #endregion
}