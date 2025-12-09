using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 岛屿管理器
/// </summary>
public class IslandManager : MonoSingleton<IslandManager>
{
    #region 私有字段
    [SerializeField] private Dictionary<string, IslandController> _islandControllers;// 岛屿控制器字典，键为岛屿ID，值为岛屿控制器
    [SerializeField] private string _clickedIslandID; // 当前点击的岛屿ID
    #endregion

    #region 初始化及生命周期方法
    /// <summary>
    /// 初始化岛屿管理器
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        // 初始化数据
        _islandControllers = new Dictionary<string, IslandController>();
        _clickedIslandID = string.Empty;
    }

    /// <summary>
    /// 当岛屿管理器被销毁时调用
    /// </summary>
    protected override void OnDestroy()
    {
        base.OnDestroy();
        // 销毁所有岛屿
        DestroyAllIsland();
        // 清空字典
        _islandControllers.Clear();
    }

    /// <summary>
    /// 加载岛屿管理器
    /// </summary>
    public void Initialize(List<IslandData> islandDatas)
    {
        base.Initialize();
        UpdateIsland(islandDatas);
    }

    /// <summary>
    /// 更新岛屿（更新或创建时外部调用，内部会根据岛屿ID判断是否存在，不存在则创建，存在则更新）
    /// </summary>
    public void UpdateIsland(List<IslandData> islandDatas)
    {
        foreach (IslandData islandData in islandDatas)
        {
            // 检查岛屿是否已存在
            if (_islandControllers.TryGetValue(islandData.ID, out IslandController islandController))
            {
                // 更新岛屿数据
                GameDataSystem.Instance.GetIslandDataManager().UpdateIslandData(islandData);
            }
            else
            {
                // 创建新岛屿
                CreateIsland(islandData);
            }
        }
    }
    #endregion

    #region 公共方法
    /// <summary>
    /// 通过ID获取岛屿控制器
    /// </summary>
    /// <param name="islandSelfID">岛屿自身ID</param>
    /// <returns>岛屿控制器</returns>
    public IslandController GetIslandController(string islandSelfID)
    {
        if (_islandControllers.TryGetValue(islandSelfID, out IslandController islandController))
        {
            return islandController;
        }
        else
        {
            Debug.LogWarning($"未找到岛屿: ID={islandSelfID}");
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
    /// 创建岛屿（在更新岛屿数据发现岛屿不存在时被调用）
    /// </summary>
    /// <param name="islandData">岛屿数据</param>
    private void CreateIsland(IslandData islandData)
    {
        // 注册岛屿网格
        if (GridManager.Instance.RegisterIsland(islandData))
        {
            // 初始化岛屿控制器
            IslandController islandController = new IslandController(islandData);
            // 添加到管理列表
            _islandControllers[islandData.ID] = islandController;
        }
    }

    /// <summary>
    /// 销毁指定岛屿
    /// </summary>
    /// <param name="islandID">要销毁的岛屿ID</param>
    private void DestroyIsland(string islandID)
    {
        if (_islandControllers.TryGetValue(islandID, out IslandController islandController))
        {
            // 如果当前点击的岛屿是要销毁的岛屿，清空点击状态
            if (_clickedIslandID == islandID)
            {
                _clickedIslandID = string.Empty;
            }
            
            // 检查GridManager和GameDataSystem单例是否存在
            if (GridManager.Instance != null && GameDataSystem.Instance != null)
            {
                // 获取岛屿数据
                IslandData islandData = GameDataSystem.Instance.GetIslandDataManager().GetIslandData(islandID);
                
                // 销毁岛屿网格（只有在岛屿数据不为null时才尝试注销）
                if (islandData != null && GridManager.Instance.UnregisterIsland(islandData))
                {
                    // 销毁岛屿控制器
                    islandController.Destroy();
                    // 从字典中移除
                    _islandControllers.Remove(islandID);
                }
                else
                {
                    Debug.LogWarning($"尝试销毁不存在的岛屿网格: ID={islandID}");
                    // 即使网格注销失败，仍然销毁控制器并移除引用
                    islandController.Destroy();
                    _islandControllers.Remove(islandID);
                }
            }
            else
            {
                // 如果单例已经被销毁，直接销毁控制器并移除引用
                Debug.LogWarning($"单例对象已销毁，无法注销岛屿网格: ID={islandID}");
                islandController.Destroy();
                _islandControllers.Remove(islandID);
            }
        }
        else
        {
            Debug.LogWarning($"尝试销毁不存在的岛屿: ID={islandID}");
        }
    }

    /// <summary>
    /// 销毁全部岛屿
    /// </summary>
    private void DestroyAllIsland()
    {
        // 检查_islandControllers是否为null
        if (_islandControllers != null)
        {
            // 获取所有岛屿ID的副本，避免在遍历时修改集合
            List<string> islandIDs = new List<string>(_islandControllers.Keys);
            // 遍历所有岛屿ID并销毁
            foreach (string islandID in islandIDs)
            {
                try
                {
                    DestroyIsland(islandID);
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"销毁岛屿时发生异常: ID={islandID}, 异常={e.Message}");
                    // 即使发生异常，也继续处理其他岛屿
                }
            }
        }
        // 清空点击状态
        _clickedIslandID = string.Empty;
    }
    #endregion

    #region 事件监听方法
    /// <summary>
    /// 注册事件监听
    /// </summary>
    protected override void RegisterEvents()
    {
        EventManager.Instance.AddListener<string>("ClickedIsland", OnIslandClicked);
        EventManager.Instance.AddListener<string>("IslandDestroyed", OnIslandDestroyed);
    }
    /// <summary>
    /// 注销事件监听
    /// </summary>
    protected override void UnregisterEvents()
    {
        EventManager.Instance.RemoveListener<string>("ClickedIsland", OnIslandClicked);
        EventManager.Instance.RemoveListener<string>("IslandDestroyed", OnIslandDestroyed);
    }

    /// <summary>
    /// 处理岛屿点击事件
    /// </summary>
    /// <param name="islandID">点击的岛屿ID</param>
    private void OnIslandClicked(string islandID)
    {
        if (_clickedIslandID == islandID)
        {
            return;
        }
        if (_clickedIslandID != string.Empty)
        {
            _islandControllers[_clickedIslandID].ExitIslandChecked();
        }
        _clickedIslandID = islandID;
        _islandControllers[islandID].OnIslandChecked();
    }
    
    /// <summary>
    /// 处理岛屿销毁事件
    /// </summary>
    /// <param name="islandID">销毁的岛屿ID</param>
    private void OnIslandDestroyed(string islandID)
    {
        DestroyIsland(islandID);
    }
    #endregion
}
