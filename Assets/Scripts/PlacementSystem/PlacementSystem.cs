using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 放置系统 - 负责处理模型放置的预览和验证
/// </summary>
public class PlacementSystem : MonoBehaviour
{
    #region 字段
    [Header("视觉反馈设置")]
    [Tooltip("有效位置材质")]
    [SerializeField] private Material _validPlacementMaterial;
    [Tooltip("无效位置材质")]
    [SerializeField] private Material _invalidPlacementMaterial;

    [Header("放置物体数据")]
    [Tooltip("是否正在放置模式")]
    [SerializeField] private bool _isPlacementActive = false;
    [Tooltip("当前预览模型")]
    [SerializeField] private GameObject _currentPreviewModel;
    [Tooltip("当前预览模型渲染组件")]
    [SerializeField] private Renderer _currentPreviewRenderer;
    [Tooltip("放置物体类型")]
    [SerializeField] private PlacementType _currentPlacementType;
    [Tooltip("放置物体模板ID")]
    [SerializeField] private int _currentObjectID;
    [Tooltip("放置网格坐标")]
    [SerializeField] private Vector3Int _currentGridPosition;
    [Tooltip("放置高度")]
    [SerializeField] private int _currentHeight = 4;
    [Tooltip("当前放置位置是否有效")]
    [SerializeField] private bool _isCurrentPlacementValid = false;
    #endregion

    #region 生命周期方法
    private void Awake()
    {
        RegisterEvents();
    }

    private void Update()
    {
        if (_isPlacementActive && Input.GetKeyDown(KeyCode.Space))
        {
            TriggerPlacement();
        }
    }

    private void OnDestroy()
    {
        UnregisterEvents();
        ClearPreview();
    }
    #endregion

    #region 公共方法
    /// <summary>
    /// 触发放置的方法
    /// </summary>
    public void TriggerPlacement()
    {
        if (!_isCurrentPlacementValid)
        {
            Debug.Log("当前放置位置无效");
            return;
        }
        
        string randomID = Random.Range(1000, 9999).ToString();
        switch (_currentPlacementType)
        {
            case PlacementType.Island:
                //获取岛屿配置数据
                IslandConfigData islandConfigData = GameDataSystem.Instance.islandConfig.GetIslandConfigData(_currentObjectID);
                // 计算实际放置位置
                Vector3Int islandPosition = new Vector3Int(
                    _currentGridPosition.x - CalculateOffset(islandConfigData.size.x),
                    _currentHeight,
                    _currentGridPosition.z - CalculateOffset(islandConfigData.size.z)
                );
                // 触发放置
                List<IslandData> islandDatas = new List<IslandData>()
                {
                    new IslandData(randomID, _currentObjectID, 0, islandPosition.x, islandPosition.y, islandPosition.z,
                         islandConfigData.size.x, islandConfigData.size.y, islandConfigData.size.z,
                         islandConfigData.airSpace, 1, 0, islandConfigData.modelPrefabName),
                };
                IslandManager.Instance.UpdateIsland(islandDatas);
                break;
            case PlacementType.Building:
                //获取建筑配置数据
                BuildingConfigData buildingConfigData = GameDataSystem.Instance.buildingConfig.GetBuildingConfigData(_currentObjectID);
                // 计算实际放置位置（考虑偏移）
                Vector3Int buildingPosition = new Vector3Int(
                    _currentGridPosition.x - CalculateOffset(buildingConfigData.size.x),
                    _currentGridPosition.y,
                    _currentGridPosition.z - CalculateOffset(buildingConfigData.size.y)
                );
                // 触发放置
                List<BuildingData> buildingDatas = new List<BuildingData>()
                {
                    new BuildingData(randomID, _currentObjectID, 0, buildingPosition.x, buildingPosition.y, buildingPosition.z,
                                    buildingConfigData.size.x, buildingConfigData.size.y,
                                    1, 0, buildingConfigData.modelPrefabName, buildingConfigData.functionType),
                };
                BuildingManager.Instance.UpdateBuilding(buildingDatas);
                break;
            case PlacementType.Bridge:
                //获取桥梁配置数据
                BridgeConfigData bridgeConfigData = GameDataSystem.Instance.bridgeConfig.GetBridgeConfigData(_currentObjectID);
                // 触发放置
                List<BridgeData> bridgeDatas = new List<BridgeData>()
                {
                    new BridgeData(randomID, _currentObjectID, _currentGridPosition.x, _currentGridPosition.y, _currentGridPosition.z,
                                    1, bridgeConfigData.modelPrefabName),
                };
                BridgeManager.Instance.UpdateBridge(bridgeDatas);
                break;
            default:
                Debug.LogWarning($"未知的放置类型: {_currentPlacementType}");
                break;
        }
        // 重置放置状态
        ClearPreview();
    }
    #endregion

