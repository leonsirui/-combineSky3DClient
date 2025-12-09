using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 倒计时管理器
/// </summary>
public class CountdownManager : MonoSingleton<GameManager>
{
    #region 私有字段
    private Dictionary<string, Coroutine> _countdowns = new Dictionary<string, Coroutine>(); // 倒计时协程字典
    #endregion

    #region 初始化及生命周期方法

    #endregion

    #region 公共方法
    /// <summary>
    /// 开启倒计时
    /// </summary>
    /// <param name="countdownName">倒计时名称</param>
    /// <param name="startTime">开始时间（Unix时间戳）</param>
    /// <param name="endTime">结束时间（Unix时间戳）</param>
    public void StartCountdown(string countdownName, double startTime, double endTime)
    {
        // 已存在相同名称的倒计时
        if (_countdowns.ContainsKey(countdownName))
        {
            Debug.LogWarning($"已存在相同名称的倒计时: {countdownName}");
            return;
        }
        // 启动新的倒计时协程
        Coroutine countdownCoroutine = StartCoroutine(CountdownCoroutine(countdownName, startTime, endTime));
        _countdowns[countdownName] = countdownCoroutine;
    }

    /// <summary>
    /// 停止倒计时
    /// </summary>
    /// <param name="countdownName">倒计时名称</param>
    public void StopCountdown(string countdownName)
    {
        if (_countdowns.TryGetValue(countdownName, out Coroutine coroutine))
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
            }
            _countdowns.Remove(countdownName);
        }
    }

    /// <summary>
    /// 停止所有倒计时
    /// </summary>
    public void StopAllCountdowns()
    {
        foreach (var kvp in _countdowns)
        {
            if (kvp.Value != null)
            {
                StopCoroutine(kvp.Value);
            }
        }
        _countdowns.Clear();
    }
    #endregion

    #region 私有方法
    /// <summary>
    /// 获取当前系统时间（Unix时间戳）
    /// </summary>
    /// <returns>当前Unix时间戳</returns>
    private double GetCurrentUnixTime()
    {
        return (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
    }

    /// <summary>
    /// 倒计时协程
    /// </summary>
    private System.Collections.IEnumerator CountdownCoroutine(string countdownName, double startTime, double endTime)
    {
        double totalDuration = endTime - startTime;
        
        while (true)
        {
            // 获取当前系统时间
            double currentTime = GetCurrentUnixTime();
            double remainingTime = Math.Max(0, endTime - currentTime);
            float progress = Math.Clamp(1.0f - (float)(remainingTime / totalDuration), 0.0f, 1.0f);
            bool isCompleted = remainingTime <= 0;

            // 通过事件系统直接发送剩余时间和进度
            EventManager.Instance.TriggerEvent<double, float>(countdownName, remainingTime, progress);

            // 如果倒计时完成，发送完成事件并退出协程
            if (isCompleted)
            {
                break;
            }
            EventManager.Instance.TriggerEvent(countdownName + "Completed");
            // 等待一帧
            yield return null;
        }
        
        // 从字典中移除
        _countdowns.Remove(countdownName);
    }

    protected override void RegisterEvents()
    {
        
    }

    protected override void UnregisterEvents()
    {
        
    }
    #endregion
}