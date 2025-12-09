using UnityEngine;

#region NPC状态枚举
/// <summary>
/// NPC状态枚举
/// </summary>
public enum NPCStateType
{
    Idle = 0,     // 空闲
    Pathfinding = 1,       // 寻路中
    Destroy = 2,           // 销毁中
}
#endregion

#region NPC状态类
/// <summary>
/// NPC状态基类
/// </summary>
public abstract class NPCStateBase
{
    protected string _npcSelfID;// NPCID

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="npcID">NPCID</param>
    public NPCStateBase(string npcID)
    {
        _npcSelfID = npcID;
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
    public abstract NPCStateType GetStateType();
}
/// <summary>
/// 空闲中状态
/// </summary>
public class NPCIdleState : NPCStateBase
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="npcID">NPCID</param>
    public NPCIdleState(string npcID) : base(npcID)
    { }

    public override void Enter()
    {
        EventManager.Instance.TriggerEvent("NPCIdleStart" + _npcSelfID);
    }

    public override void Exit()
    {
        EventManager.Instance.TriggerEvent("NPCStateEnd" + _npcSelfID);
    }

    public override NPCStateType GetStateType()
    {
        return NPCStateType.Idle;
    }
}
/// <summary>
/// 寻路中状态
/// </summary>
public class NPCPathfindingState : NPCStateBase
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="npcID">NPCID</param>
    public NPCPathfindingState(string npcID) : base(npcID)
    { }

    public override void Enter()
    {
        EventManager.Instance.TriggerEvent("NPCPathfindingStart" + _npcSelfID);
    }

    public override void Exit()
    {
        EventManager.Instance.TriggerEvent("NPCStateEnd" + _npcSelfID);
    }

    public override NPCStateType GetStateType()
    {
        return NPCStateType.Pathfinding;
    }
}
/// <summary>
/// 销毁中状态
/// </summary>
public class NPCDestroyState : NPCStateBase
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="npcID">NPCID</param>
    public NPCDestroyState(string npcID) : base(npcID)
    { }

    public override void Enter()
    {
        EventManager.Instance.TriggerEvent("NPCDestroyStart" + _npcSelfID);
    }

    public override void Exit()
    {
        EventManager.Instance.TriggerEvent("NPCStateEnd" + _npcSelfID);
    }

    public override NPCStateType GetStateType()
    {
        return NPCStateType.Destroy;
    }
}
#endregion

#region NPC状态机
/// <summary>
/// NPC状态机
/// </summary>
public class NPCStateMachine
{
    #region 字段

    // NPCID
    private string _npcSelfID;

    // 当前状态
    private NPCStateBase currentState;

    #endregion
    #region 构造函数
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="npcID">NPCID</param>
    public NPCStateMachine(string npcID)
    {
        _npcSelfID = npcID;
    }
    #endregion

    #region 公共方法
    /// <summary>
    /// 获取当前状态枚举
    /// </summary>
    /// <returns>当前状态的枚举值</returns>
    public NPCStateType GetCurrentStateType()
    {
        if (currentState == null)
        {
            Debug.LogWarning("NPCStateMachine: 当前状态为null，返回默认状态");
            return NPCStateType.Idle;
        }
        return currentState.GetStateType();
    }

    /// <summary>
    /// 更新状态数据
    /// </summary>
    public void UpdateState(int state)
    {
        // 获取NPC新状态
        NPCStateType newStateType = (NPCStateType)state;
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
    private NPCStateBase CreateState(NPCStateType stateType)
    {
        switch (stateType)
        {
            case NPCStateType.Idle:
                return new NPCIdleState(_npcSelfID);
            case NPCStateType.Pathfinding:
                return new NPCPathfindingState(_npcSelfID);
            case NPCStateType.Destroy:
                return new NPCDestroyState(_npcSelfID);
            default:
                Debug.LogWarning($"NPC [{_npcSelfID}] 存在未知状态：{(int)stateType}");
                return new NPCIdleState(_npcSelfID);
        }
    }

    /// <summary>
    /// 切换状态
    /// </summary>
    /// <param name="newState">新状态</param>
    private void ChangeState(NPCStateBase newState)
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
