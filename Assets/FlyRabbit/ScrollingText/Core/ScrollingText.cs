using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace FlyRabbit.ScrollingText
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public class ScrollingText : MonoBehaviour
    {
        /// <summary>滚动开始前的等待时间</summary>
        [Range(0.05f, 10f)]
        public float StartDelay = 1f;
        [Min(0)]
        /// <summary>滚动速度（像素/秒）</summary>
        public float ScrollSpeed = 125f;
        /// <summary>滚动结束后的等待时间</summary>
        [Range(0.05f, 10f)]
        public float EndDelay = 0.5f;
        /// <summary>滚动结束后渐变消失的持续时间</summary>
        [Range(0.05f, 10f)]
        public float ResetDuration = 0.35f;
        /// <summary>一套滚动动作做完之后等待多久后复原</summary>
        [Range(0.05f, 10f)]
        public float FadeDuration = 0.35f;

        public TextMeshProUGUI Content;

        private Coroutine m_Coroutine;
        private RectTransform m_RectTransform;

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

        private void OnEnable()
        {
            Play();
        }

        private void OnDisable()
        {
            if (m_Coroutine != null)
            {
                StopCoroutine(m_Coroutine);
            }
        }
        public void Play()
        {
            if (m_Coroutine != null)
            {
                StopCoroutine(m_Coroutine);
            }
            m_Coroutine = StartCoroutine(Scroll());
        }


        private IEnumerator Scroll()
        {
            if (Content == null)
            {
                yield break;
            }

            while (true)
            {
                //复原位置和透明度
                Content.color = new Color(Content.color.r, Content.color.g, Content.color.b, 1);
                Content.rectTransform.anchoredPosition = Vector2.zero;

                //等待
                yield return new WaitForSeconds(StartDelay);

                //如果不需要滚动，跳过滚动和渐变阶段，这里就不考虑运行期间文字长度变化的情况了，反正下一次滚动会重新计算,一般也没这样的需求
                //如果有，请主动调用TextMeshProUGUI.TryRefreshScrollingText()方法来刷新滚动状态
                bool shouldScroll = Mathf.Approximately(Content.rectTransform.rect.width, RectTransform.rect.width) ? false : true;
                float timer;
                //滚动
                if (shouldScroll)
                {
                    timer = 0;
                    Vector2 EndAnchorPosition = new Vector2(-(Content.rectTransform.rect.width - RectTransform.rect.width), 0);
                    float distance = Mathf.Abs(EndAnchorPosition.x);
                    float scrollDuration = distance / ScrollSpeed;
                    while (timer < scrollDuration)
                    {
                        yield return null;

                        timer = Mathf.Clamp(timer + Time.deltaTime, 0, scrollDuration);
                        float lerp = timer / scrollDuration;

                        Content.rectTransform.anchoredPosition = Vector2.Lerp(Vector2.zero, EndAnchorPosition, lerp);
                    }
                }

                //等待
                yield return new WaitForSeconds(EndDelay);

                //渐变消失
                if (shouldScroll)
                {
                    timer = 0;
                    float startAlpha = 1;
                    float endAlpha = 0;
                    while (timer < FadeDuration)
                    {
                        yield return null;

                        timer = Mathf.Clamp(timer + Time.deltaTime, 0, FadeDuration);
                        float lerp = timer / FadeDuration;

                        float currentAlpha = Mathf.Lerp(startAlpha, endAlpha, lerp);
                        Color newColor = Content.color;
                        newColor.a = currentAlpha;
                        Content.color = newColor;
                    }
                }

                //等待
                yield return new WaitForSeconds(FadeDuration);
            }

        }
    }
}