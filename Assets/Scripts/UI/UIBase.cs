using UnityEngine;

/// <summary>
/// UI基类
/// </summary>
public abstract class UIBase : MonoBehaviour
{
    protected RectTransform rectTransform;

    /// <summary>
    /// 初始化
    /// </summary>
    protected virtual void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        RegisterEvents();
    }
    /// <summary>
    /// 销毁
    /// </summary>
    protected virtual void OnDestroy()
    {
        UnregisterEvents();
    }
    /// <summary>
    /// 注册事件监听
    /// </summary>
    protected abstract void RegisterEvents();
    /// <summary>
    /// 注销事件监听
    /// </summary>
    protected abstract void UnregisterEvents();
}