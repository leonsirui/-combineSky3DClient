using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirportFunction : BuildingFunction
{
    [Header("机场功能配置")]
    [SerializeField] private int RemainingTourist = 5; // 默认值为5，可以在Inspector中修改

    protected override void OnInitialize()
    {
        StartCoroutine(SpawnNPCCoroutine());
    }

    /// <summary>
    /// 协程：每隔1-3秒创建一个NPC，直到剩余NPC数量为0
    /// </summary>
    /// <returns></returns>
    private IEnumerator SpawnNPCCoroutine()
    {
        // 当剩余NPC数量大于0时，继续创建
        while (RemainingTourist > 0)
        {
            // 创建一个新的NPC
            NPCManager.Instance.UpdateNPC(new List<NPCData>()
            {
                new NPCData(Random.Range(0, 10000).ToString(), // 使用更大的随机数范围避免ID冲突
                            _buildingController.GetBuildingPosition().x,
                            _buildingController.GetBuildingPosition().y,
                            _buildingController.GetBuildingPosition().z,
                            0, "NPC1"),
            });

            // 剩余NPC数量减一
            RemainingTourist--;

            // 随机等待1-3秒
            yield return new WaitForSeconds(Random.Range(1f, 3f));
        }
    }

    protected override void StartFunction()
    {
        
    }

    protected override void StopFunction()
    {
        
    }

    protected override void OnFunctionUpdate()
    {
        
    }

    protected override void OnDemolish()
    {
        
    }
}
