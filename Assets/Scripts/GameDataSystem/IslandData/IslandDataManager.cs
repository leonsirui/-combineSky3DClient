using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 岛屿数据管理器
/// </summary>
public class IslandDataManager
{
    #region 私有字段
    private Dictionary<string, IslandData> _islandDataDict = new Dictionary<string, IslandData>(); // 岛屿数据字典
    #endregion

    #region 公共方法
    /// <summary>
    /// 更新岛屿数据（数据创建、更新时调用，当岛屿数据不存在时会创建新数据）
    /// </summary>
    /// <param name="islandData">岛屿数据</param>
    public void UpdateIslandData(IslandData islandData)
    {
        if (_islandDataDict.TryGetValue(islandData.ID, out var oldIslandData))
        {
            // 使用新的UpdateData方法更新数据
            oldIslandData.UpdateData(islandData);
            EventManager.Instance.TriggerEvent("IslandDataChanged" + islandData.ID);
        }
        else
        {
            Debug.LogError($"更新岛屿数据时发现岛屿数据不存在：{islandData.ID}");
        }
    }
    
    /// <summary>
    /// 添加岛屿数据
    /// </summary>
    /// <param name="islandData">岛屿数据</param>
    /// <returns>是否添加成功</returns>
    public void AddIslandData(IslandData islandData)
    {
        if (!_islandDataDict.ContainsKey(islandData.ID))
        {
            _islandDataDict[islandData.ID] = islandData;
            EventManager.Instance.TriggerEvent("IslandDataChanged" + islandData.ID);
        }
        else
        {
            Debug.LogError($"新增岛屿数据时发现岛屿数据已存在：{islandData.ID}");
        }
    }
    
    /// <summary>
    /// 删除岛屿数据
    /// </summary>
    /// <param name="islandId">岛屿ID</param>
    public void RemoveIslandData(string islandId)
    {
        if (_islandDataDict.ContainsKey(islandId))
        {
            _islandDataDict.Remove(islandId);
        }
        else
        {
            Debug.LogError($"删除岛屿数据时发现岛屿数据不存在：{islandId}");
        }
    }
    
    /// <summary>
    /// 获取岛屿数据
    /// </summary>
    /// <param name="islandId">岛屿ID</param>
    /// <returns>岛屿数据</returns>
    public IslandData GetIslandData(string islandId)
    {
        if (_islandDataDict.TryGetValue(islandId, out var islandData))
        {
            return islandData;
        }
        else
        {
            Debug.LogError($"获取岛屿数据时发现岛屿数据不存在：{islandId}");
            return null;
        }
    }
    
    /// <summary>
    /// 获取所有岛屿数据
    /// </summary>
    /// <returns>所有岛屿数据的集合</returns>
    public List<IslandData> GetAllIslandData()
    {
        return new List<IslandData>(_islandDataDict.Values);
    }
    #endregion
}
