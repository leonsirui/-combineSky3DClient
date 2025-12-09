using System;
using UnityEngine;

/// <summary>
/// 事件管理器使用示例 - 展示各种事件类型的实际应用
/// </summary>
public class EventManagerExample : MonoBehaviour
{
    #region 事件常量定义
    // 无参数事件
    public const string GAME_STARTED = "GameStarted";
    public const string GAME_PAUSED = "GamePaused";
    public const string GAME_RESUMED = "GameResumed";
    
    // 一个参数事件
    public const string PLAYER_LEVEL_UP = "PlayerLevelUp";
    public const string ITEM_COLLECTED = "ItemCollected";
    public const string PLAYER_HEALTH_CHANGED = "PlayerHealthChanged";
    
    // 两个参数事件
    public const string PLAYER_POSITION_CHANGED = "PlayerPositionChanged";
    public const string PLAYER_SCORE_UPDATED = "PlayerScoreUpdated";
    public const string PLAYER_ATTACK = "PlayerAttack";
    #endregion

    #region 事件数据结构
    /// <summary>
    /// 玩家升级事件数据
    /// </summary>
    public struct PlayerLevelUpEvent
    {
        public int playerId;
        public int oldLevel;
        public int newLevel;
        public DateTime timestamp;
    }

    /// <summary>
    /// 物品收集事件数据
    /// </summary>
    public struct ItemCollectedEvent
    {
        public string itemId;
        public string itemName;
        public int quantity;
        public Vector3 collectionPosition;
    }

    /// <summary>
    /// 玩家攻击事件数据
    /// </summary>
    public struct PlayerAttackEvent
    {
        public int attackerId;
        public int targetId;
        public float damage;
        public Vector3 attackPosition;
    }
    #endregion

    #region 初始化方法
    void Start()
    {
        // 注册事件监听器
        RegisterEventListeners();
        
        // 模拟触发各种事件
        SimulateEvents();
    }

    void OnDestroy()
    {
        // 注销事件监听器
        UnregisterEventListeners();
    }
    #endregion

    #region 事件注册与注销
    /// <summary>
    /// 注册所有事件监听器
    /// </summary>
    private void RegisterEventListeners()
    {
        // 注册无参数事件
        EventManager.Instance.AddListener(GAME_STARTED, OnGameStarted);
        EventManager.Instance.AddListener(GAME_PAUSED, OnGamePaused);
        EventManager.Instance.AddListener(GAME_RESUMED, OnGameResumed);
        
        // 注册一个参数事件
        EventManager.Instance.AddListener<PlayerLevelUpEvent>(PLAYER_LEVEL_UP, OnPlayerLevelUp);
        EventManager.Instance.AddListener<ItemCollectedEvent>(ITEM_COLLECTED, OnItemCollected);
        EventManager.Instance.AddListener<float>(PLAYER_HEALTH_CHANGED, OnPlayerHealthChanged);
        
        // 注册两个参数事件
        EventManager.Instance.AddListener<Vector3, Quaternion>(PLAYER_POSITION_CHANGED, OnPlayerPositionChanged);
        EventManager.Instance.AddListener<int, int>(PLAYER_SCORE_UPDATED, OnPlayerScoreUpdated);
        EventManager.Instance.AddListener<PlayerAttackEvent, bool>(PLAYER_ATTACK, OnPlayerAttack);
    }

    /// <summary>
    /// 注销所有事件监听器
    /// </summary>
    private void UnregisterEventListeners()
    {
        // 注销无参数事件
        EventManager.Instance.RemoveListener(GAME_STARTED, OnGameStarted);
        EventManager.Instance.RemoveListener(GAME_PAUSED, OnGamePaused);
        EventManager.Instance.RemoveListener(GAME_RESUMED, OnGameResumed);
        
        // 注销一个参数事件
        EventManager.Instance.RemoveListener<PlayerLevelUpEvent>(PLAYER_LEVEL_UP, OnPlayerLevelUp);
        EventManager.Instance.RemoveListener<ItemCollectedEvent>(ITEM_COLLECTED, OnItemCollected);
        EventManager.Instance.RemoveListener<float>(PLAYER_HEALTH_CHANGED, OnPlayerHealthChanged);
        
        // 注销两个参数事件
        EventManager.Instance.RemoveListener<Vector3, Quaternion>(PLAYER_POSITION_CHANGED, OnPlayerPositionChanged);
        EventManager.Instance.RemoveListener<int, int>(PLAYER_SCORE_UPDATED, OnPlayerScoreUpdated);
        EventManager.Instance.RemoveListener<PlayerAttackEvent, bool>(PLAYER_ATTACK, OnPlayerAttack);
    }
    #endregion

    #region 事件处理方法
    // 无参数事件处理方法
    private void OnGameStarted()
    {
        Debug.Log("游戏开始事件触发");
        // 执行游戏开始逻辑
        InitializeGameSystems();
    }

    private void OnGamePaused()
    {
        Debug.Log("游戏暂停事件触发");
        // 执行游戏暂停逻辑
        PauseGameSystems();
    }

    private void OnGameResumed()
    {
        Debug.Log("游戏恢复事件触发");
        // 执行游戏恢复逻辑
        ResumeGameSystems();
    }

