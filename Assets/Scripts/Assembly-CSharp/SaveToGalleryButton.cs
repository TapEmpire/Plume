// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/SaveToGalleryButton.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SaveToGalleryButton : MonoBehaviour
{
    private class SavedDialog : MonoBehaviour
    {
        private float hideAt;

        // RVA 0x22D53D4
        private void OnEnable()
        {
            hideAt = Time.unscaledTime + 2f;
        }

        // RVA 0x22D53F8
        private void Update()
        {
            if (Time.unscaledTime > hideAt)
            {
                gameObject.SetActive(false);
            }
        }

        // RVA 0x22D5440
        public SavedDialog()
        {
        }
    }

    private const int watermark_layer = 5;

    [SerializeField]
    private int outputWidth = 1080;

    [SerializeField]
    private int outputHeight = 1350;

    [SerializeField]
    private string albumName = "Plume 3D";

    [SerializeField]
    private int frameThickness = 36;

    [SerializeField]
    private int frameBottomThickness = 130;

    [SerializeField]
    private Color frameColor = new Color(1f, 1f, 1f, 1f);

    [SerializeField]
    private TMP_FontAsset watermarkFont;

    [SerializeField]
    private string watermarkText = "<i>made with love in <b>Plume 3D</b></i>";

    // ? watermarkFontSize and watermarkTextColor.r/g/b come from an unrecoverable rodata constant (_DAT_00e00ae0);
    //   only watermarkTextColor.a (= 1) was recoverable. Placeholders below are flagged.
    [SerializeField]
    private float watermarkFontSize = 36f;

    [SerializeField]
    private Color watermarkTextColor = new Color(0.5f, 0.5f, 0.5f, 1f);

    private bool saving;

    private static GameObject savedDialog;

    // RVA 0x22D3758
    public void OnSaveClicked()
    {
        if (saving)
        {
            return;
        }
        saving = true;
        StartCoroutine(SaveRoutine());
    }

    // RVA 0x22D378C (iterator body is <SaveRoutine>d__13.MoveNext, RVA 0x22D553C)
    private IEnumerator SaveRoutine()
    {
        yield return new WaitForEndOfFrame();
        Camera main = null;
        if (cam3dmanager.me != null)
        {
            main = cam3dmanager.me.view_main_camera;
        }
        if (main == null)
        {
            saving = false;
            Debug.LogError("[SaveToGalleryButton] model camera not found");
            yield break;
        }
        Texture2D tex = CaptureScene(main);
        DrawWatermark(tex);
        tex.Apply(false);
        byte[] mediaBytes = ImageConversion.EncodeToPNG(tex);
        UnityEngine.Object.Destroy(tex);
        string modelName = "model";
        if (cam3dmanager.me != null && cam3dmanager.me.active_model != null)
        {
            modelName = cam3dmanager.me.active_model.name.Replace("(Clone)", "");
        }
        string filename = string.Format("plume3d_{0}_{1:yyyyMMdd_HHmmss}.png", modelName, DateTime.Now);
        // <SaveRoutine>b__13_0: the native-gallery completion callback (captures this)
        NativeGallery.MediaSaveCallback callback = delegate (bool success, string path)
        {
            saving = false;
            if (success)
            {
                HapticService.PlaySuccess();
                ShowSavedDialog();
            }
            else
            {
                Debug.LogError("[SaveToGalleryButton] save failed");
                showmessgae("Couldn't save the image");
            }
        };
        if (NativeGallery.SaveImageToGallery(mediaBytes, albumName, filename, callback) != NativeGallery.Permission.Granted)
        {
            saving = false;
            showmessgae("Allow access to Photos to save the image");
        }
    }

    // RVA 0x22D3800
    private static void ShowSavedDialog()
    {
        if (savedDialog == null)
        {
            GameObject template = null;
            Transform[] all = Resources.FindObjectsOfTypeAll<Transform>();
            for (int i = 0; i < all.Length; i++)
            {
                Transform t = all[i];
                if (t.name == "remove_question" && t.gameObject.scene.IsValid()
                    && t.parent != null && t.parent.name == "Canvas_figma")
                {
                    template = t.gameObject;
                }
            }
            if (template == null)
            {
                return;
            }
            savedDialog = UnityEngine.Object.Instantiate(template, template.transform.parent);
            savedDialog.name = "saved_dialog";
            RectTransform background = (RectTransform)savedDialog.transform.Find("background");
            string[] toRemove = new string[2] { "btn_Yes", "btn_No" };
            for (int i = 0; i < toRemove.Length; i++)
            {
                Transform child = background.Find(toRemove[i]);
                if (child != null)
                {
                    UnityEngine.Object.Destroy(child.gameObject);
                }
            }
            // ? the x component of these sizeDelta writes was lost by the decompiler (shown as a write-barrier
            //   return); the existing width is kept and only the height (92 / 72) is set
            Vector2 backgroundSize = background.sizeDelta;
            background.sizeDelta = new Vector2(backgroundSize.x, 92f);
            RectTransform card = (RectTransform)background.Find("card");
            Vector2 cardSize = card.sizeDelta;
            card.sizeDelta = new Vector2(cardSize.x, 92f);
            TMP_Text message = background.Find("message").GetComponent<TMP_Text>();
            message.rectTransform.anchoredPosition = Vector2.zero;
            message.rectTransform.sizeDelta = new Vector2(cardSize.x - 40f, 72f);
            message.text = Loc.L("Saved to your gallery");
            // ? original ORs the Bold bit onto the existing fontStyle (fontStyle | Bold); the DummyDll's FontStyles
            //   stub rejects both |= and (int) casts in the single-file check, so Bold is set directly here
            message.fontStyle = FontStyles.Bold;
            savedDialog.AddComponent<SavedDialog>();
            Transform[] clickTargets = new Transform[2]
            {
                savedDialog.transform.Find("holdcreen"),
                background
            };
            for (int i = 0; i < clickTargets.Length; i++)
            {
                Transform ct = clickTargets[i];
                if (ct == null)
                {
                    continue;
                }
                Graphic graphic = ct.GetComponent<Graphic>();
                if (graphic == null)
                {
                    Image image = ct.gameObject.AddComponent<Image>();
                    image.color = new Color(0f, 0f, 0f, 0f);
                    graphic = image;
                }
                graphic.raycastTarget = true;
                Button button = ct.GetComponent<Button>();
                if (button == null)
                {
                    button = ct.gameObject.AddComponent<Button>();
                }
                for (int j = 0; j < button.onClick.GetPersistentEventCount(); j++)
                {
                    button.onClick.SetPersistentListenerState(j, UnityEventCallState.Off);
                }
                button.transition = Selectable.Transition.None;
                // <ShowSavedDialog>b__15_0: static dismiss handler
                button.onClick.AddListener(() => savedDialog.SetActive(false));
            }
        }
        savedDialog.transform.SetAsLastSibling();
        savedDialog.SetActive(false);
        savedDialog.SetActive(true);
    }

    // RVA 0x22D4254
    private Texture2D CaptureScene(Camera main)
    {
        RenderTexture rt = RenderTexture.GetTemporary(outputWidth, outputHeight, 24, RenderTextureFormat.ARGB32);
        GameObject obj = new GameObject("gallery_capture_cam");
        // ? the decompiler shuffled the position/rotation vector components; the two source reads are
        //   main.transform.position and main.transform.rotation
        obj.transform.SetPositionAndRotation(main.transform.position, main.transform.rotation);
        Camera cam = obj.AddComponent<Camera>();
        cam.CopyFrom(main);
        cam.enabled = false;
        cam.targetTexture = rt;
        cam.aspect = (float)outputWidth / (float)outputHeight;
        UniversalAdditionalCameraData srcData = CameraExtensions.GetUniversalAdditionalCameraData(main);
        UniversalAdditionalCameraData dstData = CameraExtensions.GetUniversalAdditionalCameraData(cam);
        dstData.renderShadows = srcData.renderShadows;
        dstData.renderPostProcessing = srcData.renderPostProcessing;
        dstData.antialiasing = srcData.antialiasing;
        dstData.antialiasingQuality = srcData.antialiasingQuality;
        dstData.volumeLayerMask = srcData.volumeLayerMask;
        cam.Render();
        Texture2D result = ReadBack(rt);
        UnityEngine.Object.Destroy(obj);
        RenderTexture.ReleaseTemporary(rt);
        return result;
    }

    // RVA 0x22D45C8
    private void DrawWatermark(Texture2D tex)
    {
        int w = tex.width;
        int texHeight = tex.height;
        int ft = (frameThickness < 0) ? 0 : Mathf.Min(frameThickness, w / 2);
        int fbt = (frameBottomThickness < 0) ? 0 : Mathf.Min(frameBottomThickness, texHeight / 2);
        FillRect(tex, 0, texHeight - ft, w, ft, frameColor);
        int mid = texHeight - (ft + fbt);
        FillRect(tex, 0, fbt, ft, mid, frameColor);
        FillRect(tex, w - ft, fbt, ft, mid, frameColor);
        if (fbt < 1)
        {
            return;
        }
        Texture2D strip = RenderTextStrip(w, fbt);
        Color32[] pixels = strip.GetPixels32();
        tex.SetPixels32(0, 0, w, fbt, pixels);
        UnityEngine.Object.Destroy(strip);
    }

    // RVA 0x22D4898
    private Texture2D RenderTextStrip(int width, int height)
    {
        RenderTexture rt = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
        GameObject camObj = new GameObject("gallery_watermark_cam");
        camObj.transform.position = new Vector3(0f, -10000f, 0f);
        Camera cam = camObj.AddComponent<Camera>();
        cam.enabled = false;
        cam.orthographic = true;
        cam.orthographicSize = (float)height / 2f;
        cam.aspect = (float)width / (float)height;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 10f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = frameColor;
        cam.cullingMask = 1 << watermark_layer;
        cam.targetTexture = rt;
        GameObject textObj = new GameObject("gallery_watermark_text");
        textObj.layer = watermark_layer;
        // ? the decompiler garbled the position components; intent is cam position + forward * 2
        textObj.transform.SetPositionAndRotation(camObj.transform.position + Vector3.forward * 2f, Quaternion.identity);
        TMP_Text tmp = textObj.AddComponent<TextMeshPro>();
        tmp.isOrthographic = true;
        tmp.font = (watermarkFont != null) ? watermarkFont : TMP_Settings.defaultFontAsset;
        tmp.text = watermarkText;
        tmp.fontSize = watermarkFontSize;
        tmp.color = watermarkTextColor;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.rectTransform.sizeDelta = new Vector2(width, height);
        tmp.ForceMeshUpdate(false, false);
        cam.enabled = true;
        cam.Render();
        cam.enabled = false;
        Texture2D result = ReadBack(rt);
        UnityEngine.Object.Destroy(textObj);
        UnityEngine.Object.Destroy(camObj);
        RenderTexture.ReleaseTemporary(rt);
        return result;
    }

    // RVA 0x22D44A4
    private static Texture2D ReadBack(RenderTexture rt)
    {
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = rt;
        int width = rt.width;
        int height = rt.height;
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0f, 0f, rt.width, rt.height), 0, 0);
        tex.Apply(false);
        RenderTexture.active = previous;
        return tex;
    }

    // RVA 0x22D4764
    private static void FillRect(Texture2D tex, int x, int y, int w, int h, Color color)
    {
        if (w < 1 || h < 1)
        {
            return;
        }
        Color32[] colors = new Color32[h * w];
        Color32 c = color;
        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = c;
        }
        tex.SetPixels32(x, y, w, h, colors);
    }

    // RVA 0x22D4D3C
    private static void showmessgae(string what)
    {
        if (cam3dmanager.me != null)
        {
            cam3dmanager.me.showmessgae(what, -1f, false);
        }
    }

    // RVA 0x22D4E10
    public SaveToGalleryButton()
    {
    }
}
