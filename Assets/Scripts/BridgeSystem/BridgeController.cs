using UnityEngine;

public class BridgeController
{
    #region 私有字段
    private string _bridgeSelfID; // 桥梁唯一ID
    private BridgeView _bridgeView; // 桥梁视图
    #endregion

    #region 初始化及生命周期方法
    /// <summary>
    /// 构造函数（初始化桥梁控制器）
    /// </summary>
    /// <param name="bridgeData">桥梁信息</param>
    public BridgeController(BridgeData bridgeData)
    {
        // 设置桥梁唯一ID
        _bridgeSelfID = bridgeData.ID;
        // 注册事件
        RegisterEvents();
        // 创建并初始化桥梁视图
        CreateBridgeView(bridgeData);
        Debug.Log("桥梁等待数据更新");
        // 添加桥梁数据到数据管理器
        GameDataSystem.Instance.GetBridgeDataManager().AddBridgeData(bridgeData);
    }
    
    /// <summary>
    /// 销毁桥梁控制器
    /// </summary>
    public void Destroy()
    {
        // 从数据管理器中移除桥梁数据
        GameDataSystem.Instance.GetBridgeDataManager().RemoveBridgeData(_bridgeSelfID);
        // 销毁桥梁视图
        if (_bridgeView != null)
        {
            _bridgeView.Destroy();
            _bridgeView = null;
        }
        // 注销事件
        UnregisterEvents();
        // 清空桥梁唯一ID
        _bridgeSelfID = string.Empty;
    }

    /// <summary>
    /// 更新桥梁
    /// </summary>
    /// <param name="bridgeData">桥梁信息</param>
    public void UpdateBridge(BridgeData bridgeData)
    {
        // 更新桥梁视图
        _bridgeView.UpdateView(bridgeData);
    }
    #endregion

    #region 公共方法
    /// <summary>
    /// 桥梁被选中（被桥梁管理器调用）
    /// </summary>
    public void OnBridgeChecked()
    {
        _bridgeView.ShowClickBridgeWidget();
    }

    /// <summary>
    /// 桥梁退出选中（被桥梁管理器调用）
    /// </summary>
    public void ExitBridgeChecked()
    {
        _bridgeView.HideClickBridgeWidget();
    }
    #endregion

    #region 私有方法
    /// <summary>
    /// 创建桥梁View
    /// </summary>
    private void CreateBridgeView(BridgeData bridgeData)
    {
        // 实例化预制体
        GameObject go = ResourceManager.Instance.GetPrefab("BridgePrefab");
        // 设置预制体
        go.name = $"Bridge_{_bridgeSelfID}";
        go.transform.SetParent(BridgeManager.Instance.GetRoot());
        // 添加BridgeView脚本
        _bridgeView = go.AddComponent<BridgeView>();
    }
    #endregion

    #region 事件监听方法
    /// <summary>
    /// 注册事件监听
    /// </summary>
    private void RegisterEvents()
    {
        // 注册桥梁数据变更事件
        EventManager.Instance.AddListener("BridgeDataChanged" + _bridgeSelfID, OnBridgeDataChanged);
    }

    /// <summary>
    /// 注销事件监听
    /// </summary>
    private void UnregisterEvents()
    {
        // 注销桥梁数据变更事件
        EventManager.Instance.RemoveListener("BridgeDataChanged" + _bridgeSelfID, OnBridgeDataChanged);
    }

    /// <summary>
    /// 处理桥梁数据变更事件
    /// </summary>
    private void OnBridgeDataChanged()
    {
        // 更新桥梁视图
        BridgeData bridgeData = GameDataSystem.Instance.GetBridgeDataManager().GetBridgeData(_bridgeSelfID);
        _bridgeView.UpdateView(bridgeData);
    }
    #endregion
}