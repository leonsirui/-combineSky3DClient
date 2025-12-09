using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "IslandConfig", menuName = "Config/IslandConfig")]
public class IslandConfig : ScriptableObject
{
    public List<IslandConfigData> islands = new List<IslandConfigData>();

    // 通过ID获取岛屿数据
    public IslandConfigData GetIslandConfigData(int islandID)
    {
        return islands.Find(island => island.islandID == islandID);
    }
}

[System.Serializable]
public class IslandConfigData
{
    public int islandID;
    public string islandName;
    public Vector3Int size; // 岛屿尺寸
    public string modelPrefabName; // 模型预制体名称
    public int airSpace; // 岛屿空域高度
}