    #region 私有方法
    /// <summary>
    /// 创建预览
    /// </summary>
    private void CreatePreview(PlacementType placementType, int objectID)
    {
        _isPlacementActive = true;
        _currentPlacementType = placementType;
        _currentObjectID = objectID;
        _currentHeight = 4;
        string modelPrefabName = _currentPlacementType switch
        {
            PlacementType.Island => GameDataSystem.Instance.islandConfig.GetIslandConfigData(objectID).modelPrefabName,
            PlacementType.Building => GameDataSystem.Instance.buildingConfig.GetBuildingConfigData(objectID).modelPrefabName,
            PlacementType.Bridge => GameDataSystem.Instance.bridgeConfig.GetBridgeConfigData(objectID).modelPrefabName,
            _ => null
        };
        _currentPreviewModel = ResourceManager.Instance.GetPrefab(modelPrefabName);
        _currentPreviewRenderer = _currentPreviewModel.GetComponent<Renderer>();
        SetPreviewVisible(false);
    }

    /// <summary>
    /// 清除预览
    /// </summary>
    private void ClearPreview()
    {
        _isPlacementActive = false;
        _currentPlacementType = PlacementType.None;
        _currentObjectID = 0;
        if (_currentPreviewModel != null)
        {
            Destroy(_currentPreviewModel);
            _currentPreviewModel = null;
            _currentPreviewRenderer = null;
        }
        _currentGridPosition = Vector3Int.zero;
        _currentHeight = 4;
        _isCurrentPlacementValid = false;
        EventManager.Instance.TriggerEvent("PlacementClose");
    }
    
    /// <summary>
    /// 更新预览模型
    /// </summary>
    private void UpdatePreview()
    {
        Vector3Int anchorPos = Vector3Int.zero;
        Vector3Int startPos = Vector3Int.zero;
        Vector3Int endPos = Vector3Int.zero;
        Vector3 worldPosition = Vector3.zero;
        switch (_currentPlacementType)
        {
            case PlacementType.Island:
                IslandConfigData islandConfigData = GameDataSystem.Instance.islandConfig.GetIslandConfigData(_currentObjectID);
                if (islandConfigData == null)
                {
                    Debug.LogError($"更新岛屿预览模型时发现岛屿配置数据为空，ID: {_currentObjectID}");
                    return;
                }
                anchorPos = new Vector3Int(_currentGridPosition.x - CalculateOffset(islandConfigData.size.x), _currentGridPosition.y + _currentHeight, _currentGridPosition.z - CalculateOffset(islandConfigData.size.z));
                startPos = new Vector3Int(anchorPos.x, anchorPos.y - islandConfigData.size.y + 1, anchorPos.z);
                endPos = new Vector3Int(anchorPos.x + islandConfigData.size.x - 1, anchorPos.y + islandConfigData.airSpace, anchorPos.z + islandConfigData.size.z - 1);
    
                _isCurrentPlacementValid = GridManager.Instance.IslandBuildableDetection(startPos, endPos);
    
                if (_isCurrentPlacementValid)
                {
                    worldPosition = GridManager.Instance.CalculateBuildingViewCenter(anchorPos, islandConfigData.size);
                }
                else
                {
                    worldPosition = GridManager.Instance.GetWorldPosition(_currentGridPosition + new Vector3Int(0, _currentHeight, 0));
                }
                break;
            case PlacementType.Building:
                BuildingConfigData buildingConfigData = GameDataSystem.Instance.buildingConfig.GetBuildingConfigData(_currentObjectID);
                if (buildingConfigData == null)
                {
                    Debug.LogError($"更新建筑预览模型时发现建筑配置数据为空，ID: {_currentObjectID}");
                    return;
                }
                anchorPos = new Vector3Int(_currentGridPosition.x - CalculateOffset(buildingConfigData.size.x), _currentGridPosition.y, _currentGridPosition.z - CalculateOffset(buildingConfigData.size.y));
                startPos = anchorPos;
                endPos = new Vector3Int(anchorPos.x + buildingConfigData.size.x - 1, _currentGridPosition.y, anchorPos.z + buildingConfigData.size.y - 1);
    
                _isCurrentPlacementValid = GridManager.Instance.BuildingBuildableDetection(startPos, endPos);
    
                if (_isCurrentPlacementValid)
                {
                    worldPosition = GridManager.Instance.CalculateBuildingViewCenter(anchorPos, new Vector3Int(buildingConfigData.size.x, 1, buildingConfigData.size.y));
                }
                else
                {
                    worldPosition = GridManager.Instance.GetWorldPosition(_currentGridPosition);
                }
                break;
            case PlacementType.Bridge:
                BridgeConfigData bridgeConfigData = GameDataSystem.Instance.bridgeConfig.GetBridgeConfigData(_currentObjectID);
                if (bridgeConfigData == null)
                {
                    Debug.LogError($"更新桥梁预览模型时发现桥梁配置数据为空，ID: {_currentObjectID}");
                    return;
                }
                _isCurrentPlacementValid = GridManager.Instance.BridgeBuildableDetection(_currentGridPosition);
                worldPosition = GridManager.Instance.GetWorldPosition(_currentGridPosition);
                break;
    
            default:
                Debug.LogWarning($"未知的放置类型: {_currentPlacementType}");
                return;
        }

        UpdatePreviewPosition(worldPosition);
        UpdatePreviewFeedback();
        SetPreviewVisible(true);
    }

