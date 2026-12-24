// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/palette_library_sorter.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// Helpers read the per-element palette-name string and "new" flag off palette_library_element; the decompiler's raw
// field offsets were noisy, but m_name (string) and isNew (bool) are the only members that fit the helper calls.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class palette_library_sorter : MonoBehaviour
{
    public bool resetScrollOnSort = true;

    public bool sortingEnabled = true;

    private Dictionary<Transform, int> originalOrder;

    private ScrollRect scroll;

    // RVA 0x23296D4
    private void OnEnable()
    {
        CaptureOriginalOrder();
        SortNow(resetScrollOnSort);
        ScrollRect parentScroll = GetComponentInParent<ScrollRect>(true);
        scroll_grip_i2.Attach(parentScroll);
    }

    // RVA 0x2329774
    private void CaptureOriginalOrder()
    {
        if (originalOrder != null)
        {
            return;
        }
        originalOrder = new Dictionary<Transform, int>();
        for (int i = 0; i < transform.childCount; i++)
        {
            originalOrder[transform.GetChild(i)] = i;
        }
    }

    // RVA 0x2329888
    public void SortNow()
    {
        SortNow(resetScrollOnSort);
    }

    // RVA 0x2328C00
    public void SortNow(bool resetScroll)
    {
        if (!sortingEnabled)
        {
            return;
        }
        CaptureOriginalOrder();
        palette_usage_stats.Load();
        List<Transform> list = new List<Transform>(transform.childCount);
        for (int i = 0; i < transform.childCount; i++)
        {
            list.Add(transform.GetChild(i));
        }
        list.Sort(Compare);
        for (int i = 0; i < list.Count; i++)
        {
            list[i].SetSiblingIndex(i);
        }
        if (resetScroll)
        {
            if (scroll == null)
            {
                scroll = GetComponentInParent<ScrollRect>(true);
            }
            if (scroll != null)
            {
                Canvas.ForceUpdateCanvases();
                scroll.verticalNormalizedPosition = 1f;
            }
        }
    }

    // RVA 0x232A00C
    private int Compare(Transform a, Transform b)
    {
        int ra = FavouriteRank(a);
        int rb = FavouriteRank(b);
        if ((ra ^ rb) < 0)
        {
            // exactly one is a favourite (rank >= 0): favourites sort first
            return (ra >= 0) ? -1 : 1;
        }
        if (ra >= 0)
        {
            // both favourites: lower favourite rank first
            return ra.CompareTo(rb);
        }
        // both non-favourites
        bool newA = IsNewGroup(a);
        bool newB = IsNewGroup(b);
        if (newA != newB)
        {
            // new group sorts first
            return (newA ? 0 : 1).CompareTo(newB ? 0 : 1);
        }
        int usageA = GetUsage(a);
        int usageB = GetUsage(b);
        if (usageA != usageB)
        {
            // more-used first
            return usageB.CompareTo(usageA);
        }
        return GetOriginalIndex(a).CompareTo(GetOriginalIndex(b));
    }

    // RVA 0x232A10C
    private int FavouriteRank(Transform t)
    {
        palette_library_element el = t.GetComponent<palette_library_element>();
        if (el == null)
        {
            return -1;
        }
        return palette_usage_stats.FavouriteRank(el.m_name);
    }

    // RVA 0x232A1B8
    private bool IsNewGroup(Transform t)
    {
        palette_library_element el = t.GetComponent<palette_library_element>();
        if (el == null)
        {
            return false;
        }
        bool result = el.isNew;
        if (result)
        {
            result = !palette_usage_stats.IsSeen(el.m_name);
        }
        return result;
    }

    // RVA 0x232A270
    private int GetUsage(Transform t)
    {
        palette_library_element el = t.GetComponent<palette_library_element>();
        if (el == null)
        {
            return 0;
        }
        return palette_usage_stats.GetCount(el.m_name);
    }

    // RVA 0x232A31C
    private int GetOriginalIndex(Transform t)
    {
        if (!originalOrder.TryGetValue(t, out int value))
        {
            value = int.MaxValue;
        }
        return value;
    }
}
