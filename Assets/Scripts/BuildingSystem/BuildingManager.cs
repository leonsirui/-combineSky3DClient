using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingManager : MonoSingleton<BuildingManager>
{
    #region 私有字段
    [SerializeField] private Dictionary<string, BuildingController> _buildingControllers;// 建筑控制器字典，键为建筑ID，值为建筑控制器
    [SerializeField] private string _clickedBuildingID; // 当前点击的建筑ID
    #endregion

    #region 初始化及生命周期方法
    /// <summary>
    /// 初始化建筑管理器
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        // 初始化数据
        _buildingControllers = new Dictionary<string, BuildingController>();
        _clickedBuildingID = string.Empty;
    }

    /// <summary>
    /// 当建筑管理器被销毁时调用
    /// </summary>
    protected override void OnDestroy()
    {
        base.OnDestroy();
        // 销毁所有建筑
        DestroyAllBuilding();
        // 清空字典
        _buildingControllers.Clear();
    }

    /// <summary>
    /// 加载建筑管理器
    /// </summary>
    public void Initialize(List<BuildingData> buildingDatas)
    {
        base.Initialize();
        UpdateBuilding(buildingDatas);
    }

    /// <summary>
    /// 更新建筑（更新或创建时外部调用，内部会根据建筑ID判断是否存在，不存在则创建，存在则更新）
    /// </summary>
    /// <param name="buildingDatas">建筑数据列表</param>
    public void UpdateBuilding(List<BuildingData> buildingDatas)
    {
        foreach (BuildingData buildingData in buildingDatas)
        {
            // 检查建筑是否已存在
            if (_buildingControllers.TryGetValue(buildingData.ID, out BuildingController buildingController))
            {
                // 更新建筑数据
                GameDataSystem.Instance.GetBuildingDataManager().UpdateBuildingData(buildingData);
            }
            else
            {
                // 创建新建筑
                CreateBuilding(buildingData);
            }
        }
    }
    #endregion

    #region 公共方法
    /// <summary>
    /// 通过ID获取建筑控制器
    /// </summary>
    /// <param name="buildingSelfID">建筑自身ID</param>
    /// <returns>建筑控制器</returns>
    public BuildingController GetBuildingController(string buildingSelfID)
    {
        if (_buildingControllers.TryGetValue(buildingSelfID, out BuildingController buildingController))
        {
            return buildingController;
        }
        else
        {
            Debug.LogWarning($"未找到建筑: ID={buildingSelfID}");
            return null;
        }
    }
    
    /// <summary>
    /// 获取根节点
    /// </summary>
    /// <returns>根节点</returns>
    public Transform GetRoot()
    {
        return transform;
    }
    #endregion

    #region 私有方法
    /// <summary>
    /// 创建建筑（在更新建筑数据发现建筑不存在时被调用）
    /// </summary>
    /// <param name="buildingData">建筑数据</param>
    private void CreateBuilding(BuildingData buildingData)
    {
        // 注册建筑网格
        if (GridManager.Instance.RegisterBuilding(buildingData))
        {
            // 初始化建筑控制器
            BuildingController buildingController = new BuildingController(buildingData);
            // 添加到管理列表
            _buildingControllers[buildingData.ID] = buildingController;
        }
    }

    /// <summary>
    /// 销毁指定建筑
    /// </summary>
    /// <param name="buildingID">要销毁的建筑ID</param>
    private void DestroyBuilding(string buildingID)
    {
        if (_buildingControllers.TryGetValue(buildingID, out BuildingController buildingController))
        {
            // 如果当前点击的建筑是要销毁的建筑，清空点击状态
            if (_clickedBuildingID == buildingID)
            {
                _clickedBuildingID = string.Empty;
            }
            // 检查GridManager和GameDataSystem单例是否存在
            if (GridManager.Instance != null && GameDataSystem.Instance != null)
            {
                // 获取建筑数据
                BuildingData buildingData = GameDataSystem.Instance.GetBuildingDataManager().GetBuildingData(buildingID);
                
                // 销毁建筑网格（只有在建筑数据不为null时才尝试注销）
                if (buildingData != null && GridManager.Instance.UnregisterBuilding(buildingData))
                {
                    // 销毁建筑控制器
                    buildingController.Destroy();
                    // 从字典中移除
                    _buildingControllers.Remove(buildingID);
                }
                else
                {
                    Debug.LogWarning($"尝试销毁不存在的建筑网格: ID={buildingID}");
                    // 即使网格注销失败，仍然销毁控制器并移除引用
                    buildingController.Destroy();
                    _buildingControllers.Remove(buildingID);
                }
            }
            else
            {
                // 如果单例已经被销毁，直接销毁控制器并移除引用
                Debug.LogWarning($"单例对象已销毁，无法注销建筑网格: ID={buildingID}");
                buildingController.Destroy();
                _buildingControllers.Remove(buildingID);
            }
        }
        else
        {
            Debug.LogWarning($"尝试销毁不存在的建筑: ID={buildingID}");
        }
    }

    /// <summary>
    /// 销毁全部建筑
    /// </summary>
    private void DestroyAllBuilding()
    {
        // 检查_buildingControllers是否为null
        if (_buildingControllers != null)
        {
            // 获取所有建筑ID的副本，避免在遍历时修改集合
            List<string> buildingIDs = new List<string>(_buildingControllers.Keys);
            // 遍历所有建筑ID并销毁
            foreach (string buildingID in buildingIDs)
            {
                try
                {
                    DestroyBuilding(buildingID);
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"销毁建筑时发生异常: ID={buildingID}, 异常={e.Message}");
                    // 即使发生异常，也继续处理其他建筑
                }
            }
        }
        // 清空点击状态
        _clickedBuildingID = string.Empty;
    }
    #endregion

    #region 事件监听方法
    /// <summary>
    /// 注册事件监听
    /// </summary>
    protected override void RegisterEvents()
    {
        EventManager.Instance.AddListener<string>("ClickedBuilding", OnBuildingClicked);
        EventManager.Instance.AddListener<string>("BuildingDestroyed", OnBuildingDestroyed);
    }
    /// <summary>
    /// 注销事件监听
    /// </summary>
    protected override void UnregisterEvents()
    {
        EventManager.Instance.RemoveListener<string>("ClickedBuilding", OnBuildingClicked);
        EventManager.Instance.RemoveListener<string>("BuildingDestroyed", OnBuildingDestroyed);
    }

    /// <summary>
    /// 处理建筑点击事件
    /// </summary>
    /// <param name="islandID">点击的建筑ID</param>
    private void OnBuildingClicked(string buildingID)
    {
        
    }

    /// <summary>
    /// 处理建筑销毁事件
    /// </summary>
    /// <param name="islandID">销毁的建筑ID</param>
    private void OnBuildingDestroyed(string buildingID)
    {
        
    }
    #endregion
}
