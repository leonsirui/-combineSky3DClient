using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 建筑数据管理器
/// </summary>
public class BuildingDataManager
{
    #region 私有字段
    private Dictionary<string, BuildingData> _buildingDataDict = new Dictionary<string, BuildingData>(); // 建筑数据字典
    #endregion
    
    #region 公共方法
    /// <summary>
    /// 更新建筑数据（数据创建、更新时调用，当建筑数据不存在时会创建新数据）
    /// </summary>
    /// <param name="buildingData">建筑数据</param>
    public void UpdateBuildingData(BuildingData buildingData)
    {
        if (_buildingDataDict.TryGetValue(buildingData.ID, out var oldBuildingData))
        {
            // 使用新的UpdateData方法更新数据
            oldBuildingData.UpdateData(buildingData);
            EventManager.Instance.TriggerEvent("BuildingDataChanged" + buildingData.ID);
        }
        else
        {
            Debug.LogError($"更新建筑数据时发现建筑数据不存在：{buildingData.ID}");
        }
    }
    
    /// <summary>
    /// 添加建筑数据
    /// </summary>
    /// <param name="buildingData">建筑数据</param>
    /// <returns>是否添加成功</returns>
    public void AddBuildingData(BuildingData buildingData)
    {
        if (!_buildingDataDict.ContainsKey(buildingData.ID))
        {
            _buildingDataDict[buildingData.ID] = buildingData;
            EventManager.Instance.TriggerEvent("BuildingDataChanged" + buildingData.ID);
        }
        else
        {
            Debug.LogError($"新增建筑数据时发现建筑数据已存在：{buildingData.ID}");
        }
    }
    
    /// <summary>
    /// 删除建筑数据
    /// </summary>
    /// <param name="buildingId">建筑ID</param>
    public void RemoveBuildingData(string buildingId)
    {
        if (_buildingDataDict.ContainsKey(buildingId))
        {
            _buildingDataDict.Remove(buildingId);
        }
        else
        {
            Debug.LogError($"删除建筑数据时发现建筑数据不存在：{buildingId}");
        }
    }

    /// <summary>
    /// 获取建筑数据
    /// </summary>
    /// <param name="buildingId">建筑ID</param>
    /// <returns>建筑数据</returns>
    public BuildingData GetBuildingData(string buildingId)
    {
        if (_buildingDataDict.TryGetValue(buildingId, out var buildingData))
        {
            return buildingData;
        }
        else
        {
            Debug.LogError($"获取建筑数据时发现建筑数据不存在：{buildingId}");
            return null;
        }
    }
    
    /// <summary>
    /// 获取所有建筑数据
    /// </summary>
    /// <returns>所有建筑数据的集合</returns>
    public List<BuildingData> GetAllBuildingData()
    {
        return new List<BuildingData>(_buildingDataDict.Values);
    }
    #endregion
}
