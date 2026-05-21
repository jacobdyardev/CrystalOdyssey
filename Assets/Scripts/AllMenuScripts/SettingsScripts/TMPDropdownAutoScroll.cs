using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TMPDropdownAutoScroll : MonoBehaviour
{
    private ScrollRect scrollRect;
    private RectTransform content;
    private RectTransform viewport;

    private GameObject lastSelected;

    private void Update()
    {
        CacheDropdownIfNeeded();
        if (scrollRect == null || content == null || viewport == null)
            return;

        GameObject selected = EventSystem.current.currentSelectedGameObject;
        if (selected == null || selected == lastSelected)
            return;

        lastSelected = selected;

        // Only react to dropdown items
        if (!selected.transform.IsChildOf(content))
            return;

        RectTransform selectedRect = selected.GetComponent<RectTransform>();
        if (selectedRect == null)
            return;

        ScrollTo(selectedRect);
    }

    private void CacheDropdownIfNeeded()
    {
        if (scrollRect != null)
            return;

        // Unity 6.3 SAFE API
        ScrollRect[] rects =
            Object.FindObjectsByType<ScrollRect>(FindObjectsSortMode.None);

        foreach (var r in rects)
        {
            if (r.gameObject.name.Contains("Dropdown List"))
            {
                scrollRect = r;
                viewport = r.viewport;
                content = r.content;
                break;
            }
        }
    }

    private void ScrollTo(RectTransform target)
    {
        Canvas.ForceUpdateCanvases();

        // World corners of viewport
        Vector3[] viewportCorners = new Vector3[4];
        viewport.GetWorldCorners(viewportCorners);
        float viewportTop = viewportCorners[1].y;
        float viewportBottom = viewportCorners[0].y;

        // World corners of selected item
        Vector3[] itemCorners = new Vector3[4];
        target.GetWorldCorners(itemCorners);
        float itemTop = itemCorners[1].y;
        float itemBottom = itemCorners[0].y;

        float contentHeight = content.rect.height;
        float viewportHeight = viewport.rect.height;

        if (contentHeight <= viewportHeight)
            return;

        float scrollRange = contentHeight - viewportHeight;
        float currentNormalized = scrollRect.verticalNormalizedPosition;

        // Scroll UP only if item goes above viewport
        if (itemTop > viewportTop)
        {
            float delta = itemTop - viewportTop;
            float normalizedDelta = delta / scrollRange;
            scrollRect.verticalNormalizedPosition =
                Mathf.Clamp01(currentNormalized + normalizedDelta);
        }
        // Scroll DOWN only if item goes below viewport
        else if (itemBottom < viewportBottom)
        {
            float delta = viewportBottom - itemBottom;
            float normalizedDelta = delta / scrollRange;
            scrollRect.verticalNormalizedPosition =
                Mathf.Clamp01(currentNormalized - normalizedDelta);
        }
    }
}
