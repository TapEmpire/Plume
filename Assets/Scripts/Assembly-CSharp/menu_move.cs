// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/menu_move.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// Note: the skeleton's interface list (IDisposable, ICryptoTransform, IEnumerable, IEquatable<...>) is
// corrupted Il2CppDumper metadata; the real interfaces are the EventSystems handlers this class implements.
// The decompiler had lost the positions in hidethis/hidethisHard/OnDrag/Update; those bodies are checked against
// the shipped machine code. For a lower bar the original compares with initpos.y without Screen.height, once in
// hidethis and twice in Update. Its effect: the bar opens only when it is pulled up almost all the way.
// COMPILE: CS0535 'IDisposable.Dispose()' not implemented — stale DummyDll EventSystems handler-interface
//   stub transitively lists IDisposable; artifact only, resolves against real UnityEngine.UI in the project.
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class menu_move : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler, IPointerEnterHandler
{
    public Vector3 initpos;

    public Vector3 newpos;

    private float threshold = 1f;

    public bool upmenu;

    private float dragged;

    private RectTransform rectTransform;

    public float thres_pos_y;

    public GameObject[] onElements;

    public GameObject[] offElements;

    public float hthres = 0.5f;

    private float realhthres;

    private CanvasScaler glocanscaler;

    private float screendivider = 1f;

    private Vector2 restAnchored;

    private Vector2 setupScreen;

    private int resizeWait;

    private float dontmove;

    // RVA 0x231C92C
    public void setOn(bool what)
    {
        foreach (GameObject go in onElements)
        {
            go.SetActive(what);
        }
        foreach (GameObject go in offElements)
        {
            go.SetActive(!what);
        }
    }

    // RVA 0x231C9E0
    public void hidethis()
    {
        if (rectTransform == null)
        {
            return;
        }
        // Puts the bar past the point where Update would bring it back, so that it goes to its hidden end.
        float rectH = rectTransform.rect.height;
        float posY = rectTransform.position.y;
        if (!upmenu)
        {
            if (posY <= initpos.y - rectH * screendivider * (hthres - 0.1f))
            {
                return;
            }
            rectTransform.position = new Vector3(initpos.x * Screen.width, initpos.y * Screen.height + rectH * screendivider * -0.5f, initpos.z);
        }
        else
        {
            if (initpos.y * Screen.height + rectH * screendivider * (hthres - 0.1f) <= posY)
            {
                return;
            }
            rectTransform.position = new Vector3(initpos.x * Screen.width, initpos.y * Screen.height + rectH * screendivider * 0.5f, initpos.z);
        }
    }

    // RVA 0x231CC18
    public void hidethisHard()
    {
        dragged = Time.time + 0.1f;
        if (rectTransform == null)
        {
            return;
        }
        // Puts the bar just short of its hidden end. For an upper bar this works as a switch: Update then hides a bar
        // that was open and opens one that was hidden.
        float rectH = rectTransform.rect.height;
        if (!upmenu)
        {
            if (rectTransform.position.y < initpos.y * Screen.height + rectH * screendivider * (hthres - 0.1f))
            {
                rectTransform.position = new Vector3(initpos.x * Screen.width, initpos.y * Screen.height + rectH * screendivider * -0.11f, initpos.z);
            }
            if (rectTransform.position.y > initpos.y * Screen.height - rectH * screendivider * (hthres - 0.1f))
            {
                rectTransform.position = new Vector3(initpos.x * Screen.width, initpos.y * Screen.height - rectH * screendivider * (hthres - 0.11f), initpos.z);
            }
        }
        else
        {
            if (rectTransform.position.y > initpos.y * Screen.height - rectH * screendivider * (hthres - 0.1f))
            {
                rectTransform.position = new Vector3(initpos.x * Screen.width, initpos.y * Screen.height + rectH * screendivider * 0.11f, initpos.z);
            }
            if (rectTransform.position.y < initpos.y * Screen.height + rectH * screendivider * (hthres - 0.1f))
            {
                rectTransform.position = new Vector3(initpos.x * Screen.width, initpos.y * Screen.height + rectH * screendivider * (hthres - 0.11f), initpos.z);
            }
        }
    }

    // RVA 0x231D0A0 (iterator body is <setupthis_asweneed>d__15.MoveNext, RVA 0x231DBB4)
    private IEnumerator setupthis_asweneed()
    {
        yield return new WaitForSeconds(0.5f);
        realhthres = hthres;
        glocanscaler = FindFirstObjectByType<CanvasScaler>();
        Vector3 pos = transform.position;
        initpos = new Vector3(pos.x / Screen.width, pos.y / Screen.height, 0f);
        rectTransform = GetComponent<RectTransform>();
        restAnchored = rectTransform.anchoredPosition;
        setupScreen = new Vector2(Screen.width, Screen.height);
        hidethis();
    }

    // RVA 0x231D134
    private void Start()
    {
        StartCoroutine(setupthis_asweneed());
    }

    // RVA 0x231D154
    public void OnDrag(PointerEventData eventData)
    {
        if (rectTransform == null)
        {
            return;
        }
        float deltaY = eventData.delta.y;
        dragged = Time.time + 0.1f;
        // The bar follows the pointer between its open position and its hidden end.
        Vector3 pos = rectTransform.position;
        float open = initpos.y * Screen.height;
        float travel = rectTransform.rect.height * screendivider * hthres;
        float newY = upmenu ? Mathf.Clamp(pos.y + deltaY, open, open + travel) : Mathf.Clamp(pos.y + deltaY, open - travel, open);
        rectTransform.position = new Vector3(pos.x, newY, initpos.z);
    }

    // RVA 0x231D3B4
    private void Update()
    {
        if (rectTransform != null && setupScreen != Vector2.zero)
        {
            if (new Vector2(Screen.width, Screen.height) == setupScreen)
            {
                if (resizeWait > 0)
                {
                    resizeWait--;
                    if (resizeWait == 0)
                    {
                        // The screen size has settled: put the bar in its open position and store where that is now.
                        rectTransform.anchoredPosition = restAnchored;
                        Vector3 pos = transform.position;
                        initpos = new Vector3(pos.x / Screen.width, pos.y / Screen.height, 0f);
                        hidethis();
                    }
                }
            }
            else
            {
                setupScreen = new Vector2(Screen.width, Screen.height);
                resizeWait = 2;
            }
        }
        if (glocanscaler != null)
        {
            float screenDim;
            float referenceDim;
            if (glocanscaler.matchWidthOrHeight >= 0.5f)
            {
                screenDim = Screen.height;
                referenceDim = glocanscaler.referenceResolution.y;
            }
            else
            {
                screenDim = Screen.width;
                referenceDim = glocanscaler.referenceResolution.x;
            }
            screendivider = screenDim / referenceDim;
        }
        if (Time.time <= dragged)
        {
            return;
        }
        if (rectTransform == null)
        {
            return;
        }
        // thres_pos_y decides to which of its two ends the bar slides.
        float rectH = rectTransform.rect.height;
        float posY = rectTransform.position.y;
        if (!upmenu)
        {
            if (initpos.y + rectH * screendivider * -0.1f < posY)
            {
                thres_pos_y = initpos.y * Screen.height + rectH * screendivider * -0.1f;
                setOn(false);
            }
            if (posY < initpos.y - rectH * screendivider * (hthres - 0.1f))
            {
                thres_pos_y = initpos.y * Screen.height - rectH * screendivider * (hthres - 0.1f);
                setOn(true);
            }
        }
        else
        {
            if (posY < initpos.y * Screen.height + rectH * screendivider * 0.1f)
            {
                thres_pos_y = initpos.y * Screen.height + rectH * screendivider * 0.1f;
                setOn(true);
            }
            if (initpos.y * Screen.height + rectH * screendivider * (hthres - 0.1f) < posY)
            {
                thres_pos_y = initpos.y * Screen.height + rectH * screendivider * (hthres - 0.1f);
                setOn(false);
            }
        }
        Vector3 cur = rectTransform.position;
        float targetY = initpos.y * Screen.height;
        if (!upmenu)
        {
            if (cur.y < thres_pos_y)
            {
                targetY -= rectH * screendivider * hthres;
            }
        }
        else if (cur.y > thres_pos_y)
        {
            targetY += rectH * screendivider * hthres;
        }
        rectTransform.position = Vector3.Lerp(cur, new Vector3(cur.x, targetY, initpos.z), Time.deltaTime * 10f);
    }

    // RVA 0x231DB84
    public void OnPointerEnter(PointerEventData pointerEventData)
    {
    }

    // RVA 0x231DB88
    public void OnPointerClick(PointerEventData pointerEventData)
    {
    }

    // RVA 0x231DB8C
    public void OnBeginDrag(PointerEventData eventData)
    {
    }

    // RVA 0x231DB90
    public void OnEndDrag(PointerEventData eventData)
    {
    }

    // RVA 0x231DB94
    public menu_move()
    {
    }
}
