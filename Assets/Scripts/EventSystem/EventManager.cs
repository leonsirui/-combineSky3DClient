using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 统一字典事件管理器 - 所有事件类型共用一个字典
/// </summary>
public class EventManager : Singleton<EventManager>
{
    #region 事件字典定义
    private Dictionary<string, Delegate> _eventDictionary = new Dictionary<string, Delegate>();
    #endregion

    #region 无参数事件方法
    /// <summary>
    /// 注册无参数事件监听器
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <param name="listener">事件监听器</param>
    public void AddListener(string eventName, Action listener)
    {
        if (string.IsNullOrEmpty(eventName))
        {
            Debug.LogError("事件名称不能为空");
            return;
        }

        if (_eventDictionary.ContainsKey(eventName))
        {
            _eventDictionary[eventName] = Delegate.Combine(_eventDictionary[eventName], listener);
        }
        else
        {
            _eventDictionary.Add(eventName, listener);
        }
    }

    /// <summary>
    /// 移除无参数事件监听器
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <param name="listener">事件监听器</param>
    public void RemoveListener(string eventName, Action listener)
    {
        if (_eventDictionary.ContainsKey(eventName))
        {
            _eventDictionary[eventName] = Delegate.Remove(_eventDictionary[eventName], listener);
            if (_eventDictionary[eventName] == null)
            {
                _eventDictionary.Remove(eventName);
            }
        }
    }

    /// <summary>
    /// 触发无参数事件
    /// </summary>
    /// <param name="eventName">事件名称</param>
    public void TriggerEvent(string eventName)
    {
        if (_eventDictionary.ContainsKey(eventName))
        {
            try
            {
                var action = _eventDictionary[eventName] as Action;
                action?.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError($"触发事件 {eventName} 时发生错误: {e.Message}");
            }
        }
    }
    #endregion

    #region 一个参数事件方法
    /// <summary>
    /// 注册一个参数事件监听器
    /// </summary>
    /// <typeparam name="T">参数类型</typeparam>
    /// <param name="eventName">事件名称</param>
    /// <param name="listener">事件监听器</param>
    public void AddListener<T>(string eventName, Action<T> listener)
    {
        if (string.IsNullOrEmpty(eventName))
        {
            Debug.LogError("事件名称不能为空");
            return;
        }

        if (_eventDictionary.ContainsKey(eventName))
        {
            _eventDictionary[eventName] = Delegate.Combine(_eventDictionary[eventName], listener);
        }
        else
        {
            _eventDictionary.Add(eventName, listener);
        }
    }

    /// <summary>
    /// 移除一个参数事件监听器
    /// </summary>
    /// <typeparam name="T">参数类型</typeparam>
    /// <param name="eventName">事件名称</param>
    /// <param name="listener">事件监听器</param>
    public void RemoveListener<T>(string eventName, Action<T> listener)
    {
        if (_eventDictionary.ContainsKey(eventName))
        {
            _eventDictionary[eventName] = Delegate.Remove(_eventDictionary[eventName], listener);
            if (_eventDictionary[eventName] == null)
            {
                _eventDictionary.Remove(eventName);
            }
        }
    }

    /// <summary>
    /// 触发一个参数事件
    /// </summary>
    /// <typeparam name="T">参数类型</typeparam>
    /// <param name="eventName">事件名称</param>
    /// <param name="eventData">事件数据</param>
    public void TriggerEvent<T>(string eventName, T eventData)
    {
        if (_eventDictionary.ContainsKey(eventName))
        {
            try
            {
                var action = _eventDictionary[eventName] as Action<T>;
                action?.Invoke(eventData);
            }
            catch (Exception e)
            {
                Debug.LogError($"触发事件 {eventName} 时发生错误: {e.Message}");
            }
        }
    }
    #endregion

