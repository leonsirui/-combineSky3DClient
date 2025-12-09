using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// UI管理器
/// </summary>
public class UIManager : MonoSingleton<UIManager>
{
    #region 私有字段
    [SerializeField] private Dictionary<string, UIBase> _uiBaseDict = new Dictionary<string, UIBase>(); // 存储所有UIBase实例的字典
    [SerializeField] private Dictionary<string, WidgetBase> _widgetBaseDict = new Dictionary<string, WidgetBase>(); // 存储所有WidgetBase实例的字典
    [SerializeField] private Transform _uiRoot;// UI根节点
    [SerializeField] private Transform _widgetRoot;// Widget根节点
    #endregion
    
    #region 初始化
    /// <summary>
    /// 重写Awake方法
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        Initialize();
    }

    public override void Initialize()
    {
        base.Initialize();
    }
    #endregion
    
    #region UIBase管理方法
    
    #endregion
    
    #region WidgetBase管理方法
    /// <summary>
    /// 显示WidgetBase
    /// </summary>
    /// <param name="widgetName">Widget名称</param>
    public WidgetBase ShowWidgetBase(string widgetName, string itemSelfID)
    {
        GameObject go = ResourceManager.Instance.GetPrefab(widgetName);
        if (go != null)
        {
            WidgetBase widgetBase = go.GetComponent<WidgetBase>();
            if (widgetBase != null)
            {
                widgetBase.transform.SetParent(_widgetRoot);
                widgetBase.Initialize(itemSelfID);
                _widgetBaseDict.Add(widgetName + itemSelfID, widgetBase);
                return widgetBase;
            }
        }
        return null;
    }
    /// <summary>
    /// 隐藏WidgetBase
    /// </summary>
    /// <param name="widgetName">Widget名称</param>
    public void HideWidgetBase(string widgetName, string itemSelfID)
    {
        WidgetBase widgetBase = _widgetBaseDict[widgetName + itemSelfID];
        if (widgetBase != null)
        {
            widgetBase.Destroy();
            _widgetBaseDict.Remove(widgetName + itemSelfID);
        }
    }
    #endregion
    
    #region 事件注册方法
    /// <summary>
    /// 注册事件监听
    /// </summary>
    protected override void RegisterEvents()
    {
        
    }
    
    /// <summary>
    /// 注销事件监听
    /// </summary>
    protected override void UnregisterEvents()
    {
        
    }
    #endregion
}