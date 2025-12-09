using System.Collections.Generic;
using UnityEngine;

public class BuildingController
{
    #region 私有字段
    private string _buildingSelfID; // 建筑唯一ID
    private BuildingView _view; // 建筑视图
    private BuildingStateMachine _buildingStateMachine; // 建筑状态机
    private string _countdownName; // 倒计时名称
    private BuildingFunction buildingFunction; // 建筑功能
    #endregion

    #region 初始化与销毁方法
    /// <summary>
    /// 构造函数，初始化建筑控制器
    /// </summary>
    /// <param name="buildingData">建筑信息</param>
    public BuildingController(BuildingData buildingData)
    {
        // 设置建筑唯一ID
        _buildingSelfID = buildingData.ID;
        // 注册事件
        RegisterEvents();
        // 初始化状态机
        _buildingStateMachine = new BuildingStateMachine(_buildingSelfID);
        // 创建并初始化建筑视图
        CreateBuildingView(buildingData);
        Debug.Log("建筑控制器创建，等待数据更新");
        // 添加建筑数据到数据管理器
        GameDataSystem.Instance.GetBuildingDataManager().AddBuildingData(buildingData);
        
        // 初始化建筑功能
        AddFunction(GameDataSystem.Instance.buildingConfig.GetBuildingConfigData(buildingData.BuildingID).functionType);
    }

    /// <summary>
    /// 添加建筑功能
    /// </summary>
    /// <param name="functionType">要添加的功能类型</param>
    public void AddFunction(BuildingFunctionType functionType)
    {
        switch (functionType)
        {
            case BuildingFunctionType.Airport:
                buildingFunction = _view.transform.gameObject.AddComponent<AirportFunction>();
                break;
            default:
                buildingFunction = null;
                break;
        }
        if (buildingFunction != null)
        {
            buildingFunction.Initialize(this);
        }
    }
    
    /// <summary>
    /// 销毁建筑控制器
    /// </summary>
    public void Destroy()
    {
        // 从数据管理器中移除建筑数据
        GameDataSystem.Instance.GetBuildingDataManager().RemoveBuildingData(_buildingSelfID);
        // 销毁建筑视图
        if (_view != null)
        {
            _view.Destroy();
            _view = null;
        }
        // 销毁状态机
        _buildingStateMachine = null;
        // 注销事件
        UnregisterEvents();
        // 清空建筑唯一ID
        _buildingSelfID = string.Empty;
    }

    /// <summary>
    /// 更新建筑
    /// </summary>
    /// <param name="buildingData">建筑信息</param>
    public void UpdateBuilding(BuildingData buildingData)
    {
        // 更新建筑视图
        _view.UpdateView(buildingData);
        // 更新状态机
        _buildingStateMachine.UpdateState(buildingData.State);
    }
    #endregion

    #region 公共方法
    /// <summary>
    /// 建筑被选中，执行选中操作
    /// </summary>
    public void OnBuildingChecked()
    {
        _view.ShowClickBuildingWidget();
    }

    /// <summary>
    /// 建筑退出选中，执行退出选中操作
    /// </summary>
    public void ExitBuildingChecked()
    {
        _view.HideClickBuildingWidget();
    }

    /// <summary>
    /// 获取建筑视图
    /// </summary>
    /// <returns>建筑视图</returns>
    public BuildingView GetView()
    {
        return _view;
    }
    
    /// <summary>
    /// 获取建筑自身数据位置
    /// </summary>
    /// <returns>建筑的位置坐标</returns>
    public Vector3Int GetBuildingPosition()
    {
        BuildingData buildingData = GameDataSystem.Instance.GetBuildingDataManager().GetBuildingData(_buildingSelfID);
        if (buildingData != null)
        {
            return buildingData.Position;
        }
        return Vector3Int.zero; // 默认位置
    }

    
    #endregion

    #region 私有方法
    /// <summary>
    /// 创建建筑View
    /// </summary>
    private void CreateBuildingView(BuildingData buildingData)
    {
        // 实例化预制体
        GameObject go = ResourceManager.Instance.GetPrefab("BuildingPrefab");
        // 设置预制体名称
        go.name = $"Building_{_buildingSelfID}";
        go.transform.SetParent(BuildingManager.Instance.GetRoot());
        // 添加BuildingView脚本
        _view = go.AddComponent<BuildingView>();
    }
    #endregion

