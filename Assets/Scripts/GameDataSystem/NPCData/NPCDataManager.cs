using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// NPC数据管理器
/// </summary>
public class NPCDataManager
{
    #region 私有字段
    private Dictionary<string, NPCData> _npcDataDict = new Dictionary<string, NPCData>(); // NPC数据字典
    #endregion

    #region 公共方法
    /// <summary>
    /// 更新NPC数据（数据创建、更新时调用，当NPC数据不存在时会创建新数据）
    /// </summary>
    /// <param name="npcData">NPC数据</param>
    public void UpdateNPCData(NPCData npcData)
    {
        if (_npcDataDict.TryGetValue(npcData.ID, out var oldNPCData))
        {
            // 使用新的UpdateData方法更新数据
            oldNPCData.UpdateData(npcData);
            EventManager.Instance.TriggerEvent("NPCDataChanged" + npcData.ID);
        }
        else
        {
            Debug.LogError($"更新NPC数据时发现NPC数据不存在：{npcData.ID}");
        }
    }

    /// <summary>
    /// 更新NPC数据（数据创建、更新时调用，当NPC数据不存在时会创建新数据）
    /// </summary>
    /// <param name="npcId">NPCID</param>
    /// <param name="state">新状态</param>
    public void UpdateNPCData(string npcId, int state)
    {
        if (_npcDataDict.TryGetValue(npcId, out var oldNPCData))
        {
            // 使用新的UpdateData方法更新数据
            oldNPCData.UpdateData(state);
            EventManager.Instance.TriggerEvent("NPCDataChanged" + npcId);
        }
        else
        {
            Debug.LogError($"更新NPC数据时发现NPC数据不存在：{npcId}");
        }
    }
    
    /// <summary>
    /// 添加NPC数据
    /// </summary>
    /// <param name="npcData">NPC数据</param>
    /// <returns>是否添加成功</returns>
    public void AddNPCData(NPCData npcData)
    {
        if (!_npcDataDict.ContainsKey(npcData.ID))
        {
            _npcDataDict[npcData.ID] = npcData;
            EventManager.Instance.TriggerEvent("NPCDataChanged" + npcData.ID);
        }
        else
        {
            Debug.LogError($"新增NPC数据时发现NPC数据已存在：{npcData.ID}");
        }
    }
    
    /// <summary>
    /// 删除NPC数据
    /// </summary>
    /// <param name="npcId">NPCID</param>
    public void RemoveNPCData(string npcId)
    {
        if (_npcDataDict.ContainsKey(npcId))
        {
            _npcDataDict.Remove(npcId);
        }
        else
        {
            Debug.LogError($"删除NPC数据时发现NPC数据不存在：{npcId}");
        }
    }

    /// <summary>
    /// 获取NPC数据
    /// </summary>
    /// <param name="npcId">NPCID</param>
    /// <returns>NPC数据</returns>
    public NPCData GetNPCData(string npcId)
    {
        if (_npcDataDict.TryGetValue(npcId, out var npcData))
        {
            return npcData;
        }
        else
        {
            Debug.LogError($"获取NPC数据时发现NPC数据不存在：{npcId}");
            return null;
        }
    }
    
    /// <summary>
    /// 获取所有NPC数据
    /// </summary>
    /// <returns>所有NPC数据的集合</returns>
    public List<NPCData> GetAllNPCData()
    {
        return new List<NPCData>(_npcDataDict.Values);
    }
    #endregion
}
