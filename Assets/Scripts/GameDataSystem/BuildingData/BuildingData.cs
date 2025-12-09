using UnityEngine;

/// <summary>
/// 建筑数据模型
/// 存储单个建筑的数据，包括服务器数据和配置表数据
/// 实现MVC中的Model层，负责数据存储和状态变化通知
/// </summary>
public class BuildingData
{
    #region 属性
    public string ID { get; private set; } // 建筑唯一ID
    public int BuildingID { get; private set; } // 建筑模板ID
    public int Level { get; private set; } // 建筑等级
    public int PosX { get; private set; } // X坐标
    public int PosY { get; private set; } // Y坐标
    public int PosZ { get; private set; } // Z坐标
    public int Length { get; private set; } // 建筑长度
    public int Width { get; private set; } // 建筑宽度
    public int Toward { get; private set; } // 建筑朝向（0=正北，1=正东，2=正南，3=正西）
    public int State { get; private set; } // 建筑状态（0=正常，1=建设中，2=升级中，3=损坏）
    public string ModelName { get; private set; } // 建筑模型名称
    public BuildingFunctionType FunctionType { get; private set; } // 建筑功能类型
    public Vector3Int Position => new Vector3Int(PosX, PosY, PosZ); // 获取建筑的位置向量
    #endregion

    #region 构造函数
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="id">建筑唯一ID</param>
    /// <param name="buildingID">建筑模板ID</param>
    /// <param name="level">建筑等级</param>
    /// <param name="posX">X坐标</param>
    /// <param name="posY">Y坐标</param>
    /// <param name="posZ">Z坐标</param>
    /// <param name="length">建筑长度</param>
    /// <param name="width">建筑宽度</param>
    /// <param name="toward">建筑朝向</param>
    /// <param name="state">建筑状态</param>
    /// <param name="modelName">建筑模型名称</param>
    /// <param name="functionType">建筑功能类型</param>
    public BuildingData(string id, int buildingID, int level, int posX, int posY, int posZ, int length, int width, int toward, int state, string modelName, BuildingFunctionType functionType)
    {
        ID = id;
        BuildingID = buildingID;
        Level = level;
        PosX = posX;
        PosY = posY;
        PosZ = posZ;
        Length = length;
        Width = width;
        Toward = toward;
        State = state;
        ModelName = modelName;
        FunctionType = functionType;
    }
    #endregion
    
    #region 公共方法
    /// <summary>
    /// 更新建筑数据
    /// </summary>
    /// <param name="newData">新的建筑数据</param>
    public void UpdateData(BuildingData newData)
    {
        BuildingID = newData.BuildingID;
        Level = newData.Level;
        PosX = newData.PosX;
        PosY = newData.PosY;
        PosZ = newData.PosZ;
        Length = newData.Length;
        Width = newData.Width;
        Toward = newData.Toward;
        State = newData.State;
        ModelName = newData.ModelName;
        FunctionType = newData.FunctionType;
    }
    #endregion
}