    #region 两个参数事件方法
    /// <summary>
    /// 注册两个参数事件监听器
    /// </summary>
    /// <typeparam name="T1">第一个参数类型</typeparam>
    /// <typeparam name="T2">第二个参数类型</typeparam>
    /// <param name="eventName">事件名称</param>
    /// <param name="listener">事件监听器</param>
    public void AddListener<T1, T2>(string eventName, Action<T1, T2> listener)
    {
        if (string.IsNullOrEmpty(eventName))
        {
            Debug.LogError("事件名称不能为空");
            return;
        }

        if (_eventDictionary.ContainsKey(eventName))
        {
            _eventDictionary[eventName] = Delegate.Combine(_eventDictionary[eventName], listener);
        }
        else
        {
            _eventDictionary.Add(eventName, listener);
        }
    }

    /// <summary>
    /// 移除两个参数事件监听器
    /// </summary>
    /// <typeparam name="T1">第一个参数类型</typeparam>
    /// <typeparam name="T2">第二个参数类型</typeparam>
    /// <param name="eventName">事件名称</param>
    /// <param name="listener">事件监听器</param>
    public void RemoveListener<T1, T2>(string eventName, Action<T1, T2> listener)
    {
        if (_eventDictionary.ContainsKey(eventName))
        {
            _eventDictionary[eventName] = Delegate.Remove(_eventDictionary[eventName], listener);
            if (_eventDictionary[eventName] == null)
            {
                _eventDictionary.Remove(eventName);
            }
        }
    }

    /// <summary>
    /// 触发两个参数事件
    /// </summary>
    /// <typeparam name="T1">第一个参数类型</typeparam>
    /// <typeparam name="T2">第二个参数类型</typeparam>
    /// <param name="eventName">事件名称</param>
    /// <param name="data1">第一个事件数据</param>
    /// <param name="data2">第二个事件数据</param>
    public void TriggerEvent<T1, T2>(string eventName, T1 data1, T2 data2)
    {
        if (_eventDictionary.ContainsKey(eventName))
        {
            try
            {
                var action = _eventDictionary[eventName] as Action<T1, T2>;
                action?.Invoke(data1, data2);
            }
            catch (Exception e)
            {
                Debug.LogError($"触发事件 {eventName} 时发生错误: {e.Message}");
            }
        }
    }
    #endregion

    #region 便捷方法
    /// <summary>
    /// 检查事件是否已注册监听器
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <returns>是否存在监听器</returns>
    public bool HasListener(string eventName)
    {
        return _eventDictionary.ContainsKey(eventName);
    }

    /// <summary>
    /// 检查特定类型的无参数事件是否已注册监听器
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <returns>是否存在监听器</returns>
    public bool HasActionListener(string eventName)
    {
        return _eventDictionary.ContainsKey(eventName) && _eventDictionary[eventName] is Action;
    }

    /// <summary>
    /// 检查特定类型的一个参数事件是否已注册监听器
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <returns>是否存在监听器</returns>
    public bool HasAction1Listener<T>(string eventName)
    {
        return _eventDictionary.ContainsKey(eventName) && _eventDictionary[eventName] is Action<T>;
    }

    /// <summary>
    /// 检查特定类型的两个参数事件是否已注册监听器
    /// </summary>
    /// <param name="eventName">事件名称</param>
    /// <returns>是否存在监听器</returns>
    public bool HasAction2Listener<T1, T2>(string eventName)
    {
        return _eventDictionary.ContainsKey(eventName) && _eventDictionary[eventName] is Action<T1, T2>;
    }

    /// <summary>
    /// 获取事件监听器数量统计
    /// </summary>
    /// <returns>事件监听器总数</returns>
    public int GetListenerCount()
    {
        return _eventDictionary.Count;
    }
    #endregion

    #region 清理方法
    /// <summary>
    /// 清空所有事件监听器
    /// </summary>
    public void Clear()
    {
        _eventDictionary.Clear();
    }
    #endregion
}