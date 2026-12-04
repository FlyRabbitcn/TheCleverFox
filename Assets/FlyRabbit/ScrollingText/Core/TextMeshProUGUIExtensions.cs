using TMPro;
namespace FlyRabbit.ScrollingText
{
    public static class TextMeshProUGUIExtensions
    {
        public static void TryRefreshScrollingText(this TextMeshProUGUI textMeshProUGUI)
        {
            ScrollingText scrollingText = textMeshProUGUI.transform.parent.GetComponentInParent<ScrollingText>();
            scrollingText?.Play();
        }
    }
}