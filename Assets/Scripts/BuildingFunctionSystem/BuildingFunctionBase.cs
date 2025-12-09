using UnityEngine;

public abstract class BuildingFunction : MonoBehaviour
{
    [Header("功能基础配置")]
    [SerializeField] protected string functionName;
    [SerializeField] protected bool isEnabled = true;

    protected BuildingController _buildingController;

    /// <summary>
    /// 初始化功能模块
    /// </summary>
    public virtual void Initialize(BuildingController buildingController)
    {
        _buildingController = buildingController;
        OnInitialize();
    }

    /// <summary>
    /// 当建筑进入"运行中"状态时调用
    /// </summary>
    public virtual void OnBuildingActive()
    {
        if (isEnabled)
        {
            StartFunction();
        }
    }

    /// <summary>
    /// 当建筑离开"运行中"状态时调用
    /// </summary>
    public virtual void OnBuildingDeactive()
    {
        StopFunction();
    }

    /// <summary>
    /// 当建筑进入"建造中"状态时调用
    /// </summary>
    public virtual void OnBuildingConstruct()
    {
        // 默认不做处理
    }

    /// <summary>
    /// 当建筑进入"拆毁中"状态时调用
    /// </summary>
    public virtual void OnBuildingDemolish()
    {
        StopFunction();
        OnDemolish();
    }

    /// <summary>
    /// 功能的Update逻辑（仅在运行中状态调用）
    /// </summary>
    public virtual void FunctionUpdate()
    {
        if (!isEnabled) return;
        OnFunctionUpdate();
    }

    // ========== 子类需要实现的抽象方法 ==========
    protected abstract void OnInitialize();
    protected abstract void StartFunction();
    protected abstract void StopFunction();
    protected abstract void OnFunctionUpdate();
    protected virtual void OnDemolish() { }

    public string GetFunctionName() => functionName;
}