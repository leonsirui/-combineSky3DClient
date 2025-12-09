using UnityEngine;

/// <summary>
/// NPC数据模型
/// </summary>
public class NPCData
{
    #region 属性
    public string ID { get; private set; } // NPC唯一ID
    public int BuildingID { get; private set; } // NPC模板ID
    public int PosX { get; private set; } // X坐标
    public int PosY { get; private set; } // Y坐标
    public int PosZ { get; private set; } // Z坐标
    public int State { get; private set; } // NPC状态
    public string ModelName { get; private set; } // NPC模型名称
    public Vector3Int Position => new Vector3Int(PosX, PosY, PosZ); // 获取NPC的位置向量
    #endregion

    #region 构造函数
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="id">NPC唯一ID</param>
    /// <param name="buildingID">NPC模板ID</param>
    /// <param name="posX">X坐标</param>
    /// <param name="posY">Y坐标</param>
    /// <param name="posZ">Z坐标</param>
    /// <param name="state">NPC状态</param>
    /// <param name="modelName">NPC模型名称</param>
    public NPCData(string id, int posX, int posY, int posZ, int state, string modelName)
    {
        ID = id;
        PosX = posX;
        PosY = posY;
        PosZ = posZ;
        State = state;
        ModelName = modelName;
    }
    #endregion

    #region 公共方法
    /// <summary>
    /// 更新NPC数据
    /// </summary>
    /// <param name="newData">新的NPC数据</param>
    public void UpdateData(NPCData newData)
    {
        BuildingID = newData.BuildingID;
        PosX = newData.PosX;
        PosY = newData.PosY;
        PosZ = newData.PosZ;
        State = newData.State;
        ModelName = newData.ModelName;
    }
    /// <summary>
    /// 更新NPC数据
    /// </summary>
    /// <param name="newData">新的NPC数据</param>
    public void UpdateData(int state)
    {
        State = state;
    }
    #endregion
}
