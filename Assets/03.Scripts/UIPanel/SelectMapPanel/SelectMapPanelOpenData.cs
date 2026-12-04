using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FlyRabbit.UIFramework;
using System;

public class SelectMapPanelOpenData : OpenData
{
    public Action<MapType, string> OnOpenMapCallback = null;

    public Action OnBackCallBack = null;

    public SelectMapPanelOpenData(Action<MapType, string> onOpenMapCallback)
    {
        OnOpenMapCallback = onOpenMapCallback;
    }
    public SelectMapPanelOpenData(Action<MapType, string> onOpenMapCallback, Action onBackCallBack)
    {
        OnOpenMapCallback = onOpenMapCallback;
        OnBackCallBack = onBackCallBack;
    }
}