    /// <summary>
    /// 更新预览模型位置
    /// </summary>
    /// <param name="gridPosition">网格坐标位置</param>
    private void UpdatePreviewPosition(Vector3 worldPosition)
    {
        if (_currentPreviewModel == null)
        {
            Debug.LogError("更新预览模型位置时发现预览模型为空");
            return;
        }
        _currentPreviewModel.transform.position = worldPosition;
    }
    
    /// <summary>
    /// 更新预览模型的视觉反馈
    /// </summary>
    private void UpdatePreviewFeedback()
    {
        if (_currentPreviewModel == null || _currentPreviewRenderer == null)
        {
            Debug.LogError("更新预览模型反馈时发现预览模型为空或渲染组件为空");
            return;
        }
        _currentPreviewRenderer.sharedMaterial = _isCurrentPlacementValid ? _validPlacementMaterial : _invalidPlacementMaterial;
    }

    /// <summary>
    /// 设置预览模型可见性
    /// </summary>
    /// <param name="isVisible">是否可见</param>
    private void SetPreviewVisible(bool isVisible)
    {
        if (_currentPreviewModel == null)
        {
            Debug.LogError("设置预览模型可见性时发现预览模型为空");
            return;
        }
        _currentPreviewModel.SetActive(isVisible);
    }

    /// <summary>
    /// 根据尺寸计算偏移量
    /// 奇数尺寸：从中心偏移
    /// 偶数尺寸：偶数减一从中心偏移
    /// </summary>
    /// <param name="dimension">尺寸值（长或宽）</param>
    /// <returns>计算得到的偏移量</returns>
    private int CalculateOffset(int dimension)
    {
        if (dimension % 2 == 1)
        {
            return dimension / 2;
        }
        else
        {
            return (dimension - 1) / 2;
        }
    }
    #endregion

    #region 事件注册与处理
    /// <summary>
    /// 注册事件监听器
    /// </summary>
    private void RegisterEvents()
    {
        // 注册放置位置更新事件
        EventManager.Instance.AddListener<Vector3Int>("PlacementPositionUpdate", OnPlacementUpdate);
        // 注册放置开始事件
        EventManager.Instance.AddListener<PlacementType, int>("PlacementStart", OnPlacementStart);
        // 注册放置结束事件
        EventManager.Instance.AddListener("PlacementEnd", OnPlacementEnd);
    }

    /// <summary>
    /// 注销事件监听器
    /// </summary>
    private void UnregisterEvents()
    {
        // 注销放置位置更新事件
        EventManager.Instance.RemoveListener<Vector3Int>("PlacementPositionUpdate", OnPlacementUpdate);
        // 注销放置开始事件
        EventManager.Instance.RemoveListener<PlacementType, int>("PlacementStart", OnPlacementStart);
        // 注销放置结束事件
        EventManager.Instance.RemoveListener("PlacementEnd", OnPlacementEnd);
    }

    /// <summary>
    /// 处理放置更新事件
    /// </summary>
    /// <param name="gridPosition">更新的网格坐标位置</param>
    private void OnPlacementUpdate(Vector3Int gridPosition)
    {
        _currentGridPosition = gridPosition;
        UpdatePreview();
    }

    /// <summary>
    /// 处理放置开始事件
    /// </summary>
    /// <param name="placementType">放置类型（岛屿或建筑）</param>
    /// <param name="objectID">要放置的对象ID</param>
    private void OnPlacementStart(PlacementType placementType, int objectID)
    {
        if (!GridManager.Instance.HasBuildablePosition(placementType))
        {
            Debug.Log($"建造{placementType}时发现无可用位置");
            return;
        }
        CreatePreview(placementType, objectID);
        switch (placementType)
        {
            case PlacementType.Island:
                EventManager.Instance.TriggerEvent("IslandPlacement");
                break;
            case PlacementType.Building:
                EventManager.Instance.TriggerEvent("BuildingPlacement");
                break;
            case PlacementType.Bridge:
                EventManager.Instance.TriggerEvent("BridgePlacement");
                break;
            default:
                Debug.LogWarning($"物体放置系统：未知放置类型");
                break;
        }
    }

    /// <summary>
    /// 处理放置结束事件
    /// </summary>
    private void OnPlacementEnd()
    {
        ClearPreview();
    }
    #endregion
}
public enum PlacementType
{
    None,
    Island,
    Building,
    Bridge
}