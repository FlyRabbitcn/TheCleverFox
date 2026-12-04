using DG.Tweening;
using FlyRabbit.EventBus;
using FlyRabbit.ExtensionMethods;
using FlyRabbit.SaveSystem;
using FlyRabbit.UIFramework;
using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.UI;
using static FlyRabbit.EventBus.EventMessage.Gameplay;

public class PlayPanel : UIPanel
{
    [SerializeField]
    private RectTransform m_Menu;
    [SerializeField]
    private Button m_OpenMenuButton;
    [SerializeField]
    [BoxGroup("Menu页按钮")]
    private Button m_RestartButton;
    [SerializeField]
    [BoxGroup("Menu页按钮")]
    private Button m_SelectMapButton;
    [SerializeField]
    [BoxGroup("Menu页按钮")]
    private Button m_BackToMainMenuButton;
    [SerializeField]
    [BoxGroup("Menu页按钮")]
    private Button m_ContinueGameButton;
    [SerializeField]
    [BoxGroup("Menu页按钮")]
    private Button m_AutoSolveButton;


    private UIEntranceEffect[] m_MenuItems;
    private PlayPanelOpenData m_OpenData;

    private void Awake()
    {
        m_MenuItems = m_Menu.GetComponentsInChildren<UIEntranceEffect>();

        m_OpenMenuButton.onClick.AddListener(OnOpenMenuButtonClick);
        m_RestartButton.onClick.AddListener(OnRestartButtonClick);
        m_SelectMapButton.onClick.AddListener(OnSelectMapButtonClick);
        m_BackToMainMenuButton.onClick.AddListener(OnBackToMainMenuButtonClick);
        m_ContinueGameButton.onClick.AddListener(OnContinueGameButtonClick);
        m_AutoSolveButton.onClick.AddListener(OnAutoSolveButtonClick);
    }
    private void Start()
    {
        //Menu起始为关闭状态
        DOMenuClose();
        //播放音乐
        AudioManager.PlayBGM(AudioPath.BGM.Appreciate);
    }

    #region Override Methods
    public override void OnOpen(OpenData openData)
    {
        m_OpenData = openData as PlayPanelOpenData;

        LevelManager.OpenLevel(m_OpenData.MapType, m_OpenData.MapName);

        EventBus.AddListener<OnLevelFinish>(OnLevelFinish);
    }



    public override void OnClose()
    {
        LevelManager.CloseLevel();

        EventBus.RemoveListener<OnLevelFinish>(OnLevelFinish);
    }

    public override void OnEscape()
    {
        m_OpenMenuButton.SimulateClick();
    }
    #endregion

    [Button("Do Menu Entrance")]
    private void DoMenuEntrance()
    {
        Sequence sequence = DOTween.Sequence();
        sequence.SetLink(gameObject);
        sequence.SetEase(Ease.Linear);
        sequence.Pause();
        m_Menu.gameObject.SetActive(true);
        foreach (var item in m_MenuItems)
        {
            sequence.AppendInterval(0.015f);
            sequence.AppendCallback(item.Play);
        }

        sequence.Play();
    }
    [Button("Do Menu Close")]
    private void DOMenuClose()
    {
        m_Menu.gameObject.SetActive(false);
        foreach (var item in m_MenuItems)
        {
            item.ResetState();
        }
    }

    private void OnLevelFinishCore(bool isSuccess)
    {
        //如果通关失败，等待1.2秒后重新开始
        if (isSuccess == false)
        {
            DOVirtual.DelayedCall(2f, () => { LevelManager.OpenLevel(m_OpenData.MapType, m_OpenData.MapName); });
            return;
        }
        //如果通关成功
        //先检测是否通关的内置关卡,如果是,记录进度
        if (m_OpenData.MapType == MapType.Level)
        {
            int CurrentProgress = SaveManager.GetValue<int>(SaveDefine.LevelProgress);
            int newProgress = Convert.ToInt32(m_OpenData.MapName) + 1;
            if (CurrentProgress < newProgress)
            {
                SaveManager.SetValue<int>(SaveDefine.LevelProgress, newProgress);
            }
        }
        //然后打开地图展柜,让玩家选择继续游戏或者返回主页
        void OnOpenMapCallback(MapType mapType, string mapName)
        {
            UIManager.CloseAllPanels();
            UIManager.OpenPanel<PlayPanel>(new PlayPanelOpenData(mapType, mapName));
        }
        void OnBackCallBack()
        {
            UIManager.CloseAllPanels();
            UIManager.OpenPanel<MainPanel>();
        }
        SelectMapPanelOpenData openData = new SelectMapPanelOpenData(OnOpenMapCallback, OnBackCallBack);
        UIManager.OpenPanel<SelectMapPanel>(openData);
    }

    #region Listeners
    private void OnOpenMenuButtonClick()
    {
        if (m_Menu.gameObject.activeSelf == true)
        {
            DOMenuClose();
        }
        else
        {
            DoMenuEntrance();
        }

    }
    private void OnRestartButtonClick()
    {
        LevelManager.OpenLevel(m_OpenData.MapType, m_OpenData.MapName);
        DOMenuClose();
    }
    private void OnSelectMapButtonClick()
    {
        void OnOpenMapCallback(MapType mapType, string mapName)
        {
            UIManager.CloseAllPanels();
            UIManager.OpenPanel<PlayPanel>(new PlayPanelOpenData(mapType, mapName));
        }

        SelectMapPanelOpenData openData = new SelectMapPanelOpenData(OnOpenMapCallback);
        UIManager.OpenPanel<SelectMapPanel>(openData);
    }
    private void OnBackToMainMenuButtonClick()
    {
        UIManager.CloseAllPanels();
        UIManager.OpenPanel<MainPanel>();
    }
    private void OnContinueGameButtonClick()
    {
        DOMenuClose();
    }
    private void OnAutoSolveButtonClick()
    {

    }

    private void OnLevelFinish(OnLevelFinish arg)
    {
        //先等待1.2秒再处理
        DOVirtual.DelayedCall(1.2f, () => { OnLevelFinishCore(arg.IsSuccess); });

    }
    #endregion
}
