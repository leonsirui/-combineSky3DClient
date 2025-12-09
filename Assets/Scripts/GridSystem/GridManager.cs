using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class GridManager : MonoSingleton<GridManager>
{
    public int _gridWidth = 100; // 网格宽度（X轴方向的格子数量）
    public int _gridLength = 100; // 网格长度（Z轴方向的格子数量）
    public float _cellSize = 2.0f; // 格子大小（每个位置之间的间距）
    public int _heightLevels = 15; // 高度层数
    public GameObject gridViewPrefab; // 网格视图预制体
    private Dictionary<Vector3Int, GridData> _gridDatas; //使用字典存储所有格子位置，键为三维逻辑坐标，值为GridData
    private Dictionary<Vector2Int, GridView> _gridViews; //使用字典存储最低层网格视图，键为二维逻辑坐标，值为GridView
    private Dictionary<string, List<GridView>> _islandGridViews; //使用字典存储所有岛屿数据，键为岛屿ID，值为岛屿GridView列表
    private List<GridView> _bridgeHintGridViews = new List<GridView>(); // 桥接提示网格视图列表

    [Header("性能设置")]
    public int _cellsPerFrame = 100; // 每帧处理的格子数量，控制加载速度
    private bool _isGridInitialized = false; // 网格是否初始化完成

    // 加载进度相关
    public float GridLoadingProgress { get; private set; } = 0f; // 网格视图加载进度 (0-1)

    #region 初始化及生命周期方法
    /// <summary>
    /// 自身初始化
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        // 初始化字典
        _gridDatas = new Dictionary<Vector3Int, GridData>();
        _gridViews = new Dictionary<Vector2Int, GridView>();
        _islandGridViews = new Dictionary<string, List<GridView>>();
    }
    /// <summary>
    /// 初始化网格系统
    /// </summary>
    public override void Initialize()
    {
        base.Initialize();
        // 1. 先同步创建网格数据
        InitializeGridData();
        // 2. 再同步加载GridView
        InitializeGridViews();
        Debug.Log("网格系统初始化完成");
    }
    /// <summary>
    /// 同步创建网格数据
    /// </summary>
    private void InitializeGridData()
    {
        // 创建矩形网格位置数据（包含高度层），从原点(0,0,0)向正方向扩展
        for (int x = 0; x < _gridWidth; x++)
        {
            for (int z = 0; z < _gridLength; z++)
            {
                // 遍历所有高度层
                for (int h = 0; h < _heightLevels; h++)
                {
                    // 计算世界坐标位置，以原点为起点向正方向扩展
                    float posX = x * _cellSize;
                    float posY = h * _cellSize;
                    float posZ = z * _cellSize;
                    Vector3 worldPosition = new Vector3(posX, posY, posZ);
                    // 三维坐标键
                    Vector3Int gridKey = new Vector3Int(x, h, z);
                    _gridDatas[gridKey] = CreateGridData(worldPosition);
                }
            }
        }
        _isGridInitialized = true;
        Debug.Log("网格数据初始化完成");
    }

    /// <summary>
    /// 同步加载最低层的GridView
    /// </summary>
    private void InitializeGridViews()
    {
        // 分帧加载最低层的GridView
        for (int x = 0; x < _gridWidth; x++)
        {
            for (int z = 0; z < _gridLength; z++)
            {
                Vector3Int gridPosition = new Vector3Int(x, 0, z);
                // 计算世界坐标位置
                Vector3 worldPosition = _gridDatas[gridPosition].GridPosition;
                // 创建并初始化GridView
                GridView gridView = CreateGridView(gridPosition, worldPosition);
                // 将位置存入字典
                Vector2Int viewKey = new Vector2Int(x, z);
                // 添加到GridView字典
                _gridViews[viewKey] = gridView;
            }
        }
    }
    #endregion

    #region 公共方法
    /// <summary>
    /// 获取网格数据
    /// </summary>
    /// <param name="gridPosition">网格位置</param>
    /// <returns>网格数据</returns>
    public Vector3 GetWorldPosition(Vector3Int gridPosition)
    {
        if (_gridDatas.TryGetValue(gridPosition, out GridData gridData))
        {
            return gridData.GridPosition;
        }
        else
        {
            Debug.LogWarning($"未找到网格数据: {gridPosition}");
            return Vector3.zero;
        }
    }

    /// <summary>
    /// 显示所有网格
    /// </summary>
    public void ShowAllGrids()
    {
        if (_gridViews == null || _gridViews.Count == 0)
        {
            Debug.LogWarning("显示所有网格失败，网格未初始化或为空");
            return;
        }

        foreach (GridView gridView in _gridViews.Values)
        {
            gridView.Show();
        }
    }

    /// <summary>
    /// 隐藏所有网格
    /// </summary>
    public void HideAllGrids()
    {
        if (_gridViews == null || _gridViews.Count == 0)
        {
            Debug.LogWarning("隐藏所有网格失败，网格未初始化或为空");
            return;
        }

        foreach (GridView gridView in _gridViews.Values)
        {
            gridView.Hide();
        }
    }

    /// <summary>
    /// 显示所有岛屿网格
    /// </summary>
    public void ShowIslandGridViews()
    {
        if (_islandGridViews == null || _islandGridViews.Count == 0)
        {
            Debug.LogWarning("显示所有岛屿网格失败，岛屿网格未初始化或为空");
            return;
        }

        foreach (var islandEntry in _islandGridViews)
        {
            foreach (GridView gridView in islandEntry.Value)
            {
                gridView.Show();
            }
        }
    }

    /// <summary>
    /// 隐藏所有岛屿网格
    /// </summary>
    public void HideIslandGridViews()
    {
        if (_islandGridViews == null || _islandGridViews.Count == 0)
        {
            Debug.LogWarning("隐藏所有岛屿网格失败，岛屿网格未初始化或为空");
            return;
        }

        foreach (var islandEntry in _islandGridViews)
        {
            foreach (GridView gridView in islandEntry.Value)
            {
                gridView.Hide();
            }
        }
    }
    
    /// <summary>
    /// 注册岛屿网格
    /// </summary>
    /// <param name="islandData">岛屿数据</param>
    /// <returns>注册成功返回true，失败返回false</returns>
    public bool RegisterIsland(IslandData islandData)
    {
        if (_gridDatas == null || !_isGridInitialized)
        {
            Debug.LogWarning("网格未初始化，无法注册岛屿");
            return false;
        }

        Vector3Int anchor = new Vector3Int(islandData.PosX, islandData.PosY, islandData.PosZ);
        Vector3Int size = new Vector3Int(islandData.Length, islandData.Height, islandData.Width);
        Vector3Int startPos = new Vector3Int(islandData.PosX, islandData.PosY - islandData.Height + 1, islandData.PosZ);
        Vector3Int endPos = new Vector3Int(islandData.PosX + islandData.Length - 1, islandData.PosY + islandData.Airspace, islandData.PosZ + islandData.Width - 1);

        // 检查岛屿占用的网格是否在网格范围内
        if (!IsInGridRange(startPos, endPos))
        {
            Debug.LogWarning($"岛屿位置超出网格范围: 锚点=({anchor.x},{anchor.y},{anchor.z}), 尺寸={size.x}x{size.y}x{size.z}, 实际占用范围=({startPos.x},{startPos.y},{startPos.z})到({endPos.x},{endPos.y},{endPos.z})");
            return false;
        }

        // 检查岛屿占用的网格是否已被占用
        if (!AreGridsAvailable(startPos, endPos))
        {
            Debug.LogWarning($"岛屿位置已被占用: 锚点=({anchor.x},{anchor.y},{anchor.z}), 尺寸={size.x}x{size.y}x{size.z}, 实际占用范围=({startPos.x},{startPos.y},{startPos.z})到({endPos.x},{endPos.y},{endPos.z})");
            return false;
        }

        // 设置岛屿本体占用的网格数据
        for (int x = 0; x < size.x; x++)
        {
            for (int z = 0; z < size.y; z++)
            {
                for (int h = 0; h < size.z; h++)
                {
                    Vector3Int gridKey = startPos + new Vector3Int(x, h, z);
                    if (_gridDatas.ContainsKey(gridKey))
                    {
                        // 将网格类型设置为岛屿，并记录岛屿ID
                        _gridDatas[gridKey].SetGridInfo(GridType.Island, islandData.ID);
                    }
                }
            }
        }

        // 设置岛屿空域占用的网格数据
        for (int x = 0; x < size.x; x++)
        {
            for (int z = 0; z < size.z; z++)
            {
                for (int h = 1; h <= islandData.Airspace; h++)
                {
                    Vector3Int gridKey = anchor + new Vector3Int(x, h, z);
                    if (_gridDatas.ContainsKey(gridKey))
                    {
                        // 将网格类型设置为空域，并记录岛屿ID
                        _gridDatas[gridKey].SetGridInfo(GridType.IslandAirspace, islandData.ID);
                    }
                }
            }
        }

        // 设置岛屿顶层上方空格子的地表信息（可移动且可建筑）
        for (int x = 0; x < size.x; x++)
        {
            for (int z = 0; z < size.z; z++)
            {
                Vector3Int surfaceGridKey = anchor + new Vector3Int(x, 1, z);
                if (_gridDatas.ContainsKey(surfaceGridKey))
                {
                    // 设置地表为可移动且可建筑
                    _gridDatas[surfaceGridKey].SetGroundInfo(true, true);
                }
            }
        }
        Debug.Log($"锚点=({anchor.x},{anchor.y},{anchor.z}), 尺寸={size.x}x{size.y}x{size.z}, 实际占用范围=({startPos.x},{startPos.y},{startPos.z})到({endPos.x},{endPos.y},{endPos.z})");
        CreateGridViewsInRange(anchor + new Vector3Int(0, 1, 0), anchor + new Vector3Int(size.x - 1, 1, size.z - 1), islandData.ID);
        Debug.Log($"岛屿注册成功: ID={islandData.ID}, 锚点=({anchor.x},{anchor.y},{anchor.z}), 尺寸={size.x}x{size.y}x{size.z}, 实际占用范围=({startPos.x},{startPos.y},{startPos.z})到({endPos.x},{endPos.y},{endPos.z})");
        return true;
    }

    /// <summary>
    /// 注销岛屿网格
    /// </summary>
    /// <param name="islandData">岛屿数据</param>
    /// <returns>注销成功返回true，失败返回false</returns>
    public bool UnregisterIsland(IslandData islandData)
    {
        if (_gridDatas == null || !_isGridInitialized)
        {
            Debug.LogWarning("网格未初始化，无法注销岛屿");
            return false;
        }

        Vector3Int anchor = new Vector3Int(islandData.PosX, islandData.PosY, islandData.PosZ);
        Vector3Int size = new Vector3Int(islandData.Length, islandData.Height, islandData.Width);
        Vector3Int startPos = new Vector3Int(islandData.PosX, islandData.PosY - islandData.Height + 1, islandData.PosZ);
        Vector3Int endPos = new Vector3Int(islandData.PosX + islandData.Length - 1, islandData.PosY + islandData.Airspace, islandData.PosZ + islandData.Width - 1);

        // 检查岛屿占用的网格是否在网格范围内
        if (!IsInGridRange(startPos, endPos))
        {
            Debug.LogWarning($"岛屿位置超出网格范围: 锚点=({anchor.x},{anchor.y},{anchor.z}), 尺寸={size.x}x{size.y}x{size.z}, 实际占用范围=({startPos.x},{startPos.y},{startPos.z})到({endPos.x},{endPos.y},{endPos.z})");
            return false;
        }

        // 设置岛屿本体占用的网格数据
        for (int x = 0; x < size.x; x++)
        {
            for (int z = 0; z < size.y; z++)
            {
                for (int h = 0; h < size.z; h++)
                {
                    Vector3Int gridKey = startPos + new Vector3Int(x, h, z);
                    if (_gridDatas.ContainsKey(gridKey))
                    {
                        if (_gridDatas[gridKey].GridType == GridType.Island && _gridDatas[gridKey].IslandID == islandData.ID)
                        {
                            // 将网格类型设置为空格子，并清空岛屿ID
                            _gridDatas[gridKey].SetGridInfo(GridType.Space, string.Empty);
                        }
                    }
                }
            }
        }

        // 设置岛屿空域占用的网格数据
        for (int x = 0; x < size.x; x++)
        {
            for (int z = 0; z < size.z; z++)
            {
                for (int h = 1; h <= islandData.Airspace; h++)
                {
                    Vector3Int gridKey = anchor + new Vector3Int(x, h, z);
                    if (_gridDatas.ContainsKey(gridKey))
                    {
                        if (_gridDatas[gridKey].GridType == GridType.IslandAirspace && _gridDatas[gridKey].IslandID == islandData.ID)
                        {
                            // 将网格类型设置为空格子，并清空岛屿ID
                            _gridDatas[gridKey].SetGridInfo(GridType.Space, string.Empty);
                        }
                    }
                }
            }
        }

        // 设置岛屿顶层上方空格子的地表信息（可移动且可建筑）
        for (int x = 0; x < size.x; x++)
        {
            for (int z = 0; z < size.z; z++)
            {
                Vector3Int surfaceGridKey = anchor + new Vector3Int(x, anchor.y + 1, z);
                if (_gridDatas.ContainsKey(surfaceGridKey))
                {
                    // 设置地表为不可移动且不可建筑
                    _gridDatas[surfaceGridKey].SetGroundInfo(false, false);
                }
            }
        }

        // 销毁该岛屿的所有GridView
        DestroyIslandGridViews(islandData.ID);
        
        Debug.Log($"岛屿注销成功: ID={islandData.ID}, 锚点=({anchor.x},{anchor.y},{anchor.z}), 尺寸={size.x}x{size.y}x{size.z}, 实际占用范围=({startPos.x},{startPos.y},{startPos.z})到({endPos.x},{endPos.y},{endPos.z})");
        return true;
    }

    /// <summary>
    /// 注册建筑网格
    /// </summary>
    /// <param name="buildingData">建筑数据</param>
    /// <returns>注册成功返回true，失败返回false</returns>
    public bool RegisterBuilding(BuildingData buildingData)
    {
        if (_gridDatas == null || !_isGridInitialized)
        {
            Debug.LogWarning("网格未初始化，无法注册建筑");
            return false;
        }

        Vector3Int anchor = buildingData.Position;
        Vector3Int size = new Vector3Int(buildingData.Length, 1, buildingData.Width);
        Vector3Int endPos = anchor + size - Vector3Int.one;

        // 检查建筑占用的网格是否在网格范围内
        if (!IsInGridRange(anchor, endPos))
        {
            Debug.LogWarning($"建筑位置超出网格范围: 锚点=({anchor.x},{anchor.y},{anchor.z}), 尺寸={size.x}x{size.y}x{size.z}, 实际占用范围=({anchor.x},{anchor.y},{anchor.z})到({endPos.x},{endPos.y},{endPos.z})");
            return false;
        }
        
        // 检查建筑占用的网格是否可建筑
        if (!AreGridsBuildable(anchor, endPos))
        {
            Debug.LogWarning($"建筑位置不可建筑: 锚点=({anchor.x},{anchor.y},{anchor.z}), 尺寸={size.x}x{size.y}x{size.z}, 实际占用范围=({anchor.x},{anchor.y},{anchor.z})到({endPos.x},{endPos.y},{endPos.z})");
            return false;
        }

        // 设置建筑占用的网格数据
        for (int x = 0; x < size.x; x++)
        {
            for (int z = 0; z < size.z; z++)
            {
                Vector3Int gridKey = anchor + new Vector3Int(x, 0, z);
                if (_gridDatas.ContainsKey(gridKey))
                {
                    // 设置网格为建筑类型，并记录建筑ID
                    _gridDatas[gridKey].SetBuildingInfo(buildingData.ID);
                }
            }
        }
        Debug.Log($"建筑注册成功: ID={buildingData.ID}, 锚点=({anchor.x},{anchor.y},{anchor.z}), 尺寸={size.x}x{size.y}x{size.z}, 实际占用范围=({anchor.x},{anchor.y},{anchor.z})到({endPos.x},{endPos.y},{endPos.z})");
        return true;
    }
    /// <summary>
    /// 注销建筑网格
    /// </summary>
    /// <param name="buildingData">建筑数据</param>
    /// <returns>注销成功返回true，失败返回false</returns>
    public bool UnregisterBuilding(BuildingData buildingData)
    {
        if (_gridDatas == null || !_isGridInitialized)
        {
            Debug.LogWarning("网格未初始化，无法注销建筑");
            return false;
        }

        Vector3Int anchor = buildingData.Position;
        Vector3Int size = new Vector3Int(buildingData.Length, 1, buildingData.Width);
        Vector3Int endPos = anchor + size - Vector3Int.one;

        // 检查建筑占用的网格是否在网格范围内
        if (!IsInGridRange(anchor, endPos))
        {
            Debug.LogWarning($"建筑位置超出网格范围: 锚点=({anchor.x},{anchor.y},{anchor.z}), 尺寸={size.x}x{size.y}x{size.z}, 实际占用范围=({anchor.x},{anchor.y},{anchor.z})到({endPos.x},{endPos.y},{endPos.z})");
            return false;
        }
        
        // 设置建筑占用的网格数据
        for (int x = 0; x < size.x; x++)
        {
            for (int z = 0; z < size.z; z++)
            {
                Vector3Int gridKey = anchor + new Vector3Int(x, 0, z);
                if (_gridDatas.ContainsKey(gridKey))
                {
                    if (_gridDatas[gridKey].BuildingID == buildingData.ID)
                    {
                        _gridDatas[gridKey].SetBuildingInfo(string.Empty);
                    }
                }
            }
        }
        Debug.Log($"建筑注销成功: ID={buildingData.ID}");
        return true;
    }
    /// <summary>
    /// 注册桥梁网格
    /// </summary>
    /// <param name="bridgeData">桥梁数据</param>
    /// <returns>注册成功返回true，失败返回false</returns>
    public bool RegisterBridge(BridgeData bridgeData)
    {
        if (_gridDatas == null || !_isGridInitialized)
        {
            Debug.LogWarning("网格未初始化，无法注册桥梁");
            return false;
        }

        Vector3Int position = bridgeData.Position;

        // 检查桥梁占用的网格是否在网格范围内
        if (!IsInGridRange(position, position))
        {
            Debug.LogWarning($"桥梁位置超出网格范围: {position}");
            return false;
        }

        // 检查桥梁占用的网格是否可建造且未被占用
        if (_gridDatas[position].GridType != GridType.Space)
        {
            Debug.LogWarning($"桥梁位置已被占用: {position}");
            return false;
        }

        // 设置桥梁占用的网格数据
        if (_gridDatas.ContainsKey(position))
        {
            _gridDatas[position].SetBridgeInfo(bridgeData.ID);
            Debug.Log($"桥梁注册成功: ID={bridgeData.ID}, 位置={position}");
            return true;
        }
        else
        {
            Debug.LogWarning($"未找到指定位置的网格数据: {position}");
            return false;
        }
    }

    /// <summary>
    /// 注销桥梁网格
    /// </summary>
    /// <param name="bridgeData">桥梁数据</param>
    /// <returns>注销成功返回true，失败返回false</returns>
    public bool UnregisterBridge(BridgeData bridgeData)
    {
        if (_gridDatas == null || !_isGridInitialized)
        {
            Debug.LogWarning("网格未初始化，无法注销桥梁");
            return false;
        }

        Vector3Int position = bridgeData.Position;

        // 检查桥梁占用的网格是否在网格范围内
        if (!IsInGridRange(position, position))
        {
            Debug.LogWarning($"桥梁位置超出网格范围: {position}");
            return false;
        }

        // 检查该位置是否有桥梁，并且是当前桥梁
        if (_gridDatas.ContainsKey(position) && _gridDatas[position].BuildingID == bridgeData.ID)
        {
            _gridDatas[position].SetBridgeInfo(string.Empty);
            Debug.Log($"桥梁注销成功: ID={bridgeData.ID}, 位置={position}");
            return true;
        }
        else
        {
            Debug.LogWarning($"未找到指定桥梁或该位置没有桥梁: ID={bridgeData.ID}, 位置={position}");
            return false;
        }
    }
    /// <summary>
    /// 检测范围
    /// </summary>
    /// <returns>范围是否可用</returns>
    public bool IslandBuildableDetection(Vector3Int startPos, Vector3Int endPos)
    {
        return IsInGridRange(startPos, endPos) && AreGridsAvailable(startPos, endPos);
    }
    public bool BuildingBuildableDetection(Vector3Int startPos, Vector3Int endPos)
    {
        return IsInGridRange(startPos, endPos) && AreGridsBuildable(startPos, endPos);
    }
    public bool BridgeBuildableDetection(Vector3Int anchorPos)
    {
        Debug.Log($"检测桥梁位置: {anchorPos}, 网格类型={_gridDatas[anchorPos].GridType}");
        return _gridDatas[anchorPos].GridType == GridType.Space;
    }
    
    /// <summary>
    /// 检测是否有可建造位置
    /// </summary>
    /// <param name="placementType">建造类型</param>
    /// <returns>有可建造位置返回true，否则返回false</returns>
    public bool HasBuildablePosition(PlacementType placementType)
    {
        switch (placementType)
        {
            case PlacementType.Island:
                // 岛屿类型直接返回true
                return true;
            case PlacementType.Building:
                // 检测是否有可建筑的位置
                return HasBuildablePositionsForBuilding();
            case PlacementType.Bridge:
                // 检测是否有可建造桥梁的位置
                return HasBuildablePositionsForBridge();
            default:
                Debug.LogWarning($"未知的建造类型: {placementType}");
                return false;
        }
    }
    
    /// <summary>
    /// 检测是否有可建筑的位置
    /// </summary>
    /// <returns>有可建筑位置返回true，否则返回false</returns>
    private bool HasBuildablePositionsForBuilding()
    {
        // 遍历网格，检查是否有可建筑的位置
        foreach (var gridData in _gridDatas.Values)
        {
            // 检查网格是否可建筑
            if (gridData.IsBuildable)
            {
                return true; // 找到可建筑位置
            }
        }
        return false; // 没有找到可建筑位置
    }
    
    /// <summary>
    /// 检测是否有可建造桥梁的位置
    /// </summary>
    /// <returns>有可建造桥梁位置返回true，否则返回false</returns>
    private bool HasBuildablePositionsForBridge()
    {
        // 遍历网格，检查是否有可建造桥梁的位置
        foreach (var gridData in _gridDatas.Values)
        {
            // 检查网格是否为Space类型（可建造桥梁）
            if (gridData.GridType == GridType.Space)
            {
                return true; // 找到可建造桥梁位置
            }
        }
        return false; // 没有找到可建造桥梁位置
    }
    
    #endregion

    #region 私有方法
    /// <summary>
    /// 创建GridView
    /// </summary>
    /// <param name="x">X坐标</param>
    /// <param name="z">Z坐标</param>
    /// <param name="worldPosition">世界坐标</param>
    /// <returns>初始化完成的GridView组件</returns>
    private GridView CreateGridView(Vector3Int gridPosition, Vector3 worldPosition)
    {
        // 获取实例化的GameObject
        GameObject go = Instantiate(gridViewPrefab, worldPosition + new Vector3(0, -1, 0), Quaternion.Euler(-90, 0, 0));
        // 设置格子的GridView组件
        GridView gridView = go.GetComponent<GridView>();
        gridView.Initialize(gridPosition);
        // gridView的父级设置为格子根节点
        gridView.transform.parent = transform;
        return gridView;
    }

    /// <summary>
    /// 检查指定范围的网格是否在网格系统范围内
    /// </summary>
    /// <param name="startPos">起始位置（包含）</param>
    /// <param name="size">尺寸（占用的网格数量）</param>
    /// <returns>在范围内返回true，否则返回false</returns>
    private bool IsInGridRange(Vector3Int startPos, Vector3Int endPos)
    {
        // 检查起始位置是否有效
        if (startPos.x < 0 || startPos.z < 0 || startPos.y < 0)
        {
            return false;
        }
        // 检查结束位置是否超出网格范围
        if (endPos.x >= _gridLength || endPos.z >= _gridWidth || endPos.y >= _heightLevels)
        {
            Debug.LogError($"网格范围超出边界: 起始位置({startPos.x},{startPos.z},{startPos.y}), 结束位置({endPos.x},{endPos.z},{endPos.y})");
            Debug.LogError($"网格系统范围: 长度={_gridLength}, 宽度={_gridWidth}, 高度={_heightLevels}");
            return false;
        }
        return true;
    }

    /// <summary>
    /// 检查指定范围的网格是否可用（未被占用）
    /// </summary>
    /// <param name="startPos">起始位置（包含）</param>
    /// <param name="size">尺寸（占用的网格数量）</param>
    /// <returns>所有网格都可用返回true，否则返回false</returns>
    private bool AreGridsAvailable(Vector3Int startPos, Vector3Int endPos)
    {
        for (int x = 0; x <= endPos.x - startPos.x; x++)
        {
            for (int z = 0; z <= endPos.z - startPos.z; z++)
            {
                for (int h = 0; h <= endPos.y - startPos.y; h++)
                {
                    Vector3Int gridKey = startPos + new Vector3Int(x, h, z);
                    
                    // 检查网格是否存在且未被占用
                    if (!_gridDatas.ContainsKey(gridKey))
                    {
                        return false; // 网格不存在
                    }
                    // 检查网格是否已被占用（Space类型表示未被占用）
                    if (_gridDatas[gridKey].GridType != GridType.Space)
                    {
                        return false; // 网格已被占用
                    }
                }
            }
        }
        return true; // 所有网格都可用
    }
    
    /// <summary>
    /// 检查指定范围的网格是否可建筑
    /// </summary>
    /// <param name="startPos">起始位置（包含）</param>
    /// <param name="endPos">结束位置（包含）</param>
    /// <returns>所有网格都可建筑返回true，否则返回false</returns>
    private bool AreGridsBuildable(Vector3Int startPos, Vector3Int endPos)
    {
        for (int x = 0; x <= endPos.x - startPos.x; x++)
        {
            for (int z = 0; z <= endPos.z - startPos.z; z++)
            {
                for (int h = 0; h <= endPos.y - startPos.y; h++)
                {
                    Vector3Int gridKey = startPos + new Vector3Int(x, h, z);
                    
                    // 检查网格是否存在
                    if (!_gridDatas.ContainsKey(gridKey))
                    {
                        Debug.LogWarning($"检查建筑可行性失败：网格不存在 {gridKey}");
                        return false; // 网格不存在
                    }
                    
                    // 检查网格是否可建筑
                    if (!_gridDatas[gridKey].IsBuildable)
                    {
                        Debug.LogWarning($"检查建筑可行性失败：网格不可建筑 {gridKey}");
                        return false; // 网格不可建筑
                    }
                }
            }
        }
        return true; // 所有网格都可建筑
    }
    
    /// <summary>
    /// 创建新的GridData（只允许在初始化网格时调用）
    /// </summary>
    /// <param name="pos">网格位置</param>
    /// <returns>新的GridData</returns>
    private GridData CreateGridData(Vector3 pos)
    {
        return new GridData(pos);
    }

    /// <summary>
    /// 设置指定位置的GridData（只允许在岛屿或建筑注册及注销时调用）
    /// </summary>
    /// <param name="pos">三维网格位置</param>
    /// <param name="gridType">要设置的网格类型</param>
    /// <param name="tileID">要设置的瓦片ID（如果是Space类型则为空字符串）</param>
    private void SetGridData(Vector3Int pos, GridType gridType, string tileID)
    {
        if (_gridDatas.ContainsKey(pos))
        {
            _gridDatas[pos].SetGridInfo(gridType, tileID);
        }
    }
    protected override void OnDestroy()
    {
        base.OnDestroy(); // 调用基类的OnDestroy方法清理单例引用
    }
    #endregion

    #region 事件监听方法
    protected override void RegisterEvents()
    {
        // 注册进入岛屿放置模式事件
        EventManager.Instance.AddListener("IslandPlacement", OnIslandPlacement);
        // 注册进入建筑放置模式事件
        EventManager.Instance.AddListener("BuildingPlacement", OnBuildingPlacement);
        // 注册进入桥梁放置模式事件
        EventManager.Instance.AddListener("BridgePlacement", OnBridgePlacement);
        // 注册建造模式关闭事件
        EventManager.Instance.AddListener("PlacementClose", OnPlacementClose);
    }

    protected override void UnregisterEvents()
    {
        // 注销进入岛屿放置模式事件
        EventManager.Instance.AddListener("IslandPlacement", OnIslandPlacement);
        // 注销进入建筑放置模式事件
        EventManager.Instance.AddListener("BuildingPlacement", OnBuildingPlacement);
        // 注销进入桥梁放置模式事件
        EventManager.Instance.AddListener("BridgePlacement", OnBridgePlacement);
        // 注销建造模式关闭事件
        EventManager.Instance.AddListener("PlacementClose", OnPlacementClose);
    }

    /// <summary>
    /// 进入岛屿放置模式事件处理方法
    /// </summary>
    private void OnIslandPlacement()
    {
        ShowAllGrids();
    }
    /// <summary>
    /// 进入建筑放置模式事件处理方法
    /// </summary>
    private void OnBuildingPlacement()
    {
        ShowIslandGridViews();
    }
    /// <summary>
    /// 进入桥梁放置模式事件处理方法
    /// </summary>
    private void OnBridgePlacement()
    {
        Debug.Log("进入桥梁放置模式");
        ShowBridgeableGrids();
    }
    /// <summary>
    /// 建造模式关闭事件处理方法
    /// </summary>
    private void OnPlacementClose()
    {
        HideAllGrids();
        HideIslandGridViews();
        HideBridgeableGrids();
    }
    #endregion

    #region 网格生成方法
    /// <summary>
    /// 在三维网格的指定高度层的指定范围内生成网格预制体
    /// </summary>
    /// <param name="startPos">起始位置（X,Z坐标）</param>
    /// <param name="endPos">结束位置（X,Z坐标）</param>
    /// <returns>是否生成成功</returns>
    public void CreateGridViewsInRange(Vector3Int startPos, Vector3Int endPos, string islandSelfID)
    {
        // 验证高度层是否有效
        if (startPos.y != endPos.y)
        {
            Debug.LogWarning($"传入的高度层不一致: {startPos.y} != {endPos.y}");
            return;
        }
        List<GridView> gridViews = new List<GridView>();
        // 在指定范围内生成网格预制体
        for (int x = startPos.x; x <= endPos.x; x++)
        {
            for (int z = startPos.z; z <= endPos.z; z++)
            {
                Vector3Int viewPosition = new Vector3Int(x, startPos.y, z);
                // 创建并初始化GridView
                GridView gridView = CreateGridView(viewPosition, _gridDatas[viewPosition].GridPosition);
                if (gridView != null)
                {
                    gridViews.Add(gridView);
                }
            }
        }
        // 将岛屿网格视图添加到岛屿字典
        if (!_islandGridViews.ContainsKey(islandSelfID))
        {
            _islandGridViews[islandSelfID] = gridViews;
        }
        Debug.Log($"在高度层 {startPos.y} 范围内生成网格预制体完成: 起始位置=({startPos.x},{startPos.z}), 结束位置=({endPos.x},{endPos.z}), 生成数量={gridViews.Count}");
    }
    
    /// <summary>
    /// 销毁指定岛屿ID的所有GridView
    /// </summary>
    /// <param name="islandSelfID">岛屿ID</param>
    public void DestroyIslandGridViews(string islandSelfID)
    {
        // 获取该岛屿的GridView列表
        List<GridView> gridViews = _islandGridViews[islandSelfID];
        int destroyedCount = 0;
        
        // 销毁所有GridView实例
        foreach (GridView gridView in gridViews)
        {
            if (gridView != null)
            {
                Destroy(gridView.gameObject);
                destroyedCount++;
            }
        }
        
        // 从字典中移除该岛屿的条目
        _islandGridViews.Remove(islandSelfID);
    }
    #endregion

    #region 寻找可造桥位置方法
    /// <summary>
    /// 显示所有可造桥的区域
    /// 规则：显示所有自身为空(Space)，但四周相邻格子为"可移动(Movable)"的网格
    /// </summary>
    public void ShowBridgeableGrids()
    {
        // 1. 先清理旧的提示，防止重复生成
        HideBridgeableGrids();

        if (_gridDatas == null) return;

        // 2. 遍历所有网格数据
        // 注意：这里遍历了所有层级。如果性能有压力，可以限制只遍历特定的活跃层级
        foreach (var kvp in _gridDatas)
        {
            Vector3Int currentPos = kvp.Key;
            GridData currentData = kvp.Value;

            // 条件 A: 自身必须是空格子 (不能在已经有岛屿或建筑的地方造桥)
            // 且自身不能已经是可移动的地面 (防止在岛屿表面重复生成)
            if (currentData.GridType != GridType.Space || currentData.IsMovable)
            {
                continue;
            }

            // 条件 B: 检查四周是否有"可移动"的邻居
            if (HasMovableNeighbor(currentPos))
            {
                // 满足条件，生成可视化的 GridView
                GridView gridView = CreateGridView(currentPos, currentData.GridPosition);
                
                // (可选) 如果你的 GridView 支持变色，在这里设置颜色，例如黄色表示提示
                // gridView.SetColor(Color.yellow); 
                
                gridView.Show();
                
                // 加入列表以便后续管理
                _bridgeHintGridViews.Add(gridView);
            }
        }
        
        Debug.Log($"已生成可造桥提示网格: {_bridgeHintGridViews.Count} 个");
    }

    /// <summary>
    /// 隐藏并销毁所有可造桥的提示网格
    /// </summary>
    public void HideBridgeableGrids()
    {
        if (_bridgeHintGridViews != null && _bridgeHintGridViews.Count > 0)
        {
            foreach (var view in _bridgeHintGridViews)
            {
                if (view != null)
                {
                    Destroy(view.gameObject);
                }
            }
            _bridgeHintGridViews.Clear();
        }
    }

    /// <summary>
    /// 检查指定位置的四周是否有"可移动"的邻居
    /// </summary>
    private bool HasMovableNeighbor(Vector3Int pos)
    {
        // 定义四个水平检查方向：前、后、左、右 (通常桥梁不检查上下连接)
        Vector3Int[] directions = new Vector3Int[]
        {
            new Vector3Int(1, 0, 0),
            new Vector3Int(-1, 0, 0),
            new Vector3Int(0, 0, 1),
            new Vector3Int(0, 0, -1)
        };

        foreach (var dir in directions)
        {
            Vector3Int neighborPos = pos + dir;

            // 尝试获取邻居数据
            if (_gridDatas.TryGetValue(neighborPos, out GridData neighborData))
            {
                // 核心判断：邻居是否标记为"可移动"
                // 注意：这里假设 GridData 类中有一个 IsMovable() 方法
                // 依据是你之前的代码：_gridDatas[surfaceGridKey].SetGroundInfo(true, true);
                if (neighborData.IsMovable) 
                {
                    return true; // 只要找到一个连接点就足够了
                }
            }
        }

        return false;
    }
    #endregion

    #region 几何计算方法
    /// <summary>
    /// 通过岛屿数据直接计算顶面中心点（使用网格系统内部数据）
    /// </summary>
    /// <param name="islandData">岛屿数据</param>
    /// <returns>岛屿顶面中心点世界空间坐标</returns>
    public Vector3 CalculateIslandViewCenter(IslandData islandData)
    {
        // 锚点坐标
        Vector3 anchorWorldPos = GetWorldPosition(islandData.Position);
        Debug.Log($"岛屿[{islandData.ID}]锚点坐标=({islandData.Position})");
        // 锚点斜对向点坐标
        Vector3 diagonalWorldPos = GetWorldPosition(islandData.Position + new Vector3Int(islandData.Size.x - 1, 0, islandData.Size.z - 1));
        Debug.Log($"岛屿[{islandData.ID}]斜对向点坐标=({islandData.Position + new Vector3Int(islandData.Size.x - 1, 0, islandData.Size.z - 1)})");
        // 返回计算结果
        return CalculateVectorMidpoint(anchorWorldPos, diagonalWorldPos);
    }
    /// <summary>
    /// 计算建筑视图中心
    /// </summary>
    /// <param name="buildingData">建筑数据</param>
    /// <returns>建筑视图中心世界空间坐标</returns>
    public Vector3 CalculateBuildingViewCenter(BuildingData buildingData)
    {
        // 锚点坐标
        Vector3 anchorWorldPos = GetWorldPosition(buildingData.Position);
        // 锚点斜对向点坐标
        Vector3 diagonalWorldPos = GetWorldPosition(buildingData.Position + new Vector3Int(buildingData.Length - 1, 0, buildingData.Width - 1));
        // 返回计算结果
        return CalculateVectorMidpoint(anchorWorldPos, diagonalWorldPos);
    }
    /// <summary>
    /// 计算建筑视图中心
    /// </summary>
    /// <param name="buildingData">建筑数据</param>
    /// <returns>建筑视图中心世界空间坐标</returns>
    public Vector3 CalculateBuildingViewCenter(Vector3Int anchorPos, Vector3Int size)
    {
        // 锚点坐标
        Vector3 anchorWorldPos = GetWorldPosition(anchorPos);
        // 锚点斜对向点坐标
        Vector3 diagonalWorldPos = GetWorldPosition(anchorPos + new Vector3Int(size.x - 1, 0, size.z - 1));
        // 返回计算结果
        return CalculateVectorMidpoint(anchorWorldPos, diagonalWorldPos);
    }
    /// <summary>
    /// 计算两个向量的中点
    /// </summary>
    /// <param name="vector1">第一个向量</param>
    /// <param name="vector2">第二个向量</param>
    /// <returns>两个向量的中点</returns>
    public Vector3 CalculateVectorMidpoint(Vector3 vector1, Vector3 vector2)
    {
        return (vector1 + vector2) / 2f;
    }
    #endregion

    #region A*寻路方法

    private class PathNode
    {
        public Vector3Int gridPosition; // 网格位置
        public int gCost; // 从起点到当前节点的代价
        public int hCost; // 从当前节点到终点的启发式代价
        public int fCost => gCost + hCost; // 总代价 (G + H)
        public PathNode parent; // 父节点

        public PathNode(Vector3Int gridPosition)
        {
            this.gridPosition = gridPosition;
        }
    }

    /// <summary>
    /// A*寻路算法
    /// </summary>
    /// <param name="startPos">起始位置</param>
    /// <param name="endPos">结束位置</param>
    /// <returns>路径列表，如果找不到路径则返回null</returns>
    public List<Vector3Int> FindPath(Vector3Int startPos, Vector3Int endPos)
    {
        if (_gridDatas == null || !_isGridInitialized)
        {
            Debug.LogWarning("网格未初始化，无法进行寻路");
            return null;
        }

        // 检查起始和结束位置是否在网格范围内
        if (!IsInGridRange(startPos, startPos) || !IsInGridRange(endPos, endPos))
        {
            Debug.LogWarning($"起始或结束位置超出网格范围: Start={startPos}, End={endPos}");
            return null;
        }

        // 检查起始和结束位置是否可通行
        if (!_gridDatas.ContainsKey(startPos) || !_gridDatas[startPos].IsMovable)
        {
            Debug.LogWarning($"起始位置不可通行: {startPos}");
            return null;
        }
        if (!_gridDatas.ContainsKey(endPos) || !_gridDatas[endPos].IsMovable)
        {
            Debug.LogWarning($"结束位置不可通行: {endPos}");
            return null;
        }

        PathNode startNode = new PathNode(startPos);
        PathNode endNode = new PathNode(endPos);

        List<PathNode> openList = new List<PathNode> { startNode };
        List<PathNode> closedList = new List<PathNode>();

        // 初始化所有节点的G值
        Dictionary<Vector3Int, PathNode> allNodes = new Dictionary<Vector3Int, PathNode>();
        foreach (var gridDataEntry in _gridDatas)
        {
            PathNode node = new PathNode(gridDataEntry.Key);
            node.gCost = int.MaxValue; // 初始G值设为最大
            allNodes.Add(gridDataEntry.Key, node);
        }

        startNode.gCost = 0;
        startNode.hCost = CalculateDistanceCost(startNode.gridPosition, endNode.gridPosition);

        while (openList.Count > 0)
        {
            PathNode currentNode = GetLowestFCostNode(openList);

            if (currentNode.gridPosition == endNode.gridPosition)
            {
                // 找到路径
                return ReconstructPath(currentNode);
            }

            openList.Remove(currentNode);
            closedList.Add(currentNode);

            foreach (Vector3Int neighborPos in GetNeighbors(currentNode.gridPosition))
            {
                if (closedList.Exists(n => n.gridPosition == neighborPos))
                {
                    continue;
                }

                // 检查邻居是否可通行
                if (!_gridDatas.ContainsKey(neighborPos) || !_gridDatas[neighborPos].IsMovable)
                {
                    continue;
                }

                PathNode neighborNode = allNodes[neighborPos];
                int tentativeGCost = currentNode.gCost + CalculateDistanceCost(currentNode.gridPosition, neighborPos);

                if (tentativeGCost < neighborNode.gCost)
                {
                    neighborNode.parent = currentNode;
                    neighborNode.gCost = tentativeGCost;
                    neighborNode.hCost = CalculateDistanceCost(neighborNode.gridPosition, endNode.gridPosition);

                    if (!openList.Contains(neighborNode))
                    {
                        openList.Add(neighborNode);
                    }
                }
            }
        }

        // 开放列表为空，没有找到路径
        Debug.LogWarning($"未找到从 {startPos} 到 {endPos} 的路径");
        return null;
    }

    /// <summary>
    /// 获取开放列表中F值最低的节点
    /// </summary>
    private PathNode GetLowestFCostNode(List<PathNode> pathNodeList)
    {
        PathNode lowestFCostNode = pathNodeList[0];
        for (int i = 1; i < pathNodeList.Count; i++)
        {
            if (pathNodeList[i].fCost < lowestFCostNode.fCost)
            {
                lowestFCostNode = pathNodeList[i];
            }
        }
        return lowestFCostNode;
    }

    /// <summary>
    /// 重建路径
    /// </summary>
    private List<Vector3Int> ReconstructPath(PathNode endNode)
    {
        List<Vector3Int> path = new List<Vector3Int>();
        PathNode currentNode = endNode;
        while (currentNode.parent != null)
        {
            path.Add(currentNode.gridPosition);
            currentNode = currentNode.parent;
        }
        path.Add(currentNode.gridPosition); // 添加起始节点
        path.Reverse(); // 反转路径，使其从起点到终点
        return path;
    }

    /// <summary>
    /// 计算两个网格位置之间的距离代价（曼哈顿距离）
    /// </summary>
    private int CalculateDistanceCost(Vector3Int a, Vector3Int b)
    {
        int xDistance = Mathf.Abs(a.x - b.x);
        int yDistance = Mathf.Abs(a.y - b.y);
        int zDistance = Mathf.Abs(a.z - b.z);
        return xDistance + yDistance + zDistance; // 曼哈顿距离
    }

    /// <summary>
    /// 获取指定网格位置的邻居
    /// </summary>
    private List<Vector3Int> GetNeighbors(Vector3Int gridPosition)
    {
        List<Vector3Int> neighbors = new List<Vector3Int>();

        // 2D 邻居 (上下左右)
        neighbors.Add(gridPosition + new Vector3Int(1, 0, 0));
        neighbors.Add(gridPosition + new Vector3Int(-1, 0, 0));
        neighbors.Add(gridPosition + new Vector3Int(0, 0, 1));
        neighbors.Add(gridPosition + new Vector3Int(0, 0, -1));

        // 3D 邻居 (上下)
        neighbors.Add(gridPosition + new Vector3Int(0, 1, 0));
        neighbors.Add(gridPosition + new Vector3Int(0, -1, 0));

        // 过滤掉超出网格范围的邻居
        neighbors.RemoveAll(pos => !IsInGridRange(pos, pos));

        return neighbors;
    }

    #endregion
}
