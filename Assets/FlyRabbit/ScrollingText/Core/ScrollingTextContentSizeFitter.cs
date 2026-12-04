using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
namespace FlyRabbit.ScrollingText
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class ScrollingTextContentSizeFitter : UIBehaviour
    {
        private RectTransform m_RectTransform;
        private TextMeshProUGUI m_TextMeshProUGUI;
        private DrivenRectTransformTracker m_Tracker;
        private string m_TextCache = null;
        private RectTransform RectTransform
        {
            get
            {
                if (m_RectTransform == null)
                {
                    m_RectTransform = GetComponent<RectTransform>();
                }

                return m_RectTransform;
            }
        }
        private TextMeshProUGUI TextMeshProUGUI
        {
            get
            {
                if (m_TextMeshProUGUI == null)
                {
                    m_TextMeshProUGUI = GetComponent<TextMeshProUGUI>();
                }
                return m_TextMeshProUGUI;
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            SetLayout();
        }
        private void Update()
        {
            Refresh();
        }
        protected override void OnDisable()
        {
            m_Tracker.Clear();
            base.OnDisable();
        }
        protected override void OnTransformParentChanged()
        {
            SetLayout();
        }

        /// <summary>
        /// 设置布局，并锁定RectTransform部分属性
        /// </summary>
        private void SetLayout()
        {
            // 改变并锁定布局
            m_Tracker.Add(this, RectTransform,
                  DrivenTransformProperties.AnchorMin
                | DrivenTransformProperties.AnchorMax
                | DrivenTransformProperties.SizeDeltaX
                | DrivenTransformProperties.AnchoredPositionX
                | DrivenTransformProperties.Pivot);
            RectTransform.anchorMin = Vector2.zero;
            RectTransform.anchorMax = Vector2.one;
            RectTransform.sizeDelta = Vector2.zero;
            RectTransform.anchoredPosition = Vector2.zero;
            RectTransform.pivot = new Vector2(0, 0.5f);
        }

        private void Refresh()
        {
            //文本内容未发生更改时直接返回
            if (ReferenceEquals(m_TextCache, TextMeshProUGUI.text))
            {
                return;
            }
            //如果父物体不是RectTransform直接返回
            if (RectTransform.parent is not RectTransform parent)
            {
                return;
            }
            //记录文本缓存
            m_TextCache = TextMeshProUGUI.text;
            //先重置到父物体的宽度
            float parentWidth = parent.rect.width;
            m_RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, parentWidth);
            //强制TMP更新
            TextMeshProUGUI.ForceMeshUpdate();
            // 获取当前实际渲染文本的尺寸，不得小于父物体宽度
            float targetWidth = Mathf.Max(TextMeshProUGUI.GetRenderedValues().x, parentWidth);
            //赋值
            RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, targetWidth);
        }
    }
}