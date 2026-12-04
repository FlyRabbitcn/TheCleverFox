using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
namespace FlyRabbit.ScrollingText
{
    public class ScrollingTextEditor
    {
        [MenuItem("GameObject/UI/ScrollingText", false, 10)]
        public static void CreateTemplate(MenuCommand menuCommand)
        {
            //创建新物体
            GameObject gameObject = new GameObject("ScrollingText");
            //设置父节点
            GameObjectUtility.SetParentAndAlign(gameObject, menuCommand.context as GameObject);
            //支持撤销操作
            Undo.RegisterCreatedObjectUndo(gameObject, "Create Game Object");
            //选中物体
            Selection.activeObject = gameObject;
            //添加组件
            RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
            gameObject.AddComponent<RectMask2D>();
            ScrollingText scrollingText = gameObject.AddComponent<ScrollingText>();
            //初始化布局
            rectTransform.sizeDelta = new Vector2(200, 60);

            //创建content
            GameObject content = new GameObject("Content");
            //设置父节点
            GameObjectUtility.SetParentAndAlign(content, gameObject);
            //添加组件
            TextMeshProUGUI TMP = content.AddComponent<TextMeshProUGUI>();
            content.AddComponent<ScrollingTextContentSizeFitter>();
            //初始化TMP组件
            TMP.text = "New Text";
            TMP.enableWordWrapping = false;
            TMP.enableAutoSizing = true;
            TMP.fontSizeMin = 25f;
            TMP.fontSizeMax = 45f;
            TMP.alignment = TextAlignmentOptions.Center;
            //设置scrollingText属性
            scrollingText.Content = TMP;

        }

        [MenuItem("CONTEXT/TextMeshProUGUI/Update To ScrollingText")]
        private static void UpdateToScrollingText(MenuCommand menuCommand)
        {
            // 获取当前右键点击的 TMP 组件
            TextMeshProUGUI text = menuCommand.context as TextMeshProUGUI;

            // 获取原本的父物体
            Transform originalParent = text.transform.parent;
            // 记录原本的 UI 顺序
            int siblingIndex = text.transform.GetSiblingIndex();
            // 创建新父物体
            GameObject newParent = new GameObject($"ScrollingText {text.gameObject.name}");
            //挂载需要的组件
            RectTransform rectTransform = newParent.AddComponent<RectTransform>();
            RectMask2D rectMask2D = newParent.AddComponent<RectMask2D>();
            ScrollingText scrollingText = newParent.AddComponent<ScrollingText>();
            // 设置新父物体的RectTransform
            EditorUtility.CopySerialized(text.rectTransform, newParent.GetComponent<RectTransform>());
            // 设置新父物体的父级
            newParent.transform.SetParent(originalParent, false);
            // 将原物体放入新父物体
            text.transform.SetParent(newParent.transform, false);
            // 将新父物体放回原本的 UI 顺序
            newParent.transform.SetSiblingIndex(siblingIndex);

            //选中物体
            Selection.activeObject = newParent;

            //完成升级
            text.gameObject.AddComponent<ScrollingTextContentSizeFitter>();
            text.enableWordWrapping = false;
            scrollingText.Content = text;
        }
    }
}