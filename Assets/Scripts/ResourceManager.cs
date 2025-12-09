using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 资源管理器 - 单例模式
/// 混合加载策略：预加载UI预制体和音效资源，其他资源使用时加载
/// </summary>
public class ResourceManager : Singleton<ResourceManager>
{
    #region 私有字段
    private Dictionary<string, GameObject> _prefabCache; // 预制体缓存
    private Dictionary<string, AudioClip> _audioClipCache; // 音效资源缓存
    #endregion

    #region 初始化
    /// <summary>
    /// 初始化资源管理器
    /// </summary>
    public override void Initialize()
    {
        base.Initialize();
        _prefabCache = new Dictionary<string, GameObject>();
        _audioClipCache = new Dictionary<string, AudioClip>();

        // 预加载所有预制体和音效资源
        PreloadPrefabResources();
        PreloadAudioResources();

        Debug.Log("资源管理器初始化完成");
    }

    /// <summary>
    /// 预加载所有预制体
    /// </summary>
    private void PreloadPrefabResources()
    {
        try
        {
            // 加载Prefab文件夹下的所有预制体
            GameObject[] prefabs = Resources.LoadAll<GameObject>("Prefabs");
            foreach (GameObject prefab in prefabs)
            {
                if (prefab != null)
                {
                    _prefabCache[prefab.name] = prefab;
                    Debug.Log($"预加载预制体: {prefab.name}");
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"预加载预制体资源失败: {e.Message}");
        }
    }

    /// <summary>
    /// 预加载所有音效资源
    /// </summary>
    private void PreloadAudioResources()
    {
        try
        {
            // 加载Audio文件夹下的所有音效
            AudioClip[] audioClips = Resources.LoadAll<AudioClip>("Audio");
            foreach (AudioClip clip in audioClips)
            {
                if (clip != null)
                {
                    _audioClipCache[clip.name] = clip;
                    Debug.Log($"预加载音效资源: {clip.name}");
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"预加载音效资源失败: {e.Message}");
        }
    }
    #endregion

    #region 公共方法
    /// <summary>
    /// 根据资源名获取预制体
    /// </summary>
    /// <param name="resourceName">资源名称</param>
    /// <returns>预制体，如果不存在则返回null</returns>
    public GameObject GetPrefab(string resourceName)
    {
        if (_prefabCache.TryGetValue(resourceName, out GameObject prefab))
        {
            return GameObject.Instantiate(prefab);
        }
        Debug.LogWarning($"预制体未找到: {resourceName}");
        return null;
    }

    /// <summary>
    /// 根据资源名获取音效资源
    /// </summary>
    /// <param name="resourceName">资源名称</param>
    /// <returns>音效资源，如果不存在则返回null</returns>
    public AudioClip GetAudioClip(string resourceName)
    {
        if (_audioClipCache.TryGetValue(resourceName, out AudioClip clip))
        {
            return clip;
        }

        Debug.LogWarning($"音效资源未找到: {resourceName}");
        return null;
    }

    /// <summary>
    /// 获取所有预加载的预制体名称
    /// </summary>
    public List<string> GetAllPrefabNames()
    {
        return new List<string>(_prefabCache.Keys);
    }

    /// <summary>
    /// 获取所有预加载的音效资源名称
    /// </summary>
    public List<string> GetAllAudioClipNames()
    {
        return new List<string>(_audioClipCache.Keys);
    }

    /// <summary>
    /// 检查预制体是否已预加载
    /// </summary>
    public bool IsPrefabPreloaded(string resourceName)
    {
        return _prefabCache.ContainsKey(resourceName);
    }

    /// <summary>
    /// 检查音效资源是否已预加载
    /// </summary>
    public bool IsAudioClipPreloaded(string resourceName)
    {
        return _audioClipCache.ContainsKey(resourceName);
    }
    #endregion
}