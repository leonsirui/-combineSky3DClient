using System.Collections.Generic;
using UnityEngine;

public class BridgeManager : MonoSingleton<BridgeManager>
{
    #region 私有字段
    [SerializeField] private Dictionary<string, BridgeController> _bridgeControllers;// 桥梁控制器字典，键为桥梁ID，值为桥梁控制器
    [SerializeField] private string _clickedBridgeID; // 当前点击的桥梁ID
    #endregion

    #region 初始化及生命周期方法
    /// <summary>
    /// 初始化桥梁管理器
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        // 初始化数据
        _bridgeControllers = new Dictionary<string, BridgeController>();
        _clickedBridgeID = string.Empty;
    }

    /// <summary>
    /// 当桥梁管理器被销毁时调用
    /// </summary>
    protected override void OnDestroy()
    {
        base.OnDestroy();
        // 销毁所有桥梁
        DestroyAllBridge();
        // 清空字典
        _bridgeControllers.Clear();
    }

    /// <summary>
    /// 加载桥梁管理器
    /// </summary>
    public void Initialize(List<BridgeData> bridgeDatas)
    {
        base.Initialize();
        UpdateBridge(bridgeDatas);
    }

    /// <summary>
    /// 更新桥梁（更新或创建时外部调用，内部会根据桥梁ID判断是否存在，不存在则创建，存在则更新）
    /// </summary>
    /// <param name="bridgeDatas">桥梁数据列表</param>
    public void UpdateBridge(List<BridgeData> bridgeDatas)
    {
        foreach (BridgeData bridgeData in bridgeDatas)
        {
            // 检查桥梁是否已存在
            if (_bridgeControllers.TryGetValue(bridgeData.ID, out BridgeController bridgeController))
            {
                // 更新桥梁数据
                GameDataSystem.Instance.GetBridgeDataManager().UpdateBridgeData(bridgeData);
            }
            else
            {
                // 创建新桥梁
                CreateBridge(bridgeData);
            }
        }
    }
    #endregion

    #region 公共方法
    /// <summary>
    /// 通过ID获取桥梁控制器
    /// </summary>
    /// <param name="bridgeSelfID">桥梁自身ID</param>
    /// <returns>桥梁控制器</returns>
    public BridgeController GetBridgeController(string bridgeSelfID)
    {
        if (_bridgeControllers.TryGetValue(bridgeSelfID, out BridgeController bridgeController))
        {
            return bridgeController;
        }
        else
        {
            Debug.LogWarning($"未找到桥梁: ID={bridgeSelfID}");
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
    /// 创建桥梁（在更新桥梁数据发现桥梁不存在时被调用）
    /// </summary>
    /// <param name="bridgeData">桥梁数据</param>
    private void CreateBridge(BridgeData bridgeData)
    {
        // 注册桥梁网格
        if (GridManager.Instance.RegisterBridge(bridgeData))
        {
            // 初始化桥梁控制器
            BridgeController bridgeController = new BridgeController(bridgeData);
            // 添加到管理列表
            _bridgeControllers[bridgeData.ID] = bridgeController;
        }
    }

    /// <summary>
    /// 销毁指定桥梁
    /// </summary>
    /// <param name="bridgeID">要销毁的桥梁ID</param>
    private void DestroyBridge(string bridgeID)
    {
        if (_bridgeControllers.TryGetValue(bridgeID, out BridgeController bridgeController))
        {
            // 如果当前点击的桥梁是要销毁的桥梁，清空点击状态
            if (_clickedBridgeID == bridgeID)
            {
                _clickedBridgeID = string.Empty;
            }
            // 检查GridManager和GameDataSystem单例是否存在
            if (GridManager.Instance != null && GameDataSystem.Instance != null)
            {
                // 获取桥梁数据
                BridgeData bridgeData = GameDataSystem.Instance.GetBridgeDataManager().GetBridgeData(bridgeID);
                
                // 销毁桥梁网格（只有在桥梁数据不为null时才尝试注销）
                if (bridgeData != null && GridManager.Instance.UnregisterBridge(bridgeData))
                {
                    // 销毁桥梁控制器
                    bridgeController.Destroy();
                    // 从字典中移除
                    _bridgeControllers.Remove(bridgeID);
                }
                else
                {
                    Debug.LogWarning($"尝试销毁不存在的桥梁网格: ID={bridgeID}");
                    // 即使网格注销失败，仍然销毁控制器并移除引用
                    bridgeController.Destroy();
                    _bridgeControllers.Remove(bridgeID);
                }
            }
            else
            {
                // 如果单例已经被销毁，直接销毁控制器并移除引用
                Debug.LogWarning($"单例对象已销毁，无法注销桥梁网格: ID={bridgeID}");
                bridgeController.Destroy();
                _bridgeControllers.Remove(bridgeID);
            }
        }
        else
        {
            Debug.LogWarning($"尝试销毁不存在的桥梁: ID={bridgeID}");
        }
    }

    /// <summary>
    /// 销毁全部桥梁
    /// </summary>
    private void DestroyAllBridge()
    {
        // 检查_bridgeControllers是否为null
        if (_bridgeControllers != null)
        {
            // 获取所有桥梁ID的副本，避免在遍历时修改集合
            List<string> bridgeIDs = new List<string>(_bridgeControllers.Keys);
            // 遍历所有桥梁ID并销毁
            foreach (string bridgeID in bridgeIDs)
            {
                try
                {
                    DestroyBridge(bridgeID);
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"销毁桥梁时发生异常: ID={bridgeID}, 异常={e.Message}");
                    // 即使发生异常，也继续处理其他桥梁
                }
            }
        }
        // 清空点击状态
        _clickedBridgeID = string.Empty;
    }
    #endregion

    #region 事件监听方法
    /// <summary>
    /// 注册事件监听
    /// </summary>
    protected override void RegisterEvents()
    {
        EventManager.Instance.AddListener<string>("ClickedBridge", OnBridgeClicked);
        EventManager.Instance.AddListener<string>("BridgeDestroyed", OnBridgeDestroyed);
    }
    /// <summary>
    /// 注销事件监听
    /// </summary>
    protected override void UnregisterEvents()
    {
        EventManager.Instance.RemoveListener<string>("ClickedBridge", OnBridgeClicked);
        EventManager.Instance.RemoveListener<string>("BridgeDestroyed", OnBridgeDestroyed);
    }

    /// <summary>
    /// 处理桥梁点击事件
    /// </summary>
    /// <param name="bridgeID">点击的桥梁ID</param>
    private void OnBridgeClicked(string bridgeID)
    {
        
    }

    /// <summary>
    /// 处理桥梁销毁事件
    /// </summary>
    /// <param name="bridgeID">销毁的桥梁ID</param>
    private void OnBridgeDestroyed(string bridgeID)
    {
        
    }
    #endregion
}