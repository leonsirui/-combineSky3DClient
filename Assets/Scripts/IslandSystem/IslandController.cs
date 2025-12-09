using UnityEngine;

/// <summary>
/// 岛屿控制器类
/// </summary>
public class IslandController
{
    #region 私有字段
    private string _islandSelfID; // 岛屿唯一ID
    private IslandView _view; // 岛屿视图
    private IslandStateMachine _islandStateMachine; // 岛屿状态机
    private string _countdownName; // 倒计时名称
    #endregion
    
    #region 初始化及生命周期方法
    /// <summary>
    /// 构造函数（初始化岛屿控制器）
    /// </summary>
    /// <param name="islandData">岛屿信息</param>
    public IslandController(IslandData islandData)
    {
        // 设置岛屿唯一ID
        _islandSelfID = islandData.ID;
        // 注册事件
        RegisterEvents();
        // 初始化状态机
        _islandStateMachine = new IslandStateMachine(_islandSelfID);
        // 创建并初始化岛屿视图
        CreateIslandView(islandData);
        Debug.Log("岛屿等待数据更新");
        // 添加岛屿数据到数据管理器
        GameDataSystem.Instance.GetIslandDataManager().AddIslandData(islandData);
    }
    
    /// <summary>
    /// 销毁岛屿控制器
    /// </summary>
    public void Destroy()
    {
        // 从数据管理器中移除岛屿数据
        GameDataSystem.Instance.GetIslandDataManager().RemoveIslandData(_islandSelfID);
        // 销毁岛屿视图
        if (_view != null)
        {
            _view.Destroy();
            _view = null;
        }
        // 清理状态机
        _islandStateMachine = null;
        // 注销事件
        UnregisterEvents();
        // 清空岛屿唯一ID
        _islandSelfID = string.Empty;
    }

    /// <summary>
    /// 更新岛屿
    /// </summary>
    /// <param name="islandData">岛屿信息</param>
    public void UpdateIsland(IslandData islandData)
    {
        // 更新岛屿视图
        _view.UpdateView(islandData);
        // 更新状态机
        _islandStateMachine.UpdateState(islandData.State);
    }
    #endregion
    
    #region 公共方法
    /// <summary>
    /// 岛屿被选中（被岛屿管理器调用）
    /// </summary>
    public void OnIslandChecked()
    {
        _view.ShowClickIslandWidget();
    }

    /// <summary>
    /// 岛屿退出选中（被岛屿管理器调用）
    /// </summary>
    public void ExitIslandChecked()
    {
        _view.HideClickIslandWidget();
    }
    #endregion
    
    #region 私有方法
    /// <summary>
    /// 创建岛屿View
    /// </summary>
    private void CreateIslandView(IslandData islandData)
    {
        // 实例化预制体
        GameObject go = ResourceManager.Instance.GetPrefab("IslandPrefab");
        // 设置预制体
        go.name = $"Island_{_islandSelfID}";
        go.transform.SetParent(IslandManager.Instance.GetRoot());
        // 添加IslandView脚本
        _view = go.AddComponent<IslandView>();
    }
    #endregion
    
    #region 事件监听方法
    /// <summary>
    /// 注册事件监听
    /// </summary>
    private void RegisterEvents()
    {
        // 注册岛屿数据变更事件
        EventManager.Instance.AddListener("IslandDataChanged" + _islandSelfID, OnIslandDataChanged);
        // 注册岛屿建筑开始事件
        EventManager.Instance.AddListener("IslandBuildingStart" + _islandSelfID, OnIslandBuildingStart);
        // 注册岛屿正常开始事件
        EventManager.Instance.AddListener("IslandNormalStart" + _islandSelfID, OnIslandNormalStart);
        // 注册岛屿升级开始事件
        EventManager.Instance.AddListener("IslandUpgradingStart" + _islandSelfID, OnIslandUpgradingStart);
        // 注册岛屿销毁开始事件
        EventManager.Instance.AddListener("IslandDestroyingStart" + _islandSelfID, OnIslandDestroyingStart);
        // 注册岛屿销毁完成事件
        EventManager.Instance.AddListener("IslandDestroyedStart" + _islandSelfID, OnIslandDestroyedStart);
        // 注册岛屿状态结束事件
        EventManager.Instance.AddListener("IslandStateEnd" + _islandSelfID, OnIslandStateEnd);
    }

    /// <summary>
    /// 注销事件监听
    /// </summary>
    private void UnregisterEvents()
    {
        // 注销岛屿数据变更事件
        EventManager.Instance.RemoveListener("IslandDataChanged" + _islandSelfID, OnIslandDataChanged);
        // 注销岛屿建筑开始事件
        EventManager.Instance.RemoveListener("IslandBuildingStart" + _islandSelfID, OnIslandBuildingStart);
        // 注销岛屿正常开始事件
        EventManager.Instance.RemoveListener("IslandNormalStart" + _islandSelfID, OnIslandNormalStart);
        // 注销岛屿升级开始事件
        EventManager.Instance.RemoveListener("IslandUpgradingStart" + _islandSelfID, OnIslandUpgradingStart);
        // 注销岛屿销毁开始事件
        EventManager.Instance.RemoveListener("IslandDestroyingStart" + _islandSelfID, OnIslandDestroyingStart);
        // 注销岛屿销毁完成事件
        EventManager.Instance.RemoveListener("IslandDestroyedStart" + _islandSelfID, OnIslandDestroyedStart);
        // 注销岛屿状态结束事件
        EventManager.Instance.RemoveListener("IslandStateEnd" + _islandSelfID, OnIslandStateEnd);
    }

    /// <summary>
    /// 处理岛屿数据变更事件
    /// </summary>
    private void OnIslandDataChanged()
    {
        // 更新岛屿视图
        IslandData islandData = GameDataSystem.Instance.GetIslandDataManager().GetIslandData(_islandSelfID);
        _view.UpdateView(islandData);
        // 更新状态机
        _islandStateMachine.UpdateState(islandData.State);
    }

    /// <summary>
    /// 处理岛屿建筑开始事件
    /// </summary>
    private void OnIslandBuildingStart()
    {
        //建筑开始倒计时
        Debug.Log($"岛屿[{_islandSelfID}]开始建筑");
    }
    
    /// <summary>
    /// 处理岛屿正常开始事件
    /// </summary>
    private void OnIslandNormalStart()
    {
        Debug.Log($"岛屿[{_islandSelfID}]正常开始");
    }
    
    /// <summary>
    /// 处理岛屿升级开始事件
    /// </summary>
    private void OnIslandUpgradingStart()
    {
        //升级开始倒计时
        Debug.Log($"岛屿[{_islandSelfID}]升级开始");
    }
    
    /// <summary>
    /// 处理岛屿销毁开始事件
    /// </summary>
    private void OnIslandDestroyingStart()
    {
        //销毁开始倒计时
        Debug.Log($"岛屿[{_islandSelfID}]销毁开始");
    }
    
    /// <summary>
    /// 处理岛屿销毁完成事件
    /// </summary>
    private void OnIslandDestroyedStart()
    {
        //销毁完成事件
        EventManager.Instance.TriggerEvent<string>("IslandDestroyed", _islandSelfID);
    }
    
    /// <summary>
    /// 处理岛屿状态结束事件
    /// </summary>
    private void OnIslandStateEnd()
    {
        Debug.Log($"岛屿[{_islandSelfID}]状态结束");
    }
    #endregion
}
