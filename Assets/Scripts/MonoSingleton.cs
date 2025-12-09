using UnityEngine;

/// <summary>
/// MonoBehaviour单例基类
/// 提供通用的单例功能，支持DontDestroyOnLoad设置
/// </summary>
/// <typeparam name="T">继承类的类型</typeparam>
public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
{
    // 单例实例
    private static T _instance;

    // 公共静态访问器
    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                //Debug.LogError($"{typeof(T).Name} instance not found! Please ensure it exists in the scene.");
            }
            return _instance;
        }
    }

    /// <summary>
    /// 是否跨场景保持
    /// 子类可以重写此属性来控制是否在场景切换时保持单例对象
    /// </summary>
    protected virtual bool IsDontDestroyOnLoad => false;

    protected virtual void Awake()
    {
        // 单例逻辑
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = (T)this;

        // 根据需要设置DontDestroyOnLoad
        if (IsDontDestroyOnLoad)
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    /// <summary>
    /// 初始化方法(自动注册事件)
    /// </summary>
    public virtual void Initialize()
    {
        RegisterEvents();
    }

    /// <summary>
    /// 销毁时方法(自动注销事件)
    /// </summary>
    protected virtual void OnDestroy()
    {
        // 注销事件
        UnregisterEvents();
        // 清理单例引用
        if (_instance == this)
        {
            _instance = null;
        }
    }

    /// <summary>
    /// 事件注册方法
    /// 子类必须实现此方法来注册所需的事件
    /// </summary>
    protected abstract void RegisterEvents();

    /// <summary>
    /// 事件注销方法
    /// 子类必须实现此方法来注销注册的事件，防止内存泄漏
    /// </summary>
    protected abstract void UnregisterEvents();
}