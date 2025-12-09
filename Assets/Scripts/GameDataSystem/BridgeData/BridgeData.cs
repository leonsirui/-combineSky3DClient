using UnityEngine;

/// <summary>
/// 桥梁数据
/// </summary>
public class BridgeData
{
    #region 属性
    public string ID { get; private set; } // 桥梁唯一ID
    public int BridgeID { get; private set; } // 桥梁配置ID
    public int PosX { get; private set; } // X坐标
    public int PosY { get; private set; } // Y坐标
    public int PosZ { get; private set; } // Z坐标
    public int Toward { get; private set; } // 桥梁朝向（0=正北，1=正东，2=正南，3=正西）
    public string ModelPrefabName { get; private set; } // 桥梁模型预制体名称
    public Vector3Int Position => new Vector3Int(PosX, PosY, PosZ); // 获取桥梁的位置向量
    #endregion

    #region 构造函数
    /// <summary>
    /// 桥梁数据构造函数
    /// </summary>
    /// <param name="id">桥梁唯一ID</param>
    /// <param name="bridgeId">桥梁配置ID</param>
    /// <param name="posX">X坐标</param>
    /// <param name="posY">Y坐标</param>
    /// <param name="posZ">Z坐标</param>
    /// <param name="toward">桥梁朝向（0=正北，1=正东，2=正南，3=正西）</param>
    /// <param name="modelPrefabName">桥梁模型预制体名称</param>
    public BridgeData(string id, int bridgeId, int posX, int posY, int posZ, int toward, string modelPrefabName)
    {
        ID = id;
        BridgeID = bridgeId;
        PosX = posX;
        PosY = posY;
        PosZ = posZ;
        Toward = toward;
        ModelPrefabName = modelPrefabName;
    }
    #endregion

    #region 公共方法
    /// <summary>
    /// 更新桥梁数据
    /// </summary>
    /// <param name="newData">新的桥梁数据</param>
    public void UpdateData(BridgeData newData)
    {
        BridgeID = newData.BridgeID;
        PosX = newData.PosX;
        PosY = newData.PosY;
        PosZ = newData.PosZ;
        Toward = newData.Toward;
        ModelPrefabName = newData.ModelPrefabName;
    }
    #endregion
}