using UnityEngine;

public class BuildingView : MonoBehaviour, IClick
{
    #region 私有字段
    [Header("View组件")]
    [SerializeField] private BoxCollider _boxCollider; // 建筑碰撞体
    [SerializeField] private GameObject _model; // 建筑模型
    [Header("数据")]
    [SerializeField] private string _buildingSelfID; // 建筑唯一ID
    [Header("数据")]
    [SerializeField] private WidgetBase _clickBuildingWidget; // 建筑点击UI部件
    #endregion

    #region 初始化及生命周期方法
    /// <summary>
    /// 初始化建筑视图
    /// </summary>
    void Awake()
    {
        // 初始化组件引用
        _boxCollider = GetComponent<BoxCollider>();
        // 注册事件监听
        RegisterEvents();
    }

    /// <summary>
    /// 销毁建筑视图
    /// </summary>
    public void OnDestroy()
    {
        // 清空数据
        _buildingSelfID = string.Empty;
        // 销毁模型
        if (_model != null)
        {
            Destroy(_model);
        }
        // 移除事件监听
        UnregisterEvents();
    }

    /// <summary>
    /// 建筑视图每帧更新
    /// </summary>
    void Update()
    {
        // 更新UI位置
        UpdateUIPosition();
    }

    /// <summary>
    /// 销毁建筑视图（外部调用触发OnDestroy）
    /// </summary>
    public void Destroy()
    {
        // 销毁自身
        Destroy(gameObject);
    }

    /// <summary>
    /// 更新建筑视图数据
    /// </summary>
    /// <param name="buildingData">建筑数据</param>
    public void UpdateView(BuildingData buildingData)
    {
        _boxCollider.size = new Vector3(buildingData.Width * 2, buildingData.Length * 2, 6);
        // 更新建筑ID
        _buildingSelfID = buildingData.ID;
        // 设置建筑位置
        SetPosition(GridManager.Instance.CalculateBuildingViewCenter(buildingData));
        // 设置建筑模型
        SetModel(buildingData.ModelName);
    }

    /// <summary>
    /// 设置建筑位置
    /// </summary>
    /// <param name="position">新的位置</param>
    public void SetPosition(Vector3 position)
    {
        transform.position = position;
    }

    /// <summary>
    /// 设置建筑模型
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
                    Debug.LogWarning($"无法加载建筑模型: {modelName}");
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
        if (_clickBuildingWidget != null)
        {
            _clickBuildingWidget.SetPosition(CalculateUIFollowPosition());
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
    /// 显示建筑点击部件
    /// </summary>
    public void ShowClickBuildingWidget()
    {
        _clickBuildingWidget = UIManager.Instance.ShowWidgetBase("ClickBuildingWidget", _buildingSelfID);
    }

    /// <summary>
    /// 隐藏建筑点击部件
    /// </summary>
    public void HideClickBuildingWidget()
    {
        if (_clickBuildingWidget != null)
        {
            UIManager.Instance.HideWidgetBase("ClickBuildingWidget", _buildingSelfID);
            _clickBuildingWidget = null;
        }
    }
    #endregion

    #region 点击接口实现
    /// <summary>
    /// 当鼠标悬停在网格上时调用
    /// </summary>
    public void OnHoverEnter()
    {
        Debug.Log($"鼠标悬停在建筑上: {_buildingSelfID}");
    }
    
    /// <summary>
    /// 当鼠标离开网格时调用
    /// </summary>
    public void OnHoverExit()
    {
        Debug.Log($"鼠标离开建筑: {_buildingSelfID}");
    }
    
    /// <summary>
    /// 当网格被点击时调用
    /// </summary>
    public void OnClicked(Vector3 clickPosition)
    {
        // 触发建筑点击事件
        EventManager.Instance.TriggerEvent<string>("ClickedBuilding", _buildingSelfID);
        Debug.Log($"建筑[{_buildingSelfID}]被点击");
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
