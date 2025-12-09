using System;
using UnityEngine;

/// <summary>
/// 非MonoBehaviour单例基类
/// 提供线程安全的单例实现，适用于纯C#类
/// </summary>
/// <typeparam name="T">继承类的类型</typeparam>
public abstract class Singleton<T> where T : Singleton<T>, new()
{
    // 单例实例
    private static T _instance;
    
    // 线程安全锁对象
    private static readonly object _lock = new object();
    
    // 是否已初始化标志
    private bool _isInitialized = false;

    /// <summary>
    /// 公共静态访问器（线程安全）
    /// </summary>
    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new T();
                        _instance.Initialize();
                    }
                }
            }
            return _instance;
        }
    }

    /// <summary>
    /// 构造函数（保护级别，防止外部实例化）
    /// </summary>
    protected Singleton()
    {
        // 防止重复初始化
        if (_instance != null)
        {
            throw new InvalidOperationException($"{typeof(T).Name} 单例实例已存在！");
        }
    }

    /// <summary>
    /// 初始化方法（自动注册事件）
    /// 确保只初始化一次
    /// </summary>
    public virtual void Initialize()
    {
        if (_isInitialized)
        {
            Debug.LogWarning($"{typeof(T).Name} 已经初始化过，跳过重复初始化");
            return;
        }
        _isInitialized = true;
    }

    /// <summary>
    /// 销毁单例实例
    /// 用于清理资源和释放内存
    /// </summary>
    public static void DestroyInstance()
    {
        if (_instance != null)
        {
            lock (_lock)
            {
                if (_instance != null)
                {
                    _instance.OnDestroy();
                    _instance = null;
                    Debug.Log($"{typeof(T).Name} 单例已销毁");
                }
            }
        }
    }

    /// <summary>
    /// 销毁时方法
    /// 子类可以重写此方法来实现特定的清理逻辑
    /// </summary>
    protected virtual void OnDestroy()
    {
        // 默认实现为空，子类可以重写
    }

    /// <summary>
    /// 检查单例是否已初始化
    /// </summary>
    public static bool IsInitialized => _instance != null && _instance._isInitialized;
}
