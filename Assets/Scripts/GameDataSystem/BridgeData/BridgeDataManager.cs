using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 桥梁数据管理器
/// </summary>
public class BridgeDataManager
{
    #region 私有字段
    private Dictionary<string, BridgeData> _bridgeDatas = new Dictionary<string, BridgeData>();
    #endregion

    #region 公共方法
    /// <summary>
    /// 更新桥梁数据（数据创建、更新时调用，当桥梁数据不存在时会创建新数据）
    /// </summary>
    /// <param name="bridgeData">桥梁数据</param>
    public void UpdateBridgeData(BridgeData bridgeData)
    {
        if (_bridgeDatas.TryGetValue(bridgeData.ID, out var oldBridgeData))
        {
            // 使用新的UpdateData方法更新数据
            oldBridgeData.UpdateData(bridgeData);
            EventManager.Instance.TriggerEvent("BridgeDataChanged" + bridgeData.ID);
        }
        else
        {
            Debug.LogError($"更新桥梁数据时发现桥梁数据不存在：{bridgeData.ID}");
        }
    }

    /// <summary>
    /// 添加桥梁数据
    /// </summary>
    /// <param name="bridgeData">桥梁数据</param>
    /// <returns>是否添加成功</returns>
    public void AddBridgeData(BridgeData bridgeData)
    {
        if (!_bridgeDatas.ContainsKey(bridgeData.ID))
        {
            _bridgeDatas[bridgeData.ID] = bridgeData;
            EventManager.Instance.TriggerEvent("BridgeDataChanged" + bridgeData.ID);
        }
        else
        {
            Debug.LogError($"新增桥梁数据时发现桥梁数据已存在：{bridgeData.ID}");
        }
    }

    /// <summary>
    /// 删除桥梁数据
    /// </summary>
    /// <param name="bridgeId">桥梁ID</param>
    public void RemoveBridgeData(string bridgeId)
    {
        if (_bridgeDatas.ContainsKey(bridgeId))
        {
            _bridgeDatas.Remove(bridgeId);
        }
        else
        {
            Debug.LogError($"删除桥梁数据时发现桥梁数据不存在：{bridgeId}");
        }
    }

    /// <summary>
    /// 获取桥梁数据
    /// </summary>
    /// <param name="bridgeId">桥梁ID</param>
    /// <returns>桥梁数据</returns>
    public BridgeData GetBridgeData(string bridgeId)
    {
        if (_bridgeDatas.TryGetValue(bridgeId, out var bridgeData))
        {
            return bridgeData;
        }
        else
        {
            Debug.LogError($"获取桥梁数据时发现桥梁数据不存在：{bridgeId}");
            return null;
        }
    }

    /// <summary>
    /// 获取所有桥梁数据
    /// </summary>
    /// <returns>所有桥梁数据的集合</returns>
    public List<BridgeData> GetAllBridgeData()
    {
        return new List<BridgeData>(_bridgeDatas.Values);
    }
    #endregion
}