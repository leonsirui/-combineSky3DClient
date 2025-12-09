using UnityEngine;

public class GridData
{
    #region 属性及构造函数
    // 网格类型
    public GridType GridType { get; private set; }
    // 网格ID
    public string IslandID { get; private set; }
    // 建筑ID
    public string BuildingID { get; private set; }
    // 网格位置
    public Vector3 GridPosition { get; private set; }
    // 是否可移动
    public bool IsMovable { get; private set; }
    // 是否可建造
    public bool IsBuildable { get; private set; }
    // 构造函数
    public GridData(Vector3 pos)
    {
        GridType = GridType.Space;
        IslandID = string.Empty;
        BuildingID = string.Empty;
        GridPosition = pos;
        IsMovable = false;
        IsBuildable = false;
    }
    #endregion

    /// <summary>
    /// 设置网格信息
    /// </summary>
    /// <param name="gridType"></param>
    /// <param name="islandID"></param>
    public void SetGridInfo(GridType gridType, string islandID)
    {
        GridType = gridType;
        IslandID = islandID;
    }

    /// <summary>
    /// 设置地表信息
    /// </summary>
    /// <param name="isMovable"></param>
    /// <param name="isBuildable"></param>
    public void SetGroundInfo(bool isMovable, bool isBuildable)
    {
        IsMovable = isMovable;
        IsBuildable = isBuildable;
    }

    /// <summary>
    /// 设置建筑信息
    /// </summary>
    /// <param name="buildingID"></param>
    public void SetBuildingInfo(string buildingID)
    {
        if(buildingID == string.Empty)
        {
            BuildingID = string.Empty;
        }
        if(IsBuildable)
        {
            BuildingID = buildingID;
        }
    }
    /// <summary>
    /// 设置桥梁信息
    /// </summary>
    /// <param name="bridgeID"></param>
    public void SetBridgeInfo(string bridgeID)
    {
        if(bridgeID == string.Empty)
        {
            BuildingID = string.Empty;
            GridType = GridType.Space;
            IsMovable = false;
        }
        else
        {
            BuildingID = bridgeID;
            GridType = GridType.PublicBridge;
            IsMovable = true;
        }
    }
}
public enum GridType
{
    Island, IslandAirspace, PublicBridge, PrivateBridge, Space
}
