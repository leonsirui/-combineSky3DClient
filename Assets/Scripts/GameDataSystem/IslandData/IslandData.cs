using System;
using UnityEngine;

/// <summary>
/// 岛屿数据模型
/// 存储单个岛屿的数据，包括服务器数据和配置表数据
/// 实现MVC中的Model层，负责数据存储和状态变化通知
/// </summary>
public class IslandData
{
    #region 属性
    public string ID { get; private set; }// 岛屿唯一ID
    public int TileID { get; private set; }// 岛屿模板ID
    public int Level { get; private set; }// 岛屿等级
    public int PosX { get; private set; }// X坐标
    public int PosY { get; private set; }// Y坐标
    public int PosZ { get; private set; }// Z坐标
    public int Length { get; private set; }// 岛屿长度
    public int Height { get; private set; }// 岛屿高度
    public int Width { get; private set; }// 岛屿宽度
    public int Airspace { get; private set; }// 岛屿空域高度
    public int Toward { get; private set; }// 岛屿朝向
    public int State { get; private set; }// 岛屿状态
    public string ModelName { get; private set; }// 岛屿模型名称
    public Vector3Int Position => new Vector3Int(PosX, PosY, PosZ);// 获取岛屿的位置向量
    public Vector3Int Size => new Vector3Int(Length, Height, Width);// 获取岛屿的位置向量
    #endregion

    #region 构造函数
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="id">岛屿唯一ID</param>
    /// <param name="tile_id">岛屿模板ID</param>
    /// <param name="level">岛屿等级</param>
    /// <param name="posX">X坐标</param>
    /// <param name="posY">Y坐标</param>
    /// <param name="posZ">Z坐标</param>
    /// <param name="length">岛屿长度</param>
    /// <param name="width">岛屿宽度</param>
    /// <param name="height">岛屿高度</param>
    /// <param name="airspace">岛屿空域高度</param>
    /// <param name="toward">岛屿朝向</param>
    /// <param name="state">岛屿状态</param>
    /// <param name="modelName">岛屿模型名称</param>
    public IslandData(string id, int tile_id, int level, int posX, int posY, int posZ, int length, int height, int width, int airspace, int toward, int state, string modelName)
    {
        ID = id;
        TileID = tile_id;
        Level = level;
        PosX = posX;
        PosY = posY;
        PosZ = posZ;
        State = state;
        Length = length;
        Height = height;
        Width = width;
        Airspace = airspace;
        Toward = toward;
        ModelName = modelName;
    }
    #endregion
    
    #region 公共方法
    /// <summary>
    /// 更新岛屿数据
    /// </summary>
    /// <param name="newData">新的岛屿数据</param>
    public void UpdateData(IslandData newData)
    {
        // 更新服务器数据
        TileID = newData.TileID;
        Level = newData.Level;
        PosX = newData.PosX;
        PosY = newData.PosY;
        PosZ = newData.PosZ;
        Length = newData.Length;
        Height = newData.Height;
        Width = newData.Width;
        Airspace = newData.Airspace;
        Toward = newData.Toward;
        State = newData.State;
        ModelName = newData.ModelName;
    }
    #endregion
}
