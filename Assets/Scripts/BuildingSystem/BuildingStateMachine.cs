using UnityEngine;

#region 建筑状态枚举
/// <summary>
/// 建筑状态枚举
/// </summary>
public enum BuildingStateType
{
    Building = 0,     // 建筑中
    Normal = 1,       // 正常
    Upgrading = 2,    // 升级中
    Destroying = 3,   // 销毁中
    Destroyed = 4     // 已销毁
}
#endregion

#region 建筑状态类
/// <summary>
/// 建筑状态基类
/// </summary>
public abstract class BuildingStateBase
{
    protected string _buildingSelfID;// 建筑ID

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="buildingID">建筑ID</param>
    public BuildingStateBase(string buildingID)
    {
        _buildingSelfID = buildingID;
    }

    /// <summary>
    /// 进入状态时调用
    /// </summary>
    public abstract void Enter();

    /// <summary>
    /// 退出状态时调用
    /// </summary>
    public abstract void Exit();

    /// <summary>
    /// 获取状态类型
    /// </summary>
    public abstract BuildingStateType GetStateType();
}
/// <summary>
/// 建筑中状态
/// </summary>
public class BuildingBuildingState : BuildingStateBase
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="buildingID">建筑ID</param>
    public BuildingBuildingState(string buildingID) : base(buildingID)
    { }

    public override void Enter()
    {
        EventManager.Instance.TriggerEvent("BuildingBuildingStart" + _buildingSelfID);
    }

    public override void Exit()
    {
        EventManager.Instance.TriggerEvent("BuildingStateEnd" + _buildingSelfID);
    }

    public override BuildingStateType GetStateType()
    {
        return BuildingStateType.Building;
    }
}
/// <summary>
/// 正常状态
/// </summary>
public class BuildingNormalState : BuildingStateBase
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="buildingID">建筑ID</param>
    public BuildingNormalState(string buildingID) : base(buildingID)
    { }

    public override void Enter()
    {
        EventManager.Instance.TriggerEvent("BuildingNormalStart" + _buildingSelfID);
    }

    public override void Exit()
    {
        EventManager.Instance.TriggerEvent("BuildingStateEnd" + _buildingSelfID);
    }

    public override BuildingStateType GetStateType()
    {
        return BuildingStateType.Normal;
    }
}
/// <summary>
/// 升级中状态
/// </summary>
public class BuildingUpgradingState : BuildingStateBase
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="buildingID">建筑ID</param>
    public BuildingUpgradingState(string buildingID) : base(buildingID)
    { }

    public override void Enter()
    {
        EventManager.Instance.TriggerEvent("BuildingUpgradingStart" + _buildingSelfID);
    }

    public override void Exit()
    {
        EventManager.Instance.TriggerEvent("BuildingStateEnd" + _buildingSelfID);
    }

    public override BuildingStateType GetStateType()
    {
        return BuildingStateType.Upgrading;
    }
}
/// <summary>
/// 摧毁中状态
/// </summary>
public class BuildingDestroyingState : BuildingStateBase
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="buildingID">建筑ID</param>
    public BuildingDestroyingState(string buildingID) : base(buildingID)
    { }

    public override void Enter()
    {
        EventManager.Instance.TriggerEvent("BuildingDestroyingStart" + _buildingSelfID);
    }

    public override void Exit()
    {
        EventManager.Instance.TriggerEvent("BuildingStateEnd" + _buildingSelfID);
    }

    public override BuildingStateType GetStateType()
    {
        return BuildingStateType.Destroying;
    }
}
/// <summary>
/// 已摧毁状态
/// </summary>
public class BuildingDestroyedState : BuildingStateBase
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="buildingID">建筑ID</param>
    public BuildingDestroyedState(string buildingID) : base(buildingID)
    { }

    public override void Enter()
    {
        EventManager.Instance.TriggerEvent("BuildingDestroyedStart" + _buildingSelfID);
    }

    public override void Exit()
    {
        EventManager.Instance.TriggerEvent("BuildingStateEnd" + _buildingSelfID);
    }

    public override BuildingStateType GetStateType()
    {
        return BuildingStateType.Destroyed;
    }
}
#endregion

#region 建筑状态机
/// <summary>
/// 建筑状态机
/// </summary>
public class BuildingStateMachine
{
    #region 字段

    // 建筑ID
    private string _buildingSelfID;

    // 当前状态
    private BuildingStateBase currentState;

    #endregion
    #region 构造函数
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="buildingID">建筑ID</param>
    public BuildingStateMachine(string buildingID)
    {
        _buildingSelfID = buildingID;
    }
    #endregion

    #region 公共方法
    /// <summary>
    /// 获取当前状态枚举
    /// </summary>
    /// <returns>当前状态的枚举值</returns>
    public BuildingStateType GetCurrentStateType()
    {
        if (currentState == null)
        {
            Debug.LogWarning("BuildingStateMachine: 当前状态为null，返回默认状态");
            return BuildingStateType.Normal;
        }
        return currentState.GetStateType();
    }

    /// <summary>
    /// 更新状态数据
    /// </summary>
    public void UpdateState(int state)
    {
        // 获取建筑新状态
        BuildingStateType newStateType = (BuildingStateType)state;
        // 如果当前没有状态或者状态发生了变化，则切换状态
        if (currentState == null || currentState.GetStateType() != newStateType)
        {
            ChangeState(CreateState(newStateType));
        }
    }
    #endregion

    #region 私有方法
    /// <summary>
    /// 创建状态实例
    /// </summary>
    /// <param name="stateType">状态类型</param>
    /// <returns>状态实例</returns>
    private BuildingStateBase CreateState(BuildingStateType stateType)
    {
        switch (stateType)
        {
            case BuildingStateType.Building:
                return new BuildingBuildingState(_buildingSelfID);
            case BuildingStateType.Normal:
                return new BuildingNormalState(_buildingSelfID);
            case BuildingStateType.Upgrading:
                return new BuildingUpgradingState(_buildingSelfID);
            case BuildingStateType.Destroying:
                return new BuildingDestroyingState(_buildingSelfID);
            case BuildingStateType.Destroyed:
                return new BuildingDestroyedState(_buildingSelfID);
            default:
                Debug.LogWarning($"建筑 [{_buildingSelfID}] 存在未知状态：{(int)stateType}");
                return new BuildingNormalState(_buildingSelfID);
        }
    }

    /// <summary>
    /// 切换状态
    /// </summary>
    /// <param name="newState">新状态</param>
    private void ChangeState(BuildingStateBase newState)
    {
        // 退出当前状态
        if (currentState != null)
        {
            currentState.Exit();
        }
        // 进入新状态
        currentState = newState;
        if (currentState != null)
        {
            currentState.Enter();
        }
    }
    #endregion
}
#endregion
