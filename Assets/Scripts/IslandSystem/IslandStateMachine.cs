using UnityEngine;

#region 岛屿状态枚举
/// <summary>
/// 岛屿状态枚举
/// </summary>
public enum IslandStateType
{
    Building = 0,     // 建筑中
    Normal = 1,       // 正常
    Upgrading = 2,    // 升级中
    Destroying = 3,   // 销毁中
    Destroyed = 4     // 已销毁
}
#endregion

#region 岛屿状态类
/// <summary>
/// 岛屿状态基类
/// </summary>
public abstract class IslandStateBase
{
    protected string _islandSelfID;// 岛屿ID

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="islandID">岛屿ID</param>
    public IslandStateBase(string islandID)
    {
        _islandSelfID = islandID;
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
    public abstract IslandStateType GetStateType();
}
/// <summary>
/// 建筑中状态
/// </summary>
public class IslandBuildingState : IslandStateBase
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="islandID">岛屿ID</param>
    public IslandBuildingState(string islandID) : base(islandID)
    { }

    public override void Enter()
    {
        EventManager.Instance.TriggerEvent("IslandBuildingStart" + _islandSelfID);
    }

    public override void Exit()
    {
        EventManager.Instance.TriggerEvent("IslandStateEnd" + _islandSelfID);
    }

    public override IslandStateType GetStateType()
    {
        return IslandStateType.Building;
    }
}
/// <summary>
/// 正常状态
/// </summary>
public class IslandNormalState : IslandStateBase
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="islandID">岛屿ID</param>
    public IslandNormalState(string islandID) : base(islandID)
    { }

    public override void Enter()
    {
        EventManager.Instance.TriggerEvent("IslandNormalStart" + _islandSelfID);
    }

    public override void Exit()
    {
        EventManager.Instance.TriggerEvent("IslandStateEnd" + _islandSelfID);
    }

    public override IslandStateType GetStateType()
    {
        return IslandStateType.Normal;
    }
}
/// <summary>
/// 升级中状态
/// </summary>
public class IslandUpgradingState : IslandStateBase
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="islandID">岛屿ID</param>
    public IslandUpgradingState(string islandID) : base(islandID)
    { }

    public override void Enter()
    {
        EventManager.Instance.TriggerEvent("IslandUpgradingStart" + _islandSelfID);
    }

    public override void Exit()
    {
        EventManager.Instance.TriggerEvent("IslandStateEnd" + _islandSelfID);
    }

    public override IslandStateType GetStateType()
    {
        return IslandStateType.Upgrading;
    }
}
/// <summary>
/// 摧毁中状态
/// </summary>
public class IslandDestroyingState : IslandStateBase
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="islandID">岛屿ID</param>
    public IslandDestroyingState(string islandID) : base(islandID)
    { }

    public override void Enter()
    {
        EventManager.Instance.TriggerEvent("IslandDestroyingStart" + _islandSelfID);
    }

    public override void Exit()
    {
        EventManager.Instance.TriggerEvent("IslandStateEnd" + _islandSelfID);
    }

    public override IslandStateType GetStateType()
    {
        return IslandStateType.Destroying;
    }
}
/// <summary>
/// 已摧毁状态
/// </summary>
public class IslandDestroyedState : IslandStateBase
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="islandID">岛屿ID</param>
    public IslandDestroyedState(string islandID) : base(islandID)
    { }

    public override void Enter()
    {
        EventManager.Instance.TriggerEvent("IslandDestroyedStart" + _islandSelfID);
    }

    public override void Exit()
    {
        EventManager.Instance.TriggerEvent("IslandStateEnd" + _islandSelfID);
    }

    public override IslandStateType GetStateType()
    {
        return IslandStateType.Destroyed;
    }
}
#endregion

#region 岛屿状态机
/// <summary>
/// 岛屿状态机
/// </summary>
public class IslandStateMachine
{
    #region 字段

    // 岛屿ID
    private string _islandSelfID;

    // 当前状态
    private IslandStateBase currentState;

    #endregion
    #region 构造函数
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="islandID">岛屿ID</param>
    public IslandStateMachine(string islandID)
    {
        _islandSelfID = islandID;
    }
    #endregion

    #region 公共方法
    /// <summary>
    /// 获取当前状态枚举
    /// </summary>
    /// <returns>当前状态的枚举值</returns>
    public IslandStateType GetCurrentStateType()
    {
        if (currentState == null)
        {
            Debug.LogWarning("IslandStateMachine: 当前状态为null，返回默认状态");
            return IslandStateType.Normal;
        }
        return currentState.GetStateType();
    }

    /// <summary>
    /// 更新状态数据
    /// </summary>
    public void UpdateState(int state)
    {
        // 获取岛屿新状态
        IslandStateType newStateType = (IslandStateType)state;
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
    private IslandStateBase CreateState(IslandStateType stateType)
    {
        switch (stateType)
        {
            case IslandStateType.Building:
                return new IslandBuildingState(_islandSelfID);
            case IslandStateType.Normal:
                return new IslandNormalState(_islandSelfID);
            case IslandStateType.Upgrading:
                return new IslandUpgradingState(_islandSelfID);
            case IslandStateType.Destroying:
                return new IslandDestroyingState(_islandSelfID);
            case IslandStateType.Destroyed:
                return new IslandDestroyedState(_islandSelfID);
            default:
                Debug.LogWarning($"岛屿 [{_islandSelfID}] 存在未知状态：{(int)stateType}");
                return new IslandNormalState(_islandSelfID);
        }
    }

    /// <summary>
    /// 切换状态
    /// </summary>
    /// <param name="newState">新状态</param>
    private void ChangeState(IslandStateBase newState)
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
