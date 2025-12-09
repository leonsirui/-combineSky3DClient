using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 游戏数据系统
/// 统一管理所有游戏数据，包括岛屿数据、建筑数据等
/// 提供统一的接口供其他系统访问游戏数据
/// </summary>
public class GameDataSystem : MonoSingleton<GameDataSystem>
{
    #region 公共属性
    public IslandDataManager IslandDataManager;
    public BuildingDataManager BuildingDataManager;
    public BridgeDataManager BridgeDataManager;
    public NPCDataManager NPCDataManager;

    public IslandConfig islandConfig;
    public BuildingConfig buildingConfig;
    public BridgeConfig bridgeConfig;
    #endregion

    #region 初始化
    protected override void Awake()
    {
        base.Awake();
        // 初始化数据管理器
        IslandDataManager = new IslandDataManager();
        BuildingDataManager = new BuildingDataManager();
        BridgeDataManager = new BridgeDataManager();
        NPCDataManager = new NPCDataManager();
    }
    #endregion

    #region 数据管理方法
    /// <summary>
    /// 获取岛屿数据管理器
    /// </summary>
    /// <returns>岛屿数据管理器</returns>
    public IslandDataManager GetIslandDataManager()
    {
        return IslandDataManager;
    }
    
    /// <summary>
    /// 获取建筑数据管理器
    /// </summary>
    /// <returns>建筑数据管理器</returns>
    public BuildingDataManager GetBuildingDataManager()
    {
        return BuildingDataManager;
    }

    /// <summary>
    /// 获取桥梁数据管理器
    /// </summary>
    /// <returns>桥梁数据管理器</returns>
    public BridgeDataManager GetBridgeDataManager()
    {
        return BridgeDataManager;
    }

    /// <summary>
    /// 获取NPC数据管理器
    /// </summary>
    /// <returns>NPC数据管理器</returns>
    public NPCDataManager GetNPCDataManager()
    {
        return NPCDataManager;
    }
    #endregion

    #region 事件管理
    /// <summary>
    /// 注册事件
    /// </summary>
    protected override void RegisterEvents()
    {

    }

    /// <summary>
    /// 注销事件
    /// </summary>
    protected override void UnregisterEvents()
    {

    }
    #endregion
}