    // 一个参数事件处理方法
    private void OnPlayerLevelUp(PlayerLevelUpEvent levelUpEvent)
    {
        Debug.Log($"玩家 {levelUpEvent.playerId} 从 {levelUpEvent.oldLevel} 级升级到 {levelUpEvent.newLevel} 级");
        // 执行玩家升级逻辑
        UpdatePlayerStats(levelUpEvent.playerId, levelUpEvent.newLevel);
    }

    private void OnItemCollected(ItemCollectedEvent itemEvent)
    {
        Debug.Log($"收集物品: {itemEvent.itemName} (ID: {itemEvent.itemId}), 数量: {itemEvent.quantity}");
        // 执行物品收集逻辑
        AddItemToInventory(itemEvent.itemId, itemEvent.quantity);
    }

    private void OnPlayerHealthChanged(float health)
    {
        Debug.Log($"玩家生命值变化: {health}");
        // 更新UI显示
        UpdateHealthUI(health);
    }

    // 两个参数事件处理方法
    private void OnPlayerPositionChanged(Vector3 position, Quaternion rotation)
    {
        Debug.Log($"玩家位置变化: {position}, 旋转: {rotation}");
        // 更新玩家位置相关逻辑
        UpdatePlayerTransform(position, rotation);
    }

    private void OnPlayerScoreUpdated(int score, int combo)
    {
        Debug.Log($"玩家得分更新: 分数={score}, 连击数={combo}");
        // 更新分数显示
        UpdateScoreUI(score, combo);
    }

    private void OnPlayerAttack(PlayerAttackEvent attackEvent, bool isCritical)
    {
        string criticalText = isCritical ? "(暴击!)" : "";
        Debug.Log($"玩家攻击: 攻击者={attackEvent.attackerId}, 目标={attackEvent.targetId}, 伤害={attackEvent.damage} {criticalText}");
        // 处理攻击逻辑
        ProcessAttackDamage(attackEvent.attackerId, attackEvent.targetId, attackEvent.damage, isCritical);
    }
    #endregion

    #region 模拟事件触发
    /// <summary>
    /// 模拟各种事件的触发
    /// </summary>
    private void SimulateEvents()
    {
        // 触发无参数事件
        EventManager.Instance.TriggerEvent(GAME_STARTED);
        
        // 触发一个参数事件
        EventManager.Instance.TriggerEvent<PlayerLevelUpEvent>(PLAYER_LEVEL_UP, new PlayerLevelUpEvent
        {
            playerId = 1,
            oldLevel = 5,
            newLevel = 6,
            timestamp = DateTime.Now
        });
        
        EventManager.Instance.TriggerEvent<ItemCollectedEvent>(ITEM_COLLECTED, new ItemCollectedEvent
        {
            itemId = "item_gold_coin",
            itemName = "金币",
            quantity = 10,
            collectionPosition = new Vector3(10, 2, 5)
        });
        
        EventManager.Instance.TriggerEvent<float>(PLAYER_HEALTH_CHANGED, 85.5f);
        
        // 触发两个参数事件
        EventManager.Instance.TriggerEvent<Vector3, Quaternion>(PLAYER_POSITION_CHANGED, 
            new Vector3(15, 0, 20), Quaternion.Euler(0, 45, 0));
        
        EventManager.Instance.TriggerEvent<int, int>(PLAYER_SCORE_UPDATED, 1250, 3);
        
        EventManager.Instance.TriggerEvent<PlayerAttackEvent, bool>(PLAYER_ATTACK, 
            new PlayerAttackEvent
            {
                attackerId = 1,
                targetId = 2,
                damage = 25.5f,
                attackPosition = new Vector3(12, 1, 18)
            }, 
            true); // 暴击攻击
    }
    #endregion

    #region 实际业务逻辑方法（示例）
    private void InitializeGameSystems()
    {
        Debug.Log("初始化游戏系统...");
    }

    private void PauseGameSystems()
    {
        Debug.Log("暂停游戏系统...");
    }

    private void ResumeGameSystems()
    {
        Debug.Log("恢复游戏系统...");
    }

    private void UpdatePlayerStats(int playerId, int newLevel)
    {
        Debug.Log($"更新玩家 {playerId} 的统计数据到 {newLevel} 级");
    }

    private void AddItemToInventory(string itemId, int quantity)
    {
        Debug.Log($"将 {quantity} 个 {itemId} 添加到背包");
    }

    private void UpdateHealthUI(float health)
    {
        Debug.Log($"更新生命值UI显示: {health}");
    }

    private void UpdatePlayerTransform(Vector3 position, Quaternion rotation)
    {
        Debug.Log($"更新玩家变换: 位置={position}, 旋转={rotation}");
    }

    private void UpdateScoreUI(int score, int combo)
    {
        Debug.Log($"更新分数UI: 分数={score}, 连击={combo}");
    }

    private void ProcessAttackDamage(int attackerId, int targetId, float damage, bool isCritical)
    {
        Debug.Log($"处理攻击伤害: 攻击者={attackerId}, 目标={targetId}, 伤害={damage}, 暴击={isCritical}");
    }
    #endregion

}