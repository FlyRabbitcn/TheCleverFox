using DG.Tweening;
using FlyRabbit.EventBus;
using FlyRabbit.UIFramework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static FlyRabbit.EventBus.EventMessage.Gameplay;

public static class LevelManager
{
    /// <summary>当前是否有正在进行中的关卡</summary>
    public static bool HasLevel { get; private set; }
    /// <summary>地图中尚未收集的 Gem 数量</summary>
    public static int UncollectedGemCount { get; private set; }
    /// <summary>当前拥有的 Cherry 数量</summary>
    public static int HasCherryCount { get; private set; }
    /// <summary>打开一个关卡</summary>
    public static void OpenLevel(MapType mapType, string mapName)
    {
        //先关闭正在运行中的关卡
        if (HasLevel)
        {
            CloseLevel();
        }
        HasLevel = true;
        //打开一张地图并解冻
        MapManager.Instance.OpenMap(mapType, mapName);
        MapManager.Instance.SetAllItemsFrozen(false);
        //监听事件
        AddListener();
        //初始化数据
        UncollectedGemCount = MapManager.Instance.GetItemCount<Gem>();
        HasCherryCount = 0;
    }
    /// <summary>关闭当前正在进行的关卡</summary>
    public static void CloseLevel()
    {
        if (HasLevel == false)
        {
            return;
        }
        HasLevel = false;
        RemoveListener();
        MapManager.Instance.ClearMap();
    }

    #region Private Methods
    /// <summary>添加监听</summary>
    private static void AddListener()
    {
        EventBus.AddListener<OnPlayerTryOpenDoor>(OnPlayerTryOpenDoor);
        EventBus.AddListener<OnPlayerCollectedGem>(OnPlayerCollectedGem);
    }
    /// <summary>移除监听</summary>
    private static void RemoveListener()
    {
        EventBus.RemoveListener<OnPlayerTryOpenDoor>(OnPlayerTryOpenDoor);
        EventBus.RemoveListener<OnPlayerCollectedGem>(OnPlayerCollectedGem);
    }
    #endregion

    #region Listeners
    private static void OnPlayerTryOpenDoor(OnPlayerTryOpenDoor arg)
    {
        //未达成通关条件不处理
        if (UncollectedGemCount > 0)
        {
            return;
        }
        //冻结所有物体
        MapManager.Instance.SetAllItemsFrozen(true);
        //播放成功音效
        AudioManager.PlaySFX(AudioPath.SFX.Victory);
        //发送关卡完成事件
        EventBus.TriggerEvent(new OnLevelFinish(true));

    }
    private static void OnPlayerCollectedGem(OnPlayerCollectedGem arg)
    {
        UncollectedGemCount -= 1;
    }

    #endregion


    static LevelManager()
    {

    }
}
