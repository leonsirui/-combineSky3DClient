using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "BridgeConfig", menuName = "Config/BridgeConfig")]
public class BridgeConfig : ScriptableObject
{
    public List<BridgeConfigData> bridges = new List<BridgeConfigData>();

    // 通过ID获取桥梁数据
    public BridgeConfigData GetBridgeConfigData(int bridgeID)
    {
        return bridges.Find(bridge => bridge.bridgeID == bridgeID);
    }
}

[System.Serializable]
public class BridgeConfigData
{
    public int bridgeID;
    public string bridgeName;
    public string modelPrefabName; // 模型预制体名称
}
