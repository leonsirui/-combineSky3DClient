using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCController
{
    #region 私有字段
    private string _npcSelfID; // NPC唯一ID
    private NPCView _view; // NPC视图
    private NPCStateMachine _npcStateMachine; // NPC状态机
    private Queue<Vector3Int> _currentPath; // 当前寻路路径
    private List<string> _visitedBuildings; // 已访问的建筑列表
    private float _moveSpeed = 0.5f; // 移动速度
    private float _moveTimer; // 移动计时器
    private int _requiredShopVisits = 2; // 需要访问的Shop建筑数量
    #endregion
    
    #region 初始化及生命周期方法
    /// <summary>
    /// 构造函数（初始化NPC控制器）
    /// </summary>
    /// <param name="npcData">NPC信息</param>
    public NPCController(NPCData npcData)
    {
        // 设置NPC唯一ID
        _npcSelfID = npcData.ID;
        // 初始化已访问建筑列表
        _visitedBuildings = new List<string>();
        // 注册事件
        RegisterEvents();
        // 初始化状态机
        _npcStateMachine = new NPCStateMachine(_npcSelfID);
        // 创建并初始化NPC视图
        CreateNPCView(npcData);
        Debug.Log("NPC等待数据更新");
        
        // 添加NPC数据到数据管理器
        GameDataSystem.Instance.GetNPCDataManager().AddNPCData(npcData);
    }
    
    /// <summary>
    /// 销毁NPC控制器
    /// </summary>
    public void Destroy()
    {
        // 从数据管理器中移除NPC数据
        GameDataSystem.Instance.GetNPCDataManager().RemoveNPCData(_npcSelfID);
        // 销毁NPC视图
        if (_view != null)
        {
            _view.Destroy();
            _view = null;
        }
        // 清理状态机
        _npcStateMachine = null;
        // 注销事件
        UnregisterEvents();
        // 清空NPC唯一ID
        _npcSelfID = string.Empty;
        // 清空已访问建筑列表
        if (_visitedBuildings != null)
        {
            _visitedBuildings.Clear();
            _visitedBuildings = null;
        }
        // 清空路径
        _currentPath = null;
    }

    /// <summary>
    /// 更新NPC
    /// </summary>
    /// <param name="npcData">NPC信息</param>
    public void UpdateNPC(NPCData npcData)
    {
        // 更新NPC视图
        _view.UpdateView(npcData);
        // 更新状态机
        _npcStateMachine.UpdateState(npcData.State);
    }
    
    /// <summary>
    /// 每帧更新（由NPC管理器调用）
    /// </summary>
    public void Update()
    {
        // 获取NPC当前数据
        NPCData npcData = GameDataSystem.Instance.GetNPCDataManager().GetNPCData(_npcSelfID);
        if (npcData == null)
        {
            return;
        }
        
        // 如果处于寻路状态且队列不为空，执行移动
        if (npcData.State == (int)NPCStateType.Pathfinding && _currentPath != null && _currentPath.Count > 0)
        {
            _moveTimer += Time.deltaTime;
            if (_moveTimer >= _moveSpeed)
            {
                _moveTimer = 0;
                MoveAlongPath();
            }
        }
    }
    
    /// <summary>
    /// 寻找指定ID的建筑并寻路过去
    /// </summary>
    /// <param name="buildingSelfId">目标建筑ID</param>
    public void FindBuildingAndMove(string buildingSelfId)
    {
        // 获取建筑数据
        BuildingData buildingData = GameDataSystem.Instance.GetBuildingDataManager().GetBuildingData(buildingSelfId);
        if (buildingData == null)
        {
            Debug.LogError($"NPC[{_npcSelfID}]无法找到建筑: {buildingSelfId}");
            return;
        }
        
        // 获取NPC当前数据
        NPCData npcData = GameDataSystem.Instance.GetNPCDataManager().GetNPCData(_npcSelfID);
        if (npcData == null)
        {
            Debug.LogError($"NPC[{_npcSelfID}]无法获取自身数据");
            return;
        }
        
        // 计算起始位置和目标位置
        Vector3Int startPos = new Vector3Int(npcData.PosX, npcData.PosY, npcData.PosZ);
        Vector3Int endPos = new Vector3Int(buildingData.PosX, buildingData.PosY, buildingData.PosZ);
        
        Debug.Log($"NPC[{_npcSelfID}]开始寻路：从{startPos}到建筑{buildingSelfId}位置{endPos}");
        
        // 使用GridManager的A*算法寻路
        List<Vector3Int> pathList = GridManager.Instance.FindPath(startPos, endPos);
        if (pathList != null && pathList.Count > 0)
        {
            // 将路径转换为队列
            _currentPath = new Queue<Vector3Int>(pathList);
            Debug.Log($"NPC[{_npcSelfID}]寻路成功，路径包含{_currentPath.Count}个点");
            // 更新NPC数据
            GameDataSystem.Instance.GetNPCDataManager().UpdateNPCData(_npcSelfID, (int)NPCStateType.Pathfinding);
        }
        else
        {
            Debug.LogError($"NPC[{_npcSelfID}]无法找到到建筑{buildingSelfId}的路径");
        }
    }
    
    /// <summary>
    /// 寻找指定类型的建筑并寻路过去
    /// </summary>
    /// <param name="buildingType">目标建筑类型</param>
    /// <returns>是否找到并开始移动</returns>
    private bool FindBuildingByTypeAndMove(BuildingFunctionType buildingType)
    {
        // 获取所有建筑数据
        List<BuildingData> allBuildings = GameDataSystem.Instance.GetBuildingDataManager().GetAllBuildingData();
        if (allBuildings == null || allBuildings.Count == 0)
        {
            Debug.LogError($"NPC[{_npcSelfID}]无法获取任何建筑数据");
            return false;
        }
        
        // 筛选出符合类型的建筑
        List<BuildingData> targetBuildings = new List<BuildingData>();
        
        foreach (BuildingData building in allBuildings)
        {
            Debug.Log($"NPC[{_npcSelfID}]检查建筑{building.ID}，类型是{building.FunctionType}");
            
            if (building.FunctionType == buildingType)
            {
                if (buildingType == BuildingFunctionType.Shop)
                {
                    // 如果是Shop类型，排除已访问过的建筑
                    if (!_visitedBuildings.Contains(building.ID))
                    {
                        targetBuildings.Add(building);
                    }
                }
                else if (buildingType == BuildingFunctionType.Airport)
                {
                    // 如果是Airport类型，直接添加
                    targetBuildings.Add(building);
                }
            }
        }
        
        Debug.Log($"NPC[{_npcSelfID}]找到{targetBuildings.Count}个{buildingType}类型的建筑");
        
        if (targetBuildings.Count == 0)
        {
            Debug.LogError($"NPC[{_npcSelfID}]无法找到类型为{buildingType}的建筑");
            return false;
        }
        
        // 随机选择一个目标建筑
        BuildingData targetBuilding = targetBuildings[Random.Range(0, targetBuildings.Count)];
        Debug.Log($"NPC[{_npcSelfID}]选择建筑{targetBuilding.ID}作为目标");
        
        // 开始移动
        FindBuildingAndMove(targetBuilding.ID);
        return true;
    }

    /// <summary>
    /// 沿着路径移动
    /// </summary>
    private void MoveAlongPath()
    {
        if (_currentPath == null || _currentPath.Count == 0)
        {
            return;
        }
        
        // 获取当前目标点并从队列中移除
        Vector3Int targetGridPos = _currentPath.Dequeue();
        
        // 获取NPC当前数据
        NPCData npcData = GameDataSystem.Instance.GetNPCDataManager().GetNPCData(_npcSelfID);
        if (npcData == null)
        {
            return;
        }
        
        // 更新NPC位置
        npcData.UpdateData(new NPCData(
            npcData.ID,
            targetGridPos.x,
            targetGridPos.y,
            targetGridPos.z,
            npcData.State,
            npcData.ModelName
        ));
        
        // 更新NPC数据
        GameDataSystem.Instance.GetNPCDataManager().UpdateNPCData(npcData);
        
        // 检查队列是否为空（到达终点）
        if (_currentPath.Count == 0)
        {
            // 更改状态为空闲
            npcData.UpdateData(new NPCData(
                npcData.ID,
                npcData.PosX,
                npcData.PosY,
                npcData.PosZ,
                (int)NPCStateType.Idle, // 改为空闲状态
                npcData.ModelName
            ));
            GameDataSystem.Instance.GetNPCDataManager().UpdateNPCData(npcData);
            
            // 获取到达的建筑ID
            BuildingData currentBuilding = GetBuildingAtPosition(targetGridPos);
            if (currentBuilding != null)
            {
                Debug.Log($"NPC[{_npcSelfID}]到达建筑{currentBuilding.ID}位置");
                
                // 输出当前已访问建筑列表
                string visitedList = string.Join(", ", _visitedBuildings.ToArray());
                Debug.Log($"NPC[{_npcSelfID}]当前已访问建筑: [{visitedList}]");
                
                // 如果是Shop类型，记录为已访问
                Debug.Log($"NPC[{_npcSelfID}]到达的建筑{currentBuilding.ID}类型是{currentBuilding.FunctionType}");
                
                if (currentBuilding.FunctionType == BuildingFunctionType.Shop)
                {
                    // 检查是否已经访问过这个建筑
                    if (!_visitedBuildings.Contains(currentBuilding.ID))
                    {
                        _visitedBuildings.Add(currentBuilding.ID);
                        Debug.Log($"NPC[{_npcSelfID}]添加建筑{currentBuilding.ID}到已访问列表");
                    }
                    else
                    {
                        Debug.Log($"NPC[{_npcSelfID}]已经访问过建筑{currentBuilding.ID}");
                    }
                    
                    // 输出更新后的已访问建筑列表
                    visitedList = string.Join(", ", _visitedBuildings.ToArray());
                    Debug.Log($"NPC[{_npcSelfID}]更新后已访问建筑: [{visitedList}], 数量: {_visitedBuildings.Count}");
                }
                // 如果是Airport类型，销毁自身
                else if (currentBuilding.FunctionType == BuildingFunctionType.Airport)
                {
                    Debug.Log($"NPC[{_npcSelfID}]到达Airport，现在销毁自身");
                    // 清空路径引用
                    _currentPath = null;
                    GameDataSystem.Instance.GetNPCDataManager().UpdateNPCData(_npcSelfID, (int)NPCStateType.Destroy);
                    return;
                }
                else
                {
                    Debug.Log($"NPC[{_npcSelfID}]到达的建筑{currentBuilding.ID}类型不是Shop或Airport，类型是{currentBuilding.FunctionType}");
                }
            }
            else
            {
                Debug.Log($"NPC[{_npcSelfID}]到达位置{targetGridPos}，但没有找到建筑");
            }
            
            // 清空路径引用
            _currentPath = null;
            
            // 更新NPC数据
            GameDataSystem.Instance.GetNPCDataManager().UpdateNPCData(_npcSelfID, (int)NPCStateType.Idle);
        }
    }
    
    /// <summary>
    /// 获取指定位置的建筑
    /// </summary>
    /// <param name="position">目标位置</param>
    /// <returns>建筑数据，如果没有则返回null</returns>
    private BuildingData GetBuildingAtPosition(Vector3Int position)
    {
        // 获取所有建筑数据
        List<BuildingData> allBuildings = GameDataSystem.Instance.GetBuildingDataManager().GetAllBuildingData();
        if (allBuildings == null || allBuildings.Count == 0)
        {
            Debug.LogError($"NPC[{_npcSelfID}]无法获取任何建筑数据");
            return null;
        }
        
        Debug.Log($"NPC[{_npcSelfID}]在位置{position}查找建筑，共有{allBuildings.Count}个建筑");
        
        // 查找位置匹配的建筑
        foreach (BuildingData building in allBuildings)
        {
            Debug.Log($"NPC[{_npcSelfID}]检查建筑{building.ID}，位置: ({building.PosX}, {building.PosY}, {building.PosZ})");
            
            if (building.PosX == position.x && building.PosY == position.y && building.PosZ == position.z)
            {
                Debug.Log($"NPC[{_npcSelfID}]在位置{position}找到建筑{building.ID}");
                return building;
            }
        }
        
        Debug.Log($"NPC[{_npcSelfID}]在位置{position}没有找到建筑");
        return null;
    }
    #endregion

    #region 公共方法
    /// <summary>
    /// NPC被选中（被NPC管理器调用）
    /// </summary>
    public void OnNPCChecked()
    {
        _view.ShowClickNPCWidget();
    }

    /// <summary>
    /// NPC退出选中（被NPC管理器调用）
    /// </summary>
    public void ExitNPCChecked()
    {
        _view.HideClickNPCWidget();
    }
    #endregion

    #region 私有方法
    /// <summary>
    /// 创建NPCView
    /// </summary>
    private void CreateNPCView(NPCData npcData)
    {
        // 实例化预制体
        GameObject go = ResourceManager.Instance.GetPrefab("NPCPrefab");
        // 设置预制体
        go.name = $"NPC_{_npcSelfID}";
        go.transform.SetParent(NPCManager.Instance.GetRoot());
        // 添加NPCView脚本
        _view = go.AddComponent<NPCView>();
    }
    #endregion

    #region 事件监听方法
    /// <summary>
    /// 注册事件监听
    /// </summary>
    private void RegisterEvents()
    {
        // 注册NPC数据变更事件
        EventManager.Instance.AddListener("NPCDataChanged" + _npcSelfID, OnNPCDataChanged);
        // 注册NPC空闲开始事件
         EventManager.Instance.AddListener("NPCIdleStart" + _npcSelfID, OnNPCIdleStart);
        // 注册NPC寻路开始事件
        EventManager.Instance.AddListener("NPCPathfindingStart" + _npcSelfID, OnNPCPathfindingStart);
        // 注册NPC销毁开始事件
        EventManager.Instance.AddListener("NPCDestroyStart" + _npcSelfID, OnNPCDestroyStart);
        // 注册NPC状态结束事件
        EventManager.Instance.AddListener("NPCStateEnd" + _npcSelfID, OnNPCStateEnd);
    }

    /// <summary>
    /// 注销事件监听
    /// </summary>
    private void UnregisterEvents()
    {
        // 注销NPC数据变更事件
        EventManager.Instance.RemoveListener("NPCDataChanged" + _npcSelfID, OnNPCDataChanged);
        // 注销NPC空闲开始事件
         EventManager.Instance.RemoveListener("NPCIdleStart" + _npcSelfID, OnNPCIdleStart);
        // 注销NPC寻路开始事件
        EventManager.Instance.RemoveListener("NPCPathfindingStart" + _npcSelfID, OnNPCPathfindingStart);
        // 注销NPC销毁开始事件
        EventManager.Instance.RemoveListener("NPCDestroyStart" + _npcSelfID, OnNPCDestroyStart);
        // 注销NPC状态结束事件
        EventManager.Instance.RemoveListener("NPCStateEnd" + _npcSelfID, OnNPCStateEnd);
    }

    /// <summary>
    /// 处理NPC数据变更事件
    /// </summary>
    private void OnNPCDataChanged()
    {
        // 更新NPC视图
        NPCData npcData = GameDataSystem.Instance.GetNPCDataManager().GetNPCData(_npcSelfID);
        _view.UpdateView(npcData);
        // 更新状态机
        _npcStateMachine.UpdateState(npcData.State);
    }

    /// <summary>
    /// 处理NPC空闲开始事件
    /// </summary>
    private void OnNPCIdleStart()
    {
        // 空闲开始事件
        Debug.Log($"NPC[{_npcSelfID}]空闲开始");
        
        // 检查是否已经访问了足够数量的Shop建筑
        if (_visitedBuildings.Count < _requiredShopVisits)
        {
            // 寻找未访问过的Shop建筑
            Debug.Log($"NPC[{_npcSelfID}]已访问{_visitedBuildings.Count}个Shop，还需要访问{_requiredShopVisits - _visitedBuildings.Count}个");
            
            // 获取所有Shop类型的建筑
            List<BuildingData> allBuildings = GameDataSystem.Instance.GetBuildingDataManager().GetAllBuildingData();
            List<BuildingData> availableShops = new List<BuildingData>();
            
            foreach (BuildingData building in allBuildings)
            {
                if (building.FunctionType == BuildingFunctionType.Shop && !_visitedBuildings.Contains(building.ID))
                {
                    availableShops.Add(building);
                }
            }
            
            if (availableShops.Count > 0)
            {
                // 还有未访问的Shop建筑，继续寻找
                Debug.Log($"NPC[{_npcSelfID}]还有{availableShops.Count}个未访问的Shop建筑，继续寻找");
                FindBuildingByTypeAndMove(BuildingFunctionType.Shop);
            }
            else
            {
                // 没有未访问的Shop建筑了，即使数量不够也直接去Airport
                Debug.Log($"NPC[{_npcSelfID}]没有未访问的Shop建筑了，直接去Airport");
                FindBuildingByTypeAndMove(BuildingFunctionType.Airport);
            }
        }
        else
        {
            // 已经访问了足够数量的Shop建筑，去Airport
            Debug.Log($"NPC[{_npcSelfID}]已访问{_visitedBuildings.Count}个Shop，达到目标数量{_requiredShopVisits}，现在去Airport");
            FindBuildingByTypeAndMove(BuildingFunctionType.Airport);
        }
    }

    /// <summary>
    /// 处理NPC寻路开始事件
    /// </summary>
    private void OnNPCPathfindingStart()
    {
        //寻路开始事件
        Debug.Log($"NPC[{_npcSelfID}]寻路开始");
    }

    /// <summary>
    /// 处理NPC销毁开始事件
    /// </summary>
    private void OnNPCDestroyStart()
    {
        // 销毁开始事件
        EventManager.Instance.TriggerEvent<string>("NPCDestroyed", _npcSelfID);
    }
    
    /// <summary>
    /// 处理NPC状态结束事件
    /// </summary>
    private void OnNPCStateEnd()
    {
        Debug.Log($"NPC[{_npcSelfID}]状态结束");
    }
    #endregion
}
