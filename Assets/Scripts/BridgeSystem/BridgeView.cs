using System;
using UnityEngine;

public class BridgeView : MonoBehaviour, IClick
{
    #region 私有字段
    [Header("View组件")]
    [SerializeField] private BoxCollider _boxCollider; // 桥梁碰撞体
    [SerializeField] private GameObject _model; // 桥梁模型
    [Header("数据")]
    [SerializeField] private string _bridgeSelfID; // 桥梁唯一ID
    [Header("数据")]
    [SerializeField] private WidgetBase _clickBridgeWidget; // 桥梁点击UI部件
    #endregion

    #region 初始化及生命周期方法
    /// <summary>
    /// 初始化桥梁视图
    /// </summary>
    void Awake()
    {
        // 初始化组件引用
        _boxCollider = GetComponent<BoxCollider>();
        // 注册事件监听
        RegisterEvents();
    }
    /// <summary>
    /// 销毁桥梁视图
    /// </summary>
    public void OnDestroy()
    {
        // 清空数据
        _bridgeSelfID = string.Empty;
        // 销毁模型
        if (_model != null)
        {
            Destroy(_model);
        }
        // 移除事件监听
        UnregisterEvents();
    }

    /// <summary>
    /// 桥梁视图每帧更新
    /// </summary>
    void Update()
    {
        // 更新UI位置
        UpdateUIPosition();
    }

    /// <summary>
    /// 销毁桥梁视图（外部调用触发OnDestroy）
    /// </summary>
    public void Destroy()
    {
        // 销毁自身
        Destroy(gameObject);
    }

    /// <summary>
    /// 更新桥梁视图数据
    /// </summary>
    /// <param name="bridgeData">桥梁数据</param>
    public void UpdateView(BridgeData bridgeData)
    {
        _boxCollider.size = new Vector3(2, 2, 2);
        // 更新桥梁ID
        _bridgeSelfID = bridgeData.ID;
        // 设置桥梁位置
        SetPosition(GridManager.Instance.GetWorldPosition(bridgeData.Position));
        // 设置桥梁模型
        SetModel(bridgeData.ModelPrefabName);
    }

    /// <summary>
    /// 设置桥梁位置
    /// </summary>
    /// <param name="position">新的位置</param>
    public void SetPosition(Vector3 position)
    {
        transform.position = position;
    }

    /// <summary>
    /// 设置桥梁模型
    /// </summary>
    /// <param name="modelName">模型名称</param>
    public void SetModel(string modelName)
    {
        // 检查是否需要更新模型
        if (_model == null || _model.name != modelName)
        {
            // 销毁旧模型
            if (_model != null)
            {
                Destroy(_model);
                _model = null;
            }
            // 加载新模型
            if (!string.IsNullOrEmpty(modelName))
            {
                _model = ResourceManager.Instance.GetPrefab(modelName);
                if (_model != null)
                {
                    _model.transform.SetParent(transform);
                    _model.transform.localPosition = Vector3.zero;
                    _model.transform.localRotation = Quaternion.identity;
                    _model.name = modelName; // 确保模型名称正确
                }
                else
                {
                    Debug.LogWarning($"无法加载桥梁模型: {modelName}");
                }
            }
        }
    }
    #endregion

    #region UI方法
    /// <summary>
    /// 更新UI位置（Update每帧调用）
    /// </summary>
    private void UpdateUIPosition()
    {
        if (_clickBridgeWidget != null)
        {
            _clickBridgeWidget.SetPosition(CalculateUIFollowPosition());
        }
    }

    /// <summary>
    /// 将View自身的世界坐标转换为UI画布局部坐标（初始化及每帧更新时调用）
    /// </summary>
    /// <returns>UI画布局部坐标</returns>
    private Vector2 CalculateUIFollowPosition()
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);

        // 将屏幕坐标转换为UI坐标
        Vector2 uiPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(GameObject.Find("WidgetCanvas").GetComponent<RectTransform>(), screenPos, null, out uiPos);
        return uiPos;
    }

    /// <summary>
    /// 显示桥梁点击部件
    /// </summary>
    public void ShowClickBridgeWidget()
    {
        _clickBridgeWidget = UIManager.Instance.ShowWidgetBase("ClickBridgeWidget", _bridgeSelfID);
    }

    /// <summary>
    /// 隐藏桥梁点击部件
    /// </summary>
    public void HideClickBridgeWidget()
    {
        if (_clickBridgeWidget != null)
        {
            UIManager.Instance.HideWidgetBase("ClickBridgeWidget", _bridgeSelfID);
            _clickBridgeWidget = null;
        }
    }
    #endregion

    #region 点击接口实现
    /// <summary>
    /// 当鼠标悬停在桥梁上时调用
    /// </summary>
    public void OnHoverEnter()
    {
        Debug.Log($"鼠标悬停在桥梁上: {_bridgeSelfID}");
    }
    
    /// <summary>
    /// 当鼠标离开桥梁时调用
    /// </summary>
    public void OnHoverExit()
    {
        Debug.Log($"鼠标离开桥梁: {_bridgeSelfID}");
    }
    
    /// <summary>
    /// 当桥梁被点击时调用
    /// </summary>
    public void OnClicked(Vector3 clickPosition)
    {
        Debug.Log($"桥梁[{_bridgeSelfID}]被点击");
    }
    #endregion

    #region 事件监听方法
    /// <summary>
    /// 注册事件监听
    /// </summary>
    private void RegisterEvents()
    {
        
    }
    
    /// <summary>
    /// 注销事件监听
    /// </summary>
    private void UnregisterEvents()
    {
        
    }
    #endregion
}