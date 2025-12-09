using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoSingleton<GameManager>
{
    [Header("单例")]
    [SerializeField] private ResourceManager _resourceManager;
    [Header("核心管理器")]
    [SerializeField] private GameDataSystem _gameDataSystem;
    [SerializeField] private GridManager _gridManager;
    [SerializeField] private IslandManager _islandManager;
    [SerializeField] private BuildingManager _buildingManager;
    [SerializeField] private BridgeManager _bridgeManager;
    [SerializeField] private NPCManager _npcManager;

    void Start()
    {
        InitializeGame();
    }

    void Update()
    {
        
    }

    /// <summary>
    /// 游戏初始化
    /// </summary>
    private void InitializeGame()
    {
        Debug.Log("=== 游戏初始化开始 ===");
        AutoBindManagers();

        if (_gridManager != null)
        {
            _gridManager.Initialize();
            Debug.Log($"✓ 网格系统初始化完成)");
        }

        if (_islandManager != null)
        {
            List<IslandData> islandDatas = new List<IslandData>()
            {

            };
            _islandManager.Initialize(islandDatas);
            Debug.Log($"✓ 岛屿系统初始化完成)");
        }

        if (_buildingManager != null)
        {
            List<BuildingData> buildingDatas = new List<BuildingData>()
            {
                
            };
            _buildingManager.Initialize(buildingDatas);
            Debug.Log($"✓ 建筑系统初始化完成)");
        }

        if (_bridgeManager != null)
        {
            List<BridgeData> bridgeDatas = new List<BridgeData>()
            {
                
            };
            _bridgeManager.Initialize(bridgeDatas);
            Debug.Log($"✓ 桥梁系统初始化完成)");
        }

        if (_npcManager != null)
        {
            List<NPCData> npcDatas = new List<NPCData>()
            {
                
            };
            _npcManager.Initialize(npcDatas);
            Debug.Log($"✓ NPC系统初始化完成)");
        }
    }

    /// <summary>
    /// 自动查找并绑定管理器
    /// </summary>
    private void AutoBindManagers()
    {
        _resourceManager = ResourceManager.Instance;
        if (_gameDataSystem == null)
            _gameDataSystem = FindObjectOfType<GameDataSystem>();

        if (_gridManager == null)
            _gridManager = FindObjectOfType<GridManager>();

        if (_islandManager == null)
            _islandManager = FindObjectOfType<IslandManager>();

        if (_buildingManager == null)
            _buildingManager = FindObjectOfType<BuildingManager>();

        if (_bridgeManager == null)
            _bridgeManager = FindObjectOfType<BridgeManager>();

        if (_npcManager == null)
            _npcManager = FindObjectOfType<NPCManager>();
    }

    protected override void RegisterEvents()
    {

    }

    protected override void UnregisterEvents()
    {

    }
}
