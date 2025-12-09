using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "BuildingConfig", menuName = "Config/BuildingConfig")]
public class BuildingConfig : ScriptableObject
{
    public List<BuildingConfigData> buildings = new List<BuildingConfigData>();

    // 通过ID获取建筑数据
    public BuildingConfigData GetBuildingConfigData(int buildingID)
    {
        return buildings.Find(building => building.buildingID == buildingID);
    }
}

[System.Serializable]
public class BuildingConfigData
{
    public int buildingID;
    public string buildingName;
    public Vector2Int size; // 建筑尺寸
    public string modelPrefabName; // 模型预制体名称
    public BuildingFunctionType functionType; // 建筑功能类型
}

public enum BuildingFunctionType
{
    None,
    Airport,
    Shop,
}
