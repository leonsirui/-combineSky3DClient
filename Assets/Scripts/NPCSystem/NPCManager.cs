using System.Collections.Generic;
using UnityEngine;

public class NPCManager : MonoSingleton<NPCManager>
{
    #region 私有字段
    [SerializeField] private Dictionary<string, NPCController> _npcControllers;// NPC控制器字典，键为NPCID，值为NPC控制器
    [SerializeField] private string _clickedNPCID; // 当前点击的NPCID
    #endregion

    #region 初始化及生命周期方法
    /// <summary>
    /// 初始化NPC管理器
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        // 初始化数据
        _npcControllers = new Dictionary<string, NPCController>();
        _clickedNPCID = string.Empty;
    }

    /// <summary>
    /// 当NPC管理器被销毁时调用
    /// </summary>
    protected override void OnDestroy()
    {
        base.OnDestroy();
        // 销毁所有NPC
        DestroyAllNPC();
        // 清空字典
        _npcControllers.Clear();
    }
    
    /// <summary>
    /// 每帧更新（调用所有NPC控制器的Update方法）
    /// </summary>
    private void Update()
    {
        foreach (NPCController npcController in _npcControllers.Values)
        {
            npcController.Update();
        }
    }

    /// <summary>
    /// 加载NPC管理器
    /// </summary>
    public void Initialize(List<NPCData> npcDatas)
    {
        base.Initialize();
        UpdateNPC(npcDatas);
    }

    /// <summary>
    /// 更新NPC（更新或创建时外部调用，内部会根据NPCID判断是否存在，不存在则创建，存在则更新）
    /// </summary>
    public void UpdateNPC(List<NPCData> npcDatas)
    {
        foreach (NPCData npcData in npcDatas)
        {
            // 检查NPC是否已存在
            if (_npcControllers.TryGetValue(npcData.ID, out NPCController npcController))
            {
                // 更新NPC数据
                GameDataSystem.Instance.GetNPCDataManager().UpdateNPCData(npcData);
            }
            else
            {
                // 创建新NPC
                CreateNPC(npcData);
            }
        }
    }
    #endregion

    #region 公共方法
    /// <summary>
    /// 通过ID获取NPC控制器
    /// </summary>
    /// <param name="npcSelfID">NPC自身ID</param>
    /// <returns>NPC控制器</returns>
    public NPCController GetNPCController(string npcSelfID)
    {
        if (_npcControllers.TryGetValue(npcSelfID, out NPCController npcController))
        {
            return npcController;
        }
        else
        {
            Debug.LogWarning($"未找到NPC: ID={npcSelfID}");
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
    /// 创建NPC（在更新NPC数据发现NPC不存在时被调用）
    /// </summary>
    /// <param name="npcData">NPC数据</param>
    private void CreateNPC(NPCData npcData)
    {
        Debug.Log($"创建NPC: ID={npcData.ID}");
        // 初始化NPC控制器
        NPCController npcController = new NPCController(npcData);
        // 添加到管理列表
        _npcControllers[npcData.ID] = npcController;
    }

    /// <summary>
    /// 销毁指定NPC
    /// </summary>
    /// <param name="npcID">要销毁的NPCID</param>
    private void DestroyNPC(string npcID)
    {
        if (_npcControllers.TryGetValue(npcID, out NPCController npcController))
        {
            // 如果当前点击的NPC是要销毁的NPC，清空点击状态
            if (_clickedNPCID == npcID)
            {
                _clickedNPCID = string.Empty;
            }
            
            // 检查GridManager和GameDataSystem单例是否存在
            if (GridManager.Instance != null && GameDataSystem.Instance != null)
            {
                // 获取NPC数据
                NPCData npcData = GameDataSystem.Instance.GetNPCDataManager().GetNPCData(npcID);
                
                // 销毁NPC网格（只有在NPC数据不为null时才尝试注销）
                if (npcData != null)
                {
                    // 销毁NPC控制器
                    npcController.Destroy();
                    // 从字典中移除
                    _npcControllers.Remove(npcID);
                }
                else
                {
                    Debug.LogWarning($"尝试销毁不存在的NPC网格: ID={npcID}");
                    // 即使网格注销失败，仍然销毁控制器并移除引用
                    npcController.Destroy();
                    _npcControllers.Remove(npcID);
                }
            }
            else
            {
                npcController.Destroy();
                _npcControllers.Remove(npcID);
            }
        }
        else
        {
            Debug.LogWarning($"尝试销毁不存在的NPC: ID={npcID}");
        }
    }

    /// <summary>
    /// 销毁全部NPC
    /// </summary>
    private void DestroyAllNPC()
    {
        // 检查_npcControllers是否为null
        if (_npcControllers != null)
        {
            // 获取所有NPCID的副本，避免在遍历时修改集合
            List<string> npcIDs = new List<string>(_npcControllers.Keys);
            // 遍历所有NPCID并销毁
            foreach (string npcID in npcIDs)
            {
                try
                {
                    DestroyNPC(npcID);
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"销毁NPC时发生异常: ID={npcID}, 异常={e.Message}");
                    // 即使发生异常，也继续处理其他NPC
                }
            }
        }
        // 清空点击状态
        _clickedNPCID = string.Empty;
    }
    #endregion

    #region 事件监听方法
    /// <summary>
    /// 注册事件监听
    /// </summary>
    protected override void RegisterEvents()
    {
        EventManager.Instance.AddListener<string>("ClickedNPC", OnNPCClicked);
        EventManager.Instance.AddListener<string>("NPCDestroyed", OnNPCDestroyed);
    }
    /// <summary>
    /// 注销事件监听
    /// </summary>
    protected override void UnregisterEvents()
    {
        EventManager.Instance.RemoveListener<string>("ClickedNPC", OnNPCClicked);
        EventManager.Instance.RemoveListener<string>("NPCDestroyed", OnNPCDestroyed);
    }

    /// <summary>
    /// 处理NPC点击事件
    /// </summary>
    /// <param name="npcID">点击的NPCID</param>
    private void OnNPCClicked(string npcID)
    {
        if (_clickedNPCID == npcID)
        {
            return;
        }
        if (_clickedNPCID != string.Empty)
        {
            _npcControllers[_clickedNPCID].ExitNPCChecked();
        }
        _clickedNPCID = npcID;
        _npcControllers[npcID].OnNPCChecked();
    }
    
    /// <summary>
    /// 处理NPC销毁事件
    /// </summary>
    /// <param name="npcID">销毁的NPCID</param>
    private void OnNPCDestroyed(string npcID)
    {
        DestroyNPC(npcID);
    }
    #endregion
}