    #region 事件注册与处理
    /// <summary>
    /// 注册事件监听
    /// </summary>
    private void RegisterEvents()
    {
        // 注册建筑数据变化事件
        EventManager.Instance.AddListener("BuildingDataChanged" + _buildingSelfID, OnBuildingDataChanged);
        // 注册建筑建造开始事件
        EventManager.Instance.AddListener("BuildingBuildingStart" + _buildingSelfID, OnBuildingBuildingStart);
        // 注册建筑正常状态开始事件
        EventManager.Instance.AddListener("BuildingNormalStart" + _buildingSelfID, OnBuildingNormalStart);
        // 注册建筑升级开始事件
        EventManager.Instance.AddListener("BuildingUpgradingStart" + _buildingSelfID, OnBuildingUpgradingStart);
        // 注册建筑拆除开始事件
        EventManager.Instance.AddListener("BuildingDestroyingStart" + _buildingSelfID, OnBuildingDestroyingStart);
        // 注册建筑销毁开始事件
        EventManager.Instance.AddListener("BuildingDestroyedStart" + _buildingSelfID, OnBuildingDestroyedStart);
        // 注册建筑状态结束事件
        EventManager.Instance.AddListener("BuildingStateEnd" + _buildingSelfID, OnBuildingStateEnd);
    }

    /// <summary>
    /// 注销事件监听
    /// </summary>
    private void UnregisterEvents()
    {
        // 注销建筑数据变化事件
        EventManager.Instance.RemoveListener("BuildingDataChanged" + _buildingSelfID, OnBuildingDataChanged);
        // 注销建筑建造开始事件
        EventManager.Instance.RemoveListener("BuildingBuildingStart" + _buildingSelfID, OnBuildingBuildingStart);
        // 注销建筑正常状态开始事件
        EventManager.Instance.RemoveListener("BuildingNormalStart" + _buildingSelfID, OnBuildingNormalStart);
        // 注销建筑升级开始事件
        EventManager.Instance.RemoveListener("BuildingUpgradingStart" + _buildingSelfID, OnBuildingUpgradingStart);
        // 注销建筑拆除开始事件
        EventManager.Instance.RemoveListener("BuildingDestroyingStart" + _buildingSelfID, OnBuildingDestroyingStart);
        // 注销建筑销毁开始事件
        EventManager.Instance.RemoveListener("BuildingDestroyedStart" + _buildingSelfID, OnBuildingDestroyedStart);
        // 注销建筑状态结束事件
        EventManager.Instance.RemoveListener("BuildingStateEnd" + _buildingSelfID, OnBuildingStateEnd);
    }

    /// <summary>
    /// 建筑数据变化事件处理
    /// </summary>
    private void OnBuildingDataChanged()
    {
        // 更新建筑视图
        BuildingData buildingData = GameDataSystem.Instance.GetBuildingDataManager().GetBuildingData(_buildingSelfID);
        _view.UpdateView(buildingData);
        // 更新状态机
        _buildingStateMachine.UpdateState(buildingData.State);
    }

    /// <summary>
    /// 建筑建造开始事件处理
    /// </summary>
    private void OnBuildingBuildingStart()
    {
        //建筑开始建造时
        Debug.Log($"建筑[{_buildingSelfID}]开始建造");
    }
    
    /// <summary>
    /// 建筑正常状态开始事件处理
    /// </summary>
    private void OnBuildingNormalStart()
    {
        Debug.Log($"建筑[{_buildingSelfID}]正常开始");
    }
    
    /// <summary>
    /// 建筑升级开始事件处理
    /// </summary>
    private void OnBuildingUpgradingStart()
    {
        //建筑开始升级时
        Debug.Log($"建筑[{_buildingSelfID}]开始升级");
    }
    
    /// <summary>
    /// 建筑拆除开始事件处理
    /// </summary>
    private void OnBuildingDestroyingStart()
    {
        //拆除开始时
        Debug.Log($"建筑[{_buildingSelfID}]拆除开始");
    }
    
    /// <summary>
    /// 建筑销毁开始事件处理
    /// </summary>
    private void OnBuildingDestroyedStart()
    {
        //建筑销毁事件
        EventManager.Instance.TriggerEvent<string>("BuildingDestroyed", _buildingSelfID);
    }
    
    /// <summary>
    /// 建筑状态结束事件处理
    /// </summary>
    private void OnBuildingStateEnd()
    {
        Debug.Log($"建筑[{_buildingSelfID}]状态结束");
    }
    #endregion
}
