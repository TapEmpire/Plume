// Reconstructed for study from IL2CPP pseudo-C (decompiled/game/cam3dmanager.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
// COMPILE: CS7069 on the foreach over Touchscreen.current.touches (Update/UpdateTouch) -- the DummyDll ReadOnlyArray<T>
//          stub carries Il2CppDumper garbage interfaces (SmallXmlParser.IAttrList) and no indexer; resolves against real InputSystem.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using DigitalRuby.Tween;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

public class cam3dmanager : MonoBehaviour
{
    private enum MessageState
    {
        Idle,
        FadingIn,
        Showing,
        FadingOut
    }

    [Serializable]
    public struct p_action
    {
        public Color color;

        public float metalness;

        public float gloss;

        public Color emission;

        public parameter_lerper pln;

        // RVA 0x231777C
        public p_action(Color Co, float Me, float Gl, Color Em, parameter_lerper pl)
        {
            color = Co;
            metalness = Me;
            gloss = Gl;
            emission = Em;
            pln = pl;
        }
    }

    public struct CamPose
    {
        public float zoffset;

        public float rotX;

        public float rotY;

        public Vector3 pivot;
    }

    private enum TwoFingerMode
    {
        Undecided,
        Zoom,
        Rotate
    }

    public Vector3 deltaJoystick;

    public Vector3 inpv;

    public Vector2 joystick_screenposition;

    public bool replace_pan_with_coloring;

    public TextMeshProUGUI debugtext;

    public TextMeshProUGUI debugtext2;

    [SerializeField]
    private float messageDisplayTime;

    [SerializeField]
    private float reminderDisplayTime;

    [SerializeField]
    private float messageBoxPadding;

    [SerializeField]
    private float messageBoxMinHeight;

    [SerializeField]
    private float messageFadeInSpeed;

    [SerializeField]
    private float messageFadeOutSpeed;

    [SerializeField]
    private float messageMaxAlpha;

    public TextMeshProUGUI message_text;

    public Image message_panel;

    private float message_time;

    private Color messagePanelBaseColor;

    private Color messageTextBaseColor;

    private bool messageBaseColorsSaved;

    private MessageState messageState;

    private bool currentMessageIsReminder;

    public GameObject screen3d;

    public GameObject screen3d_paint_tools;

    public GameObject screen_magick;

    public GameObject screen_rate;

    public GameObject screen_openmodel;

    public GameObject paint_particle;

    public resentcolors_setter[] managed_resentcolors_setters;

    public float screenshots_are_dirty;

    public scene_container.Pmaterial[] m_pal_tmp;

    private Vector2 t0_pos_start;

    private Vector2 t0_pos_end;

    private Vector2 t0_pos_last;

    private Vector2 t0_pos_now;

    private Vector2 t0_pos_delta;

    private Vector2 t1_pos_start;

    private Vector2 t1_pos_end;

    private Vector2 t1_pos_last;

    private Vector2 t1_pos_now;

    public float zoffset;

    private float delta_zoffset;

    private float was_zoffset;

    private float now_zoffset;

    private float minzo;

    private float maxzo;

    private float startMaxzo;

    private float camspeed;

    public Vector3 defaultResetPosition;

    public Vector3 defaultResetRotation;

    [SerializeField]
    private MagicAnimSettings magicAnim;

    public float doubleTapRayDistance;

    public float doubleTapTimeWindow;

    public float doubleTapDistanceMultiplier;

    public float camspeedmultipler;

    public float camspeedmultipler_zoom;

    public float zoom_dpi_reference;

    public float zoom_screen_blend;

    public float camspeedmultipler_pan;

    public float pointzoom_Scale;

    public float panzoom_diff;

    private float camspeedreal;

    public float finalrotX;

    public float finalrotY;

    private float t0_starttime;

    private float t1_starttime;

    private float can_do_inertia;

    private float screenaspect;

    public float drag_threshold;

    public float drag_threshold_stylus_mul;

    private bool moved;

    private float touches_more;

    private float touches_more_start;

    private const float anglelimit = 50f;

    public Camera view_main_camera;

    public Color clean_model_color;

    public Color clean_background_color;

    public Color user_color;

    public float user_color_r;

    public float user_color_g;

    public float user_color_b;

    public Color user_emission;

    public float user_metal;

    public float user_gloss;

    public float user_emit_scale;

    public bool pipetteOverride;

    public Image pipetteBufferIndicator;

    public Color pipetteColor;

    public float pipetteColor_metal;

    public float pipetteColor_gloss;

    public Color pipetteColor_emission;

    public static cam3dmanager me;

    public GameObject managedmaterialcolor_ui;

    public GameObject managedmaterialcolor_ui2;

    public GameObject managedmaterialcolor_ui_h;

    public GameObject managedmaterialcolor_ui_s;

    public GameObject managedmaterialcolor_ui_v;

    public setcolorfromme_complicated complicated_setter;

    public setcolorfromme_complicated complicated_setter2;

    public RenderTexture render_color_tex;

    public GameObject dontanimate_ui;

    public GameObject managedStrapon;

    public GameObject touchA;

    public GameObject touchB;

    public Button btn_undo;

    public Button btn_redo;

    public GameObject managedcolorpalettewind_ui;

    public GameObject helpingscreen;

    private float doubletouch;

    private Vector2 doubletouch_point;

    public TMP_InputField wheretocopy_hex;

    public TMP_InputField wheretocopy_hex2;

    public TMP_Text where_To_Show_hex;

    public TMP_Text where_To_Show_hex2;

    public Vector3 move_little;

    public Vector3 move_limit;

    public environtment_conteiner environtments_default;

    public environtment_conteiner overwritten_env;

    private int etype;

    public GameObject[] light_sets;

    public GameObject skyObject;

    public ReflectionProbe skyReflection;

    public Light skyLight;

    public Light nightLight;

    public float cando;

    public Sprite turnon;

    public Sprite turnoff;

    public Sprite notset;

    public GameObject paletteSelectionRing;

    public TMP_Text lightPresetLabel;

    public Image lightPresetIcon;

    public Sprite lightIconDay;

    public Sprite lightIconNight;

    public RectTransform[] blockingtrns;

    public GameObject magickButton;

    public GameObject resetButton;

    public GameObject paint_allow_button;

    public GameObject paint_allow_button_icon_normal;

    public GameObject paint_allow_button_icon_locked;

    public GameObject gallery_download_button;

    public GameObject buy_subscription_panel;

    public bool is_locked_preview;

    public GameObject[] on_back_show;

    public GameObject[] on_back_hide;

    public GameObject helpButton;

    public Image progressBarFill;

    [SerializeField]
    private float progressBarFillSpeed;

    public Image progressRing;

    public TMP_Text progressPercentText;

    private int progressPercentShown;

    public GameObject active_model;

    public int active_model_index;

    public int active_folder_index;

    public string active_model_fullname;

    public string active_folder_name;

    private bool inProgressRecorded;

    private float _analyticsModelStartTime;

    private string _analyticsActiveModelName;

    public Light[] commonlightforemission;

    public Material defaultmaterial;

    public Material blinkmaterial;

    public Material blinkmaterial_2;

    private float blinktime;

    private float blinktime_end;

    private bool blinked;

    private Renderer toblink;

    public bool bloom_on;

    public int active_env_preset;

    public int activequality;

    private Vector3 waspos_of_cam;

    private Quaternion was_rot_of_cam;

    private Vector3 waspos_of_cam_localz;

    private int touchcount_all;

    private float wemoved;

    private bool[] touches;

    private List<float> averframes;

    private int glo_painted;

    private int glo_alltopaint;

    private int glo_shadow_offed;

    private const float emission_light_threshold = 0.25f;

    public float averframen;

    private bool wetouch;

    private bool wetouch_last;

    public List<p_action> p_actionlist;

    public int pcation_active;

    private Vector3 lastmaincampos;

    private int lasthelped;

    private float helpdone;

    private int rayCount;

    private float detectionRange;

    private float startbias;

    private float dontanimate;

    public GameObject[] visibleWindows;

    public int last_visible_window;

    private const int preview_cache_version = 1;

    public Camera screenshot_Camera;

    private Texture2D _screenshotReadbackTex;

    private bool modelpainted;

    private float buttonbounced;

    private static readonly int[] reminderThresholds;

    private static readonly string[][] reminderMessageVariants;

    private int reminderIndex;

    private bool reminderInitialized;

    private bool started;

    private bool blockTouch;

    private float scrDivide;

    private Vector2 touchZeroPrevPos;

    private Vector2 touchOnePrevPos;

    private Ray waspaintpointRay;

    private float needtopaintsmth;

    private float doubletapped;

    public float panstart;

    public float panstart_thres;

    private bool nowpan;

    private float panmade;

    private const float PANMADE_DELAY = 0.03f;

    private bool rotated;

    private int stylus_over_gate_frames;

    private bool drag_gate_passed;

    private bool rotated_2finger;

    private bool zoomed_2finger;

    private TwoFingerMode twoFingerMode;

    private float twoFingerStartMag;

    private bool two_finger_ready;

    private float pinchEMA;

    private float rotateEMA;

    private const float TWO_FINGER_EMA_ALPHA = 0.3f;

    private const float TWO_FINGER_PINCH_RATE_THRESHOLD = 0.0015f;

    private const float TWO_FINGER_ROTATE_RATE_THRESHOLD = 1.2f;

    private const float TWO_FINGER_HYSTERESIS = 1.5f;

    private const float TWO_FINGER_ACTIVATION = 0.7f;

    private const float TWO_FINGER_BOUNDARY_DECAY = 0.5f;

    public bool zoom_to_pinch_point;

    public float pinch_anchor_limit_mul;

    private Vector3 pinchAnchor;

    private Vector2 pinchAnchorScreen;

    private bool pinchAnchorValid;

    private Vector3 pointtozom;

    private Vector2 pointtozom2d;

    private bool gotpointtozoom;

    private float lastcenterapply;

    private float clearviewdst;

    private float badview;

    private float resdst;

    public float nearsizethes;

    private float last_hide_near_renderer;

    public scene_container.imperfection[] surfaces;

    public int active_surface;

    private float nowcenterdst;

    private float minimalpanspeedmul;

    private float lastpanpaint;

    private List<Collider> lastpaintedcollider;

    private bool catch_start_touch;

    private bool catch_move_touch;

    private bool catch_end_touch;

    private bool catch_start_touch2;

    private bool catch_move_touch2;

    private bool catch_end_touch2;

    private Vector2 t0_pos_start_2finger;

    private Vector2 t1_pos_start_2finger;

    private bool two_finger_start_captured;

    private bool rotate_pan;

    private bool loggedBusyTouch;

    public float MessageDisplayTime
    {
        // RVA 0x22E9CD8
        get
        {
            return messageDisplayTime;
        }
    }

    // RVA 0x22FC4A0 (.cctor)
    static cam3dmanager()
    {
        // ? reminderThresholds come from an InitializeArray blob; inferred from the 25/50/75/100 messages below.
        reminderThresholds = new int[4] { 25, 50, 75, 100 };
        reminderMessageVariants = new string[2][]
        {
            new string[4]
            {
                "25% done. A lovely start. Keep going whenever you feel like it.",
                "50% done. Halfway there — it's already looking cozy.",
                "75% done. Almost finished. The colors look wonderful.",
                "100% done. Finished beautifully. Take a moment to enjoy it."
            },
            new string[4]
            {
                "25% done. Little by little, your artwork is coming to life.",
                "50% done. So peaceful already. Take your time to perfect it.",
                "75% done. Just a few more touches left.",
                "100% done. You made something beautiful today."
            }
        };
    }

    // RVA 0x22E9CE0
    private void OnDestroy()
    {
        if (IAPManager.Instance != null)
        {
            IAPManager.Instance.OnSubscriptionChanged -= OnLockedPreviewSubscriptionChanged;
        }
    }

    // RVA 0x22E9E1C
    private void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        view_main_camera = GetComponent<Camera>();
        view_main_camera.enabled = false;
        me = this;
        CleanStalePreviewCache();
        user_color_r = 0f;
        user_color_g = 0.5f;
        user_color_b = 0.7297f;
        user_color = ColorFromHSV(0f, 0.5f, 0.7297f, 1f);
        zoffset = base.transform.localPosition.z;
        finalrotX = base.transform.parent.rotation.eulerAngles.x;
        finalrotY = base.transform.parent.rotation.eulerAngles.y;
        move_little = base.transform.parent.position;
        startMaxzo = maxzo;
        set_env(0, false);
        resetmodel(false);
        move_little = Vector3.zero;
    }

    // RVA 0x22EB4A8 (iterator body is <ReapplyCenterWithDelay>d__35.MoveNext, RVA 0x2318000)
    private IEnumerator ReapplyCenterWithDelay()
    {
        yield return new WaitForSeconds(1f);
        move_little = Vector3.zero;
    }

    // RVA 0x22EB51C
    public void showhelp(bool what)
    {
        Debug.Log("---------------------------------------------" + helpingscreen.name);
        helpingscreen.SetActive(what);
    }

    // RVA 0x22EA348
    public static Color ColorFromHSV(float h, float s, float v, [Optional] float a)
    {
        // h is in degrees, as ColorToHSV returns it. Checked against the shipped machine code.
        if (s == 0f)
        {
            return new Color(v, v, v, a);
        }
        float sector = h / 60f;
        int i = (int)sector;
        float f = sector - (float)i;
        float p = v * (1f - s);
        float q = v * (1f - s * f);
        float t = v * (1f - s * (1f - f));
        switch (i)
        {
            case 0:
                return new Color(v, t, p, a);
            case 1:
                return new Color(q, v, p, a);
            case 2:
                return new Color(p, v, t, a);
            case 3:
                return new Color(p, q, v, a);
            case 4:
                return new Color(t, p, v, a);
            default:
                return new Color(v, p, q, a);
        }
    }

    // RVA 0x22EB5D8
    public static void ColorToHSV(Color color, out float h, out float s, out float v)
    {
        float r = color.r;
        float g = color.g;
        float b = color.b;
        float max = Mathf.Max(Mathf.Max(r, g), b);
        float min = Mathf.Min(Mathf.Min(r, g), b);
        v = max;
        // ? epsilon guards mirror the decompiled thresholds (Mathf.Epsilon*8 and value*1e-6).
        if (Mathf.Max(Mathf.Abs(max) * 1E-06f, Mathf.Epsilon * 8f) > Mathf.Abs(max))
        {
            s = 0f;
            h = -1f;
            return;
        }
        float delta = max - min;
        s = delta / max;
        if (Mathf.Max(Mathf.Max(Mathf.Abs(min), Mathf.Abs(max)) * 1E-06f, Mathf.Epsilon * 8f) > Mathf.Abs(delta))
        {
            s = 0f;
            h = 0f;
            return;
        }
        float hue;
        if (r == max)
        {
            hue = (g - b) / delta;
        }
        else if (g == max)
        {
            hue = (b - r) / delta + 2f;
        }
        else
        {
            hue = (r - g) / delta + 4f;
        }
        hue *= 60f;
        if (hue < 0f)
        {
            hue += 360f;
        }
        h = hue;
    }

    // RVA 0x22EB760
    public static bool IsHex(string hexString)
    {
        // ? the decompiled null branch guards on an il2cpp global and may throw NRE; folded here into the empty check.
        if (!string.IsNullOrEmpty(hexString))
        {
            if (hexString.Length <= 32)
            {
                return Guid.TryParse(hexString.PadLeft(32, '0'), out Guid _);
            }
            throw new NotImplementedException("Use some other way to check the hex string!");
        }
        return false;
    }

    // RVA 0x22EB824
    public void set_textualHexColor(string ntext)
    {
        if (IsHex(ntext))
        {
            Color c = FromHex(ntext);
            ColorToHSV(c, out user_color_r, out user_color_g, out user_color_b);
            set_visual_colors_of_color_setter();
            set_colors_of_all();
        }
    }

    // RVA 0x22EBF54
    public void set_usercolorfromscreenshot()
    {
        // empty in this build
    }

    // RVA 0x22EBF58
    public void set_user_driven_color()
    {
        pipetteOverride = false;
        UpdatePipetteIndicator();
        managedmaterialcolor_ui.GetComponent<Image>().color = user_color + user_emission;
        int i = scene_container.me.active_material;
        scene_container.material_combined[i].color = user_color;
        scene_container.material_combined[i].metalness = user_metal;
        scene_container.material_combined[i].gloss = user_gloss;
        scene_container.material_combined[i].emission = user_emission;
        scene_container.material_combined[i].set = true;
        scene_container.me.add_resentcolors(user_color);
        scene_container.sync_mtl_lib();
        scene_container.me.update_managed_color_palette_ui();
    }

    // RVA 0x22EC1FC
    public void set_user_palette_driven_color()
    {
        pipetteOverride = false;
        UpdatePipetteIndicator();
        managedmaterialcolor_ui2.GetComponent<Image>().color = user_color + user_emission;
        palette_library_user_ui.me.set_active_user_pal_edit_color(user_color);
        scene_container.me.add_resentcolors(user_color);
    }

    // RVA 0x22EBE9C
    public void set_colors_of_all()
    {
        managedmaterialcolor_ui_h.GetComponent<Slider>().value = user_color_r;
        managedmaterialcolor_ui_s.GetComponent<Slider>().value = user_color_g;
        managedmaterialcolor_ui_v.GetComponent<Slider>().value = user_color_b;
    }

    // RVA 0x22EC0EC
    public void UpdatePipetteIndicator()
    {
        if (pipetteBufferIndicator == null)
        {
            return;
        }
        if (!pipetteOverride)
        {
            pipetteBufferIndicator.gameObject.SetActive(false);
        }
        else
        {
            pipetteBufferIndicator.gameObject.SetActive(true);
            pipetteBufferIndicator.color = pipetteColor;
        }
        scene_container.me.update_managed_color_palette_ui();
    }

    // RVA 0x22EBAD4
    public void set_visual_colors_of_color_setter()
    {
        user_color = ColorFromHSV(user_color_r, user_color_g, user_color_b, 1f);
        user_emission = user_color * user_emit_scale;
        managedmaterialcolor_ui.GetComponent<Image>().color = user_color + user_emission;
        managedmaterialcolor_ui2.GetComponent<Image>().color = user_color + user_emission;
        managedmaterialcolor_ui_h.GetComponentsInChildren<Image>(); // ? result unused in the decompile
        Image[] sImgs = managedmaterialcolor_ui_s.GetComponentsInChildren<Image>();
        for (int i = 0; i < sImgs.Length; i++)
        {
            sImgs[i].color = ColorFromHSV(user_color_r, user_color_g, 1f, 1f);
        }
        Image[] vImgs = managedmaterialcolor_ui_v.GetComponentsInChildren<Image>();
        for (int j = 0; j < vImgs.Length; j++)
        {
            vImgs[j].color = new Color(user_color_b, user_color_b, user_color_b, 1f);
        }
        complicated_setter.hue = user_color_r;
        complicated_setter.saturation = user_color_g;
        complicated_setter.value = user_color_b;
        complicated_setter.set_visuals();
        complicated_setter2.hue = user_color_r;
        complicated_setter2.saturation = user_color_g;
        complicated_setter2.value = user_color_b;
        complicated_setter2.set_visuals();
        wheretocopy_hex.text = ColorUtility.ToHtmlStringRGB(user_color);
        wheretocopy_hex2.text = ColorUtility.ToHtmlStringRGB(user_color);
        where_To_Show_hex.text = "# " + ColorUtility.ToHtmlStringRGB(user_color);
        where_To_Show_hex2.text = "# " + ColorUtility.ToHtmlStringRGB(user_color);
    }

    // RVA 0x22EC300
    public void set_user_colorR(float what)
    {
        if (!pipetteOverride)
        {
            UpdatePipetteIndicator();
        }
        user_color_r = what;
        user_color = ColorFromHSV(what, user_color_g, user_color_b, 1f);
        set_visual_colors_of_color_setter();
    }

    // RVA 0x22EC3A8
    public void set_user_colorG(float what)
    {
        if (!pipetteOverride)
        {
            UpdatePipetteIndicator();
        }
        user_color_g = what;
        user_color = ColorFromHSV(user_color_r, what, user_color_b, 1f);
        set_visual_colors_of_color_setter();
    }

    // RVA 0x22EC450
    public void set_user_colorB(float what)
    {
        if (!pipetteOverride)
        {
            UpdatePipetteIndicator();
        }
        user_color_b = what;
        user_color = ColorFromHSV(user_color_r, user_color_g, what, 1f);
        set_visual_colors_of_color_setter();
    }

    // RVA 0x22EC4F8
    public void set_user_gloss(float what)
    {
        user_gloss = what;
    }

    // RVA 0x22EC500
    public void set_user_metal(float what)
    {
        user_gloss = what; // ? the original writes user_gloss here, not user_metal -- looks like a copy/paste bug
    }

    // RVA 0x22EC508
    public void set_user_user_emission(float what)
    {
        user_emit_scale = what;
        user_emission = user_color * what;
    }

    // RVA 0x22EC520
    private void FlushPendingAbandon()
    {
        if (AnalyticsManager.Instance == null || string.IsNullOrEmpty(_analyticsActiveModelName))
        {
            return;
        }
        int percent = ((glo_alltopaint < 1) ? 0 : ((int)((float)glo_painted * 100f / (float)glo_alltopaint)));
        AnalyticsManager.Instance.LogModelAbandoned(_analyticsActiveModelName, percent);
        _analyticsActiveModelName = "";
    }

    // RVA 0x22EC68C
    private void switch_env()
    {
        etype = (etype + 1) % 3;
        set_env(etype, false);
    }

    // RVA 0x22EC6E4
    public void showmessgae(string what, [Optional] float displayTime, [Optional] bool isReminder)
    {
        string text = Loc.L(what);
        if (!isReminder && messageState != MessageState.Idle && currentMessageIsReminder)
        {
            return;
        }
        if (!messageBaseColorsSaved)
        {
            messagePanelBaseColor = message_panel.color;
            messageTextBaseColor = message_text.color;
            messageBaseColorsSaved = true;
        }
        currentMessageIsReminder = isReminder;
        if (displayTime <= 0f)
        {
            displayTime = messageDisplayTime;
        }
        message_time = Time.time + displayTime;
        message_text.text = text;
        Rect rect = message_panel.rectTransform.rect;
        // ? TMP margin is a Vector4; width subtracts the left (x) and right (z) margins
        float width = rect.width - message_text.margin.x - message_text.margin.z;
        Vector2 pref = message_text.GetPreferredValues(text, width, 0f);
        float height = Mathf.Max(pref.y + messageBoxPadding, messageBoxMinHeight);
        message_panel.rectTransform.sizeDelta = new Vector2(width, height);
        message_panel.gameObject.SetActive(true);
        message_panel.color = new Color(messagePanelBaseColor.r, messagePanelBaseColor.g, messagePanelBaseColor.b, 0f);
        message_text.color = new Color(messageTextBaseColor.r, messageTextBaseColor.g, messageTextBaseColor.b, 0f);
        messageState = MessageState.FadingIn;
    }

    // RVA 0x22EC940
    public void hidemessage()
    {
        if (messageState != MessageState.Idle)
        {
            message_panel.gameObject.SetActive(false);
            messageState = MessageState.Idle;
            currentMessageIsReminder = false;
        }
    }

    // RVA 0x22EC984
    private void manage_message()
    {
        if (messageState == MessageState.FadingOut)
        {
            float panelAlpha = Mathf.MoveTowards(message_panel.color.a, 0f, Time.deltaTime * messageFadeOutSpeed);
            message_panel.color = new Color(messagePanelBaseColor.r, messagePanelBaseColor.g, messagePanelBaseColor.b, panelAlpha);
            // ? the decompile fed the panel's new alpha into the text MoveTowards; read here as the text's own alpha.
            float textAlpha = Mathf.MoveTowards(message_text.color.a, 0f, Time.deltaTime * messageFadeOutSpeed);
            message_text.color = new Color(messageTextBaseColor.r, messageTextBaseColor.g, messageTextBaseColor.b, textAlpha);
            if (panelAlpha >= 0.01f || textAlpha >= 0.01f)
            {
                return;
            }
            message_panel.gameObject.SetActive(false);
            messageState = MessageState.Idle;
            currentMessageIsReminder = false;
        }
        else if (messageState == MessageState.Showing)
        {
            if (Time.time > message_time)
            {
                messageState = MessageState.FadingOut;
            }
        }
        else if (messageState == MessageState.FadingIn)
        {
            float panelAlpha = Mathf.MoveTowards(message_panel.color.a, messageMaxAlpha, Time.deltaTime * messageFadeInSpeed);
            message_panel.color = new Color(messagePanelBaseColor.r, messagePanelBaseColor.g, messagePanelBaseColor.b, panelAlpha);
            float textAlpha = Mathf.MoveTowards(message_text.color.a, messageTextBaseColor.a, Time.deltaTime * messageFadeInSpeed);
            message_text.color = new Color(messageTextBaseColor.r, messageTextBaseColor.g, messageTextBaseColor.b, textAlpha);
            if (panelAlpha < messageMaxAlpha - 0.01f || textAlpha < messageTextBaseColor.a - 0.01f)
            {
                return;
            }
            messageState = MessageState.Showing;
        }
    }

    // RVA 0x22ECC24
    private void blinkwithsomehing()
    {
        if (blinked)
        {
            return;
        }
        if (Time.time > blinktime && Time.time < blinktime_end && toblink != null)
        {
            float osc = Mathf.Sin(Time.time * 3f);
            float env = Mathf.Pow(Mathf.Sin((blinktime_end - Time.time) * 0.3333f * Mathf.PI), 0.3f);
            float e = Mathf.Sin((blinktime_end - Time.time) * 0.3333f * Mathf.PI);
            // ? per-channel Color math did not decompile (register aliasing on the Material.color reads/writes);
            //   r and a are driven by the sine 'e', and blinkmaterial_2 is that colour scaled by |osc|*env.
            Color c = blinkmaterial.color;
            c.r = e;
            c.a = e;
            blinkmaterial.color = c;
            blinkmaterial_2.color = c * (Mathf.Abs(osc) * env);
            RenderParams rp = new RenderParams(blinkmaterial);
            Graphics.RenderMesh(in rp, toblink.gameObject.GetComponent<MeshFilter>().sharedMesh, 0, toblink.transform.localToWorldMatrix);
            rp = new RenderParams(blinkmaterial_2);
            Graphics.RenderMesh(in rp, toblink.gameObject.GetComponent<MeshFilter>().sharedMesh, 0, toblink.transform.localToWorldMatrix);
        }
        if (Time.time > blinktime_end)
        {
            blinked = true;
        }
    }

    // RVA 0x22EB948
    public static Color FromHex(string hex)
    {
        if (hex.Length < 6)
        {
            throw new FormatException("Needs a string with a length of at least 6");
        }
        string rs = hex.Substring(0, 2);
        string gs = hex.Substring(2, 2);
        string bs = hex.Substring(4, 2);
        string as_ = ((hex.Length > 7) ? hex.Substring(6, 2) : "FF");
        int r = int.Parse(rs, NumberStyles.HexNumber);
        int g = int.Parse(gs, NumberStyles.HexNumber);
        int b = int.Parse(bs, NumberStyles.HexNumber);
        int a = int.Parse(as_, NumberStyles.HexNumber);
        // ? the Color construction did not decompile cleanly; reconstructed as RGBA bytes / 255.
        return new Color((float)r / 255f, (float)g / 255f, (float)b / 255f, (float)a / 255f);
    }

    // RVA 0x22ECFF8
    public void set_night_sources()
    {
        if (active_model == null)
        {
            return;
        }
        parameter_lerper[] lerpers = active_model.GetComponentsInChildren<parameter_lerper>();
        for (int i = 0; i < lerpers.Length; i++)
        {
            parameter_lerper pl = lerpers[i].GetComponent<parameter_lerper>();
            material_default_set mds = pl.GetComponent<material_default_set>();
            if (pl == null)
            {
                pl = lerpers[i].gameObject.AddComponent<parameter_lerper>();
            }
            if (pl == null || pl.colored)
            {
                continue;
            }
            Bounds bounds = lerpers[i].GetComponent<Renderer>().bounds;
            pl.shaderpoint_and_lerp = new Vector4(bounds.center.x, bounds.center.y, bounds.center.z, 0f);
            pl.storecolors();
            int rnd = UnityEngine.Random.Range(0, 5);
            if (mds != null)
            {
                pl.target_Emission = mds.target_Emission;
                pl.target_emission_scale = mds.target_emission_scale;
                Transform[] to_enable = mds.to_enable;
                for (int j = 0; j < to_enable.Length; j++)
                {
                    to_enable[j].gameObject.SetActive(false);
                }
            }
            else
            {
                pl.targetColor = scene_container.material_combined[rnd].color;
                pl.target_Smoothness = scene_container.material_combined[rnd].gloss;
                pl.target_Metallic = scene_container.material_combined[rnd].metalness;
                pl.target_emission_scale = 0f;
                pl.target_Emission = scene_container.material_combined[rnd].emission;
            }
            pl.setcolors(false);
        }
    }

    // RVA 0x22EA434
    public void set_env(int what, [Optional] bool instant)
    {
        active_env_preset = what;
        if (lightPresetLabel != null)
        {
            string label = ((what == 1) ? "Night" : ((what == 2) ? "Sunset" : "Day"));
            lightPresetLabel.text = Loc.L(label);
        }
        if (lightPresetIcon != null && lightIconDay != null && lightIconNight != null)
        {
            lightPresetIcon.sprite = ((what == 1) ? lightIconNight : lightIconDay);
        }
        if (skyObject != null && skyObject.GetComponent<parameter_lerper>() != null)
        {
            skyObject.GetComponent<parameter_lerper>().storecolors();
            environtment_conteiner env = ((overwritten_env == null) ? environtments_default : overwritten_env);
            parameter_lerper pl = skyObject.GetComponent<parameter_lerper>();
            // ? the lerper target fields below are written via raw offsets in the decompile.
            pl.targetColor = env.environtments[what].color;
            pl.target_Emission = new Color(0f, 0f, 0f, 1f);
            pl.target_Smoothness = 0.1f;
            pl.target_Metallic = 0f;
            pl.colored = false;
            pl.shaderpoint_and_lerp = new Vector4(0f, 0f, 0f, 1000f);
            pl.setcolors(instant);
            set_night_sources();
            for (int i = 0; i < env.environtments.Length; i++)
            {
                GameObject sobj = env.environtments[i].sobject;
                if (sobj == null)
                {
                    break;
                }
                if (i == what)
                {
                    sobj.SetActive(true);
                    skyLight = sobj.GetComponent<Light>();
                }
                else
                {
                    sobj.SetActive(false);
                }
            }
            skyReflection.RenderProbe();
        }
    }

    // RVA 0x22ED390
    private void doinertia()
    {
        // ? smooth return of the camera pivot toward the target rotation and position; the euler target is
        //   wrapped and the pitch clamped to +/-50 deg (anglelimit) via SIMD ops in the original.
        Quaternion current = base.transform.parent.rotation;
        Quaternion target = Quaternion.Euler(Mathf.Clamp(finalrotX, -50f, 50f), finalrotY, 0f);
        float dot = Mathf.Min(Mathf.Abs(Quaternion.Dot(current, target)), 1f);
        if (dot <= 0.999999f)
        {
            float angle = Mathf.Acos(dot) * 2f * 57.29578f;
            if (angle > 0f)
            {
                base.transform.parent.rotation = Quaternion.Lerp(current, target, Time.deltaTime * 10f);
            }
        }
        base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, new Vector3(0f, 0f, zoffset), Time.deltaTime * 5f);
        base.transform.localRotation = Quaternion.Lerp(base.transform.localRotation, Quaternion.Euler(0f, -180f, 0f), Time.deltaTime * 5f);
    }

    // RVA 0x22ED6FC
    public void QualitySet(int quality)
    {
        activequality = quality;
        manage_quality();
    }

    // RVA 0x22ED7C4
    public void QualitySwitch(bool qualityb)
    {
        activequality = (qualityb ? 0 : 1);
        manage_quality();
    }

    // RVA 0x22ED704
    public void manage_quality()
    {
        if (activequality == 0)
        {
            QualitySettings.SetQualityLevel(0);
        }
        if (activequality == 1)
        {
            int index = (bloom_on ? 2 : 1);
            QualitySettings.SetQualityLevel(index);
        }
        Debug.Log(QualitySettings.GetQualityLevel());
    }

    // RVA 0x22ED7D4
    private void Update()
    {
        manage_message();
        touchcount_all = 0;
        int ti = 0;
        // ? original indexes Touchscreen.current.touches[ti]; iterated here (DummyDll ReadOnlyArray stub lacks an indexer).
        foreach (TouchControl tc in Touchscreen.current.touches)
        {
            if (tc.press.value > 0f)
            {
                touches[ti] = true;
                touchcount_all++;
            }
            else if (touches[ti])
            {
                touchcount_all++;
                touches[ti] = false;
            }
            ti++;
        }
        if (touchcount_all < 2)
        {
            two_finger_ready = false;
        }
        wetouch = touchcount_all > 0;
        averframes.Add(1f / Time.unscaledDeltaTime);
        if (averframes.Count > 10)
        {
            averframes.RemoveAt(0);
        }
        float sum = 0f;
        for (int j = 0; j < averframes.Count; j++)
        {
            // ? modf-based round-to-even at the 0.01 step
            sum += (float)Math.Round(averframes[j] * 100f) / 100f;
        }
        averframen = sum / averframes.Count;
        debugtext.text = "";
        debugtext2.text = string.Format("{0}\n{1}", glo_painted, glo_alltopaint);
        if (!wetouch)
        {
            panstart = 0f;
            nowpan = false;
            started = false;
            rotated = false;
            stylus_over_gate_frames = 0;
            drag_gate_passed = false;
            two_finger_start_captured = false;
            touchA.SetActive(false);
            touchB.SetActive(false);
        }
        else
        {
            wemoved = Time.time + 0.03f;
            UpdateTouch();
        }
        wetouch_last = wetouch;
        waspos_of_cam = base.transform.parent.localPosition;
        was_rot_of_cam = base.transform.parent.rotation;
        waspos_of_cam_localz = base.transform.localPosition;
        blinkwithsomehing();
    }

    // RVA 0x22EE974
    private void FixedUpdate()
    {
        if (wetouch)
        {
            FixedUpdateTouch();
        }
        base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, new Vector3(0f, 0f, zoffset), Time.deltaTime * 10f);
        base.transform.parent.localPosition = Vector3.Lerp(base.transform.parent.localPosition, move_little, Time.deltaTime * 10f);
        base.transform.localRotation = Quaternion.Lerp(base.transform.localRotation, Quaternion.Euler(0f, -180f, 0f), Time.deltaTime * 10f);
        // ? target euler wrapped and pitch clamped to +/-50 deg (anglelimit) via SIMD in the original.
        Quaternion current = base.transform.parent.rotation;
        Quaternion target = Quaternion.Euler(Mathf.Clamp(finalrotX, -50f, 50f), finalrotY, 0f);
        float dot = Mathf.Min(Mathf.Abs(Quaternion.Dot(current, target)), 1f);
        if (dot <= 0.999999f)
        {
            float angle = Mathf.Acos(dot) * 2f * 57.29578f;
            if (angle > 0.01f)
            {
                base.transform.parent.rotation = Quaternion.Lerp(current, target, Time.deltaTime * 10f);
            }
        }
        if (screen3d_paint_tools.activeInHierarchy)
        {
            tapcontrol_paint(false);
        }
        checkifmodelisdone();
        if (dontanimate <= Time.time)
        {
            if (dontanimate_ui != null)
            {
                dontanimate_ui.SetActive(false);
            }
        }
        else if (dontanimate_ui != null)
        {
            dontanimate_ui.SetActive(true);
        }
        if (wemoved < Time.time)
        {
            Vector3 curParentLocal = base.transform.parent.localPosition;
            Quaternion curRot = base.transform.parent.rotation;
            float d = Mathf.Min(Mathf.Abs(Quaternion.Dot(was_rot_of_cam, curRot)), 1f);
            float drotAngle = ((d <= 0.999999f) ? (Mathf.Acos(d) * 2f * 57.29578f) : 0f);
            Vector3 curLocal = base.transform.localPosition;
            if (0.1f < Vector3.Distance(curParentLocal, waspos_of_cam) + drotAngle + Vector3.Distance(curLocal, waspos_of_cam_localz))
            {
                wemoved = Time.time + 0.3f;
            }
        }
        hide_near_renderer();
    }

    // RVA 0x22F3234
    public void p_undo()
    {
        if (pcation_active < 0)
        {
            showmessgae("Nothing to undo", -1f, false);
            return;
        }
        showmessgae("Undone", -1f, false);
        // ? the decompile wraps this body in a 2-iteration toggle loop (likely artifact); one undo step is applied.
        pcation_active = Mathf.Max(pcation_active - 1, 0);
        parameter_lerper pl = p_actionlist[pcation_active].pln;
        Vector3 pos = pl.transform.position;
        pl.shaderpoint_and_lerp = new Vector4(pos.x, pos.y, pos.z, 0f);
        pl.storecolors();
        pl.targetColor = p_actionlist[pcation_active].color;
        pl.target_Emission = p_actionlist[pcation_active].emission;
        pl.target_Metallic = p_actionlist[pcation_active].metalness;
        pl.target_Smoothness = p_actionlist[pcation_active].gloss;
        pl.setcolors(false);
        active_model.GetComponent<p_model_info>().fillmyitems();
    }

    // RVA 0x22F357C
    public void p_redo()
    {
        if (p_actionlist.Count - 1 <= pcation_active)
        {
            showmessgae("Nothing to redo", -1f, false);
            return;
        }
        showmessgae("Redone", -1f, false);
        // ? the decompile wraps this body in a 2-iteration toggle loop (likely artifact); one redo step is applied.
        int index = pcation_active + 1;
        pcation_active = index;
        if (p_actionlist.Count - 1 < index)
        {
            index = p_actionlist.Count - 1;
            pcation_active = index;
        }
        parameter_lerper pl = p_actionlist[index].pln;
        Vector3 pos = pl.transform.position;
        pl.shaderpoint_and_lerp = new Vector4(pos.x, pos.y, pos.z, 0f);
        pl.storecolors();
        pl.targetColor = p_actionlist[pcation_active].color;
        pl.target_Emission = p_actionlist[pcation_active].emission;
        pl.target_Metallic = p_actionlist[pcation_active].metalness;
        pl.target_Smoothness = p_actionlist[pcation_active].gloss;
        pl.setcolors(false);
        active_model.GetComponent<p_model_info>().fillmyitems();
    }

    // RVA 0x22F38EC
    private void p_addaction(parameter_lerper pl)
    {
        int size = p_actionlist.Count;
        if (pcation_active < size - 1)
        {
            // ? redo-stack trim; the decompiled start index was obfuscated, read as pcation_active + 1.
            int start = pcation_active + 1;
            p_actionlist.RemoveRange(start, size - start);
        }
        if (pl != null)
        {
            // ? the emission (4th) ctor arg came through garbled; read as now_Emission / target_Emission.
            p_actionlist.Add(new p_action(pl.nowColor, pl.now_Metallic, pl.now_Smoothness, pl.now_Emission, pl));
            p_actionlist.Add(new p_action(pl.targetColor, pl.target_Metallic, pl.target_Smoothness, pl.target_Emission, pl));
            pcation_active = p_actionlist.Count - 1;
        }
    }

    // RVA 0x22F3B8C
    private void p_addaction_redo(parameter_lerper pl)
    {
        if (pl != null)
        {
            p_actionlist.Add(new p_action(pl.targetColor, pl.target_Metallic, pl.target_Smoothness, pl.target_Emission, pl));
        }
    }

    // RVA 0x22F3CBC
    private void paint_core(parameter_lerper hrr, Vector3 point, Vector3 normal)
    {
        if (hrr == null)
        {
            return;
        }
        hrr.shaderpoint_and_lerp = new Vector4(point.x, point.y, point.z, 0f);
        hrr.storecolors();
        material_default_set mds = hrr.gameObject.GetComponent<material_default_set>();
        float emissionScale;
        if (!pipetteOverride)
        {
            int i = scene_container.me.active_material;
            if (mds != null)
            {
                hrr.targetColor = scene_container.material_combined[i].color;
                hrr.target_Smoothness = mds.target_Smoothness;
                hrr.target_Metallic = mds.target_Metallic;
                hrr.target_Emission = scene_container.material_combined[i].color;
                emissionScale = mds.target_emission_scale;
            }
            else
            {
                hrr.targetColor = scene_container.material_combined[i].color;
                hrr.target_Smoothness = scene_container.material_combined[i].gloss;
                hrr.target_Metallic = scene_container.material_combined[i].metalness;
                emissionScale = 0f;
                hrr.target_Emission = scene_container.material_combined[i].emission;
            }
        }
        else
        {
            hrr.targetColor = pipetteColor;
            hrr.target_Emission = pipetteColor;
            if (mds != null)
            {
                hrr.target_Smoothness = mds.target_Smoothness;
                hrr.target_Metallic = mds.target_Metallic;
                emissionScale = mds.target_emission_scale;
            }
            else
            {
                hrr.target_Smoothness = pipetteColor_gloss;
                hrr.target_Metallic = pipetteColor_metal;
                emissionScale = 0f;
            }
        }
        hrr.target_emission_scale = emissionScale;
        p_addaction(hrr);
        hrr.colored = true;
        hrr.setcolors(false);
        wemoved = 3f;
        active_model.GetComponent<p_model_info>().fillmyitems();
        if (!inProgressRecorded && active_model_fullname == "" && !string.IsNullOrEmpty(active_folder_name))
        {
            inProgressRecorded = true;
            scene_container.me.PromoteInProgress(active_folder_name, active_model.name.Replace("(Clone)", ""));
        }
    }

    // RVA 0x22F4038
    private void show_paint_fx(RaycastHit hit)
    {
        GameObject obj = Instantiate(paint_particle, hit.point - base.transform.forward * 0.1f, Quaternion.LookRotation(-base.transform.forward, Vector3.up));
        Destroy(obj, 2f);
        obj.transform.localScale = Vector3.one * Vector3.Distance(hit.point, base.transform.position);
        ParticleSystem.MainModule main = obj.GetComponent<ParticleSystem>().main;
        Color col = (pipetteOverride ? pipetteColor : scene_container.material_combined[scene_container.me.active_material].color);
        if (skyObject != null)
        {
            main.startColor = col * skyObject.GetComponent<parameter_lerper>().targetColor * 1.5f;
        }
    }

    // RVA 0x22F4460
    private void paintnow(RaycastHit hit)
    {
        if (screen3d_paint_tools.activeInHierarchy)
        {
            toblink = null;
            blinked = true;
            parameter_lerper hrr = hit.collider.GetComponent<parameter_lerper>();
            show_paint_fx(hit);
            paint_core(hrr, hit.point, hit.normal);
            HapticService.PlayLight();
        }
    }

    // RVA 0x22F0BE8
    private void tapcontrol_paint([Optional] bool override_tapped)
    {
        if (!override_tapped)
        {
            if (needtopaintsmth + 0.4f <= Time.time)
            {
                return;
            }
            if (Time.time <= doubletouch)
            {
                return;
            }
            if (moved)
            {
                return;
            }
            if (rotated)
            {
                return;
            }
        }
        needtopaintsmth = 0f;
        Physics.queriesHitBackfaces = false;
        if (Physics.Raycast(waspaintpointRay, out RaycastHit hit, 100f))
        {
            Debug.Log("Delayed paint");
            paintnow(hit);
            show_paint_fx(hit);
        }
    }

    // RVA 0x22F458C
    public void random_colorise()
    {
        if (!active_model.activeInHierarchy)
        {
            showmessgae("Open a model firstno model", -1f, false);
            return;
        }
        Transform[] trs = active_model.GetComponentsInChildren<Transform>();
        wemoved = 3f;
        for (int i = 0; i < trs.Length; i++)
        {
            if (trs[i].GetComponent<Collider>() == null)
            {
                continue;
            }
            parameter_lerper pl = trs[i].GetComponent<parameter_lerper>();
            if (pl == null)
            {
                pl = trs[i].gameObject.AddComponent<parameter_lerper>();
            }
            if (pl == null)
            {
                continue;
            }
            Bounds bounds = trs[i].GetComponent<Collider>().bounds;
            pl.shaderpoint_and_lerp = new Vector4(bounds.center.x, bounds.center.y, bounds.center.z, 0f);
            pl.storecolors();
            int rnd = UnityEngine.Random.Range(0, 6);
            material_default_set mds = pl.GetComponent<material_default_set>();
            float emissionScale;
            if (mds != null)
            {
                pl.targetColor = scene_container.material_combined[rnd].color;
                pl.target_Smoothness = mds.target_Smoothness;
                pl.target_Metallic = mds.target_Metallic;
                pl.target_Emission = scene_container.material_combined[rnd].color;
                emissionScale = mds.target_emission_scale;
            }
            else
            {
                pl.targetColor = scene_container.material_combined[rnd].color;
                pl.target_Smoothness = scene_container.material_combined[rnd].gloss;
                pl.target_Metallic = scene_container.material_combined[rnd].metalness;
                emissionScale = 0f;
                pl.target_Emission = scene_container.material_combined[rnd].emission;
            }
            pl.target_emission_scale = emissionScale;
            p_addaction(pl);
            pl.colored = true;
            pl.setcolors(false);
        }
        active_model.GetComponent<p_model_info>().fillmyitems();
    }

    // RVA 0x22F499C
    public void view_reset()
    {
        if (!active_model.activeInHierarchy)
        {
            showmessgae("Open a model first", -1f, false);
            return;
        }
        tween_bouncescale(magickButton, 1.2f);
        maxzo = startMaxzo;
        buttonbounced = Time.time + 10f;
        p_model_info pmi = ((active_model != null) ? active_model.GetComponent<p_model_info>() : null);
        if (pmi != null && pmi.cameraSettings.useCustom)
        {
            finalrotX = pmi.cameraSettings.rotX;
            finalrotY = pmi.cameraSettings.rotY;
            zoffset = pmi.cameraSettings.zOffset;
            move_little = pmi.cameraSettings.pivot;
        }
        else
        {
            zoffset = maxzo;
            finalrotX = -30f;
            finalrotY = 45f;
            move_little = Vector3.zero;
        }
        dontanimate = Time.time + 1.1f;
    }

    // RVA 0x22F4ED4
    public void move_to_view(Vector3 point)
    {
        lastmaincampos = point;
        zoffset *= 0.5f;
        tween_moveto_local(base.gameObject, new Vector3(0f, 0f, zoffset), 0.5f);
        tween_moveto_local(base.transform.parent.gameObject, point, 0.5f);
        move_little = point;
        dontanimate = Time.time + 0.5f;
    }

    // RVA 0x22F5214
    public static void dbg_drawCross(Vector3 pos)
    {
        // ? the DrawRay color and duration args did not decompile cleanly.
        Debug.DrawRay(pos - Vector3.right * 0.5f, Vector3.right, default(Color));
        Debug.DrawRay(pos - Vector3.up * 0.5f, Vector3.up, default(Color));
        Debug.DrawRay(pos - Vector3.forward * 0.5f, Vector3.forward, default(Color));
    }

    // RVA 0x22F53FC
    public Vector3 GetBestDirection(Transform whocheck, Vector3 center, Vector3 scale)
    {
        float minScale = Mathf.Min(Mathf.Min(scale.x, scale.y), scale.z);
        Vector3 accum = Vector3.zero;
        Physics.queriesHitBackfaces = true;
        for (int k = 0; k < rayCount; k++)
        {
            float angle = (float)k * 2.399963f;
            float t = (float)k / (float)(rayCount - 1);
            float y = 1f - 2f * t;
            float r = Mathf.Sqrt(1f - y * y);
            Vector3 dir = new Vector3(Mathf.Cos(angle) * r, y, Mathf.Sin(angle) * r);
            dir = whocheck.TransformDirection(dir);
            float mag = dir.magnitude;
            Vector3 ndir = ((mag <= 1E-05f) ? Vector3.zero : (dir / mag));
            Vector3 start = center + ndir * minScale;
            float hitDist;
            if (Physics.Raycast(start, dir, out RaycastHit hit, detectionRange))
            {
                hitDist = hit.distance;
                Debug.DrawRay(start, dir * hitDist, default(Color), detectionRange);
            }
            else
            {
                hitDist = detectionRange;
                Debug.DrawRay(start, dir * detectionRange, default(Color), detectionRange);
            }
            accum += dir * hitDist;
        }
        Debug.DrawRay(center, accum * detectionRange, default(Color), detectionRange);
        // ? the decompiled return value was lost (SIMD registers); returns the accumulated open-direction sum.
        return accum;
    }

    // RVA 0x22F58D4
    public void help()
    {
        if (!active_model.activeInHierarchy)
        {
            showmessgae("Open a model first", -1f, false);
            return;
        }
        Debug.Log("help");
        if (Time.time < helpdone)
        {
            return;
        }
        Transform[] parts = active_model.GetComponentsInChildren<Transform>();
        helpdone = Time.time + 0.75f;
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i].GetComponent<parameter_lerper>() == null)
            {
                continue;
            }
            if (parts[i].GetComponent<parameter_lerper>().colored)
            {
                continue;
            }
            material_default_set mds = parts[i].GetComponent<material_default_set>();
            if (mds != null && !mds.Counts)
            {
                continue;
            }
            if (parts[i].GetComponent<background_colored>() != null)
            {
                continue;
            }
            if (parts[i].GetComponent<Collider>() == null)
            {
                continue;
            }
            Bounds colBounds = parts[i].GetComponent<Collider>().bounds;
            Vector3 size = colBounds.extents * 2f;
            if (size.magnitude < float.Epsilon)
            {
                Debug.Log("Zero mesh! " + parts[i].name);
                continue;
            }
            Transform parent = base.transform.parent;
            base.transform.SetParent(null);
            move_little = parts[i].GetComponent<Renderer>().bounds.center;
            Bounds rb = parts[i].GetComponent<Renderer>().bounds;
            // ? FUN_023fca94 reads the doubled extents and returns their largest component.
            float ext = Mathf.Max(rb.extents.x * 2f, Mathf.Max(rb.extents.y * 2f, rb.extents.z * 2f));
            zoffset = Mathf.Clamp(ext * 1.5f, 1f, maxzo);
            move_little = new Vector3(Mathf.Clamp(move_little.x, 0f - move_limit.x, move_limit.x), Mathf.Clamp(move_little.y, 0f - move_limit.y, move_limit.y), Mathf.Clamp(move_little.z, 0f - move_limit.z, move_limit.z));
            parent.position = move_little;
            dbg_drawCross(move_little);
            Bounds rb2 = parts[i].GetComponent<Renderer>().bounds;
            float ext2 = Mathf.Max(rb2.extents.x * 2f, Mathf.Max(rb2.extents.y * 2f, rb2.extents.z * 2f));
            zoffset = Mathf.Clamp(ext2 * 2.5f, 1f, maxzo);
            base.transform.SetParent(parent);
            Bounds rb3 = parts[i].GetComponent<Renderer>().bounds;
            Vector3 center = rb3.center;
            Vector3 scale = rb3.extents * 2f;
            GetBestDirection(parts[i], center, scale);
            // ? the yaw is derived from the framed part via Atan2-family helpers (FUN_023fcb94/cc70/cd38); reconstructed approximately.
            finalrotY = 0f - Mathf.Atan2(center.x - move_little.x, center.z - move_little.z) * 57.29578f;
            tween_rotate_to_local(parent.gameObject, move_little, Quaternion.Euler(Mathf.Clamp(finalrotX, -50f, 50f), finalrotY, 0f), 0.5f);
            blinktime = Time.time + 0.5f;
            blinked = false;
            blinktime_end = Time.time + 3.5f;
            toblink = parts[i].GetComponent<Renderer>();
            lasthelped = i;
            return;
        }
        showmessgae("All parts colored", -1f, false);
    }

    // RVA 0x22F6654 (iterator body is <coroutinerefresh>d__244.MoveNext, RVA 0x2318504)
    private IEnumerator coroutinerefresh()
    {
        yield return new WaitForSeconds(0.1f);
        active_model.GetComponent<p_model_info>().readmyitemstoscene();
        yield return null;
    }

    // RVA 0x22F66C8
    public void openresetwindow()
    {
        screen_openmodel.SetActive(true);
    }

    // RVA 0x22F66E4
    public void setscene(GameObject iscene, int mfolder, int mmodel, [Optional] string custommodel, [Optional] string folderName)
    {
        active_folder_index = mfolder;
        active_model_index = mmodel;
        active_model_fullname = custommodel;
        active_folder_name = folderName;
        inProgressRecorded = false;
        view_main_camera.enabled = true;
        if (active_model != null)
        {
            active_model.SetActive(false);
        }
        active_model = iscene;
        active_model.SetActive(true);
        StartCoroutine(coroutinerefresh());
        active_model.GetComponent<p_model_info>().loadinternalprogressdata(custommodel);
        overwritten_env = active_model.GetComponentInChildren<environtment_conteiner>();
        set_env(active_model.GetComponent<p_model_info>().skymode, false);
        scene_container.me.active_material = 0;
        scene_container.me.update_managed_color_palette_ui();
        if (gallery_download_button != null)
        {
            gallery_download_button.SetActive((custommodel != "") && !is_locked_preview);
        }
        if (custommodel != "" || is_locked_preview)
        {
            screen3d.SetActive(true);
            screen3d_paint_tools.SetActive(false);
            if (is_locked_preview)
            {
                if (IAPManager.Instance != null)
                {
                    IAPManager.Instance.OnSubscriptionChanged -= OnLockedPreviewSubscriptionChanged;
                    IAPManager.Instance.OnSubscriptionChanged += OnLockedPreviewSubscriptionChanged;
                }
                if (AnalyticsManager.Instance != null && active_model != null)
                {
                    AnalyticsManager.Instance.LogPremiumPreview(active_model.name.Replace("(Clone)", ""));
                }
            }
        }
        else
        {
            screen3d_paint_tools.SetActive(true);
            FlushPendingAbandon();
            reminderInitialized = false;
            _analyticsActiveModelName = ((active_model != null) ? active_model.name.Replace("(Clone)", "") : "");
            _analyticsModelStartTime = Time.realtimeSinceStartup;
            if (AnalyticsManager.Instance != null)
            {
                AnalyticsManager.Instance.LogModelStart(_analyticsActiveModelName);
            }
            if (TutorialManager.Instance != null)
            {
                TutorialManager.Instance.TryShowOnOpen();
            }
            checkifmodelisdone();
            if (glo_painted > 0)
            {
                openresetwindow();
                return;
            }
            screen3d.SetActive(true);
        }
    }

    // RVA 0x22F6DC4
    public void restore_visible_window()
    {
        visibleWindows[last_visible_window].SetActive(true);
        GetComponent<Camera>().enabled = false;
    }

    // RVA 0x22F6E54
    public void store_visible_window(int what)
    {
        Debug.Log(string.Format("store window {0}", what));
        last_visible_window = what;
    }

    // RVA 0x22F6F10
    public void dbgupdatesceneitms()
    {
        active_model.GetComponent<p_model_info>().readmyitemstoscene();
    }

    // RVA 0x22EA0BC
    private void CleanStalePreviewCache()
    {
        // ? the original wrapped this in try/catch (exception handlers present in the table); the catch body did not decompile.
        if (PlayerPrefs.GetInt("preview_cache_version", 0) < 1)
        {
            string[] files = System.IO.Directory.GetFiles(Application.persistentDataPath, "*_empt.png");
            for (int i = 0; i < files.Length; i++)
            {
                System.IO.File.Delete(files[i]);
            }
            Debug.Log(string.Format("CleanStalePreviewCache: deleted {0} _empt previews", files.Length));
            PlayerPrefs.SetInt("preview_cache_version", 1);
            PlayerPrefs.Save();
        }
    }

    // RVA 0x22F6F6C
    public CamPose GetCamPose()
    {
        CamPose result = default(CamPose);
        result.zoffset = zoffset;
        result.pivot = new Vector3(move_little.x, move_little.y, move_little.z);
        result.rotX = finalrotX;
        result.rotY = finalrotY;
        return result;
    }

    // RVA 0x22F6F94
    public void SetCamPose(CamPose p)
    {
        zoffset = p.zoffset;
        finalrotX = p.rotX;
        finalrotY = p.rotY;
        move_little = p.pivot;
    }

    // RVA 0x22F6FD4
    public void take_Screenshot(string postfix)
    {
        p_model_info pmi = ((active_model != null) ? active_model.GetComponent<p_model_info>() : null);
        bool isPick = (postfix == "_pick");
        Transform camTr = screenshot_Camera.transform;
        Vector3 pos;
        Quaternion rot;
        if (pmi != null && pmi.cameraSettings.useCustom)
        {
            // ? framing from pmi.cameraSettings; the exact Quaternion/Vector composition was heavily register-garbled.
            p_model_info.CameraSettings cs = pmi.cameraSettings;
            Quaternion q = Quaternion.Euler(cs.rotX + (isPick ? cs.pickRotX : 0f), cs.rotY + (isPick ? cs.pickRotY : 0f), 0f);
            Vector3 shift = (isPick ? (q * Vector3.left * cs.pickShift) : Vector3.zero);
            float fwdZ = cs.zOffset + cs.previewExtraZ + (isPick ? cs.pickExtraZ : 0f);
            float lift = cs.previewLift + (isPick ? cs.pickLift : 0f);
            pos = cs.pivot + Vector3.up * lift + shift + q * new Vector3(0f, 0f, fwdZ);
            rot = q * Quaternion.Euler(0f, -180f, 0f);
        }
        else
        {
            pos = base.transform.position;
            rot = base.transform.rotation;
        }
        camTr.SetPositionAndRotation(pos, rot);
        screenshot_Camera.enabled = true;
        bool dim = (postfix == "_empt" || postfix == "_pick");
        bool[] saved = new bool[commonlightforemission.Length];
        for (int i = 0; i < commonlightforemission.Length; i++)
        {
            saved[i] = commonlightforemission[i].enabled;
            if (dim)
            {
                commonlightforemission[i].enabled = false;
            }
        }
        screenshot_Camera.Render();
        for (int j = 0; j < commonlightforemission.Length; j++)
        {
            commonlightforemission[j].enabled = saved[j];
        }
        int w = screenshot_Camera.targetTexture.width;
        int h = screenshot_Camera.targetTexture.height;
        if (_screenshotReadbackTex == null || _screenshotReadbackTex.width != w || _screenshotReadbackTex.height != h)
        {
            if (_screenshotReadbackTex != null)
            {
                Destroy(_screenshotReadbackTex);
            }
            _screenshotReadbackTex = new Texture2D(w, h, TextureFormat.RGB24, false);
        }
        RenderTexture.active = screenshot_Camera.targetTexture;
        _screenshotReadbackTex.ReadPixels(new Rect(0f, 0f, w, h), 0, 0);
        _screenshotReadbackTex.Apply();
        byte[] bytes = _screenshotReadbackTex.EncodeToJPG();
        string path = Application.persistentDataPath + "/" + active_model.name.Replace("(Clone)", "") + postfix + ".png";
        System.IO.File.WriteAllBytes(path, bytes);
        RenderTexture.active = null;
        screenshot_Camera.enabled = false;
    }

    // RVA 0x22F78F0
    public void reload_last_scene_now_after_screenshots()
    {
        if (active_model == null)
        {
            showmessgae("Model was lost during processing", -1f, false);
        }
        setGalleryToPaint();
        paint_allow_button.SetActive(false);
        if (gallery_download_button != null)
        {
            gallery_download_button.SetActive(false);
        }
        screen3d_paint_tools.SetActive(true);
    }

    // RVA 0x22F79E8
    public void setGalleryToPaint()
    {
        active_model_fullname = "";
    }

    // RVA 0x22F7A34
    public void OnPaintAllowClicked()
    {
        if (!is_locked_preview)
        {
            screen3d_paint_tools.SetActive(true);
            setGalleryToPaint();
            paint_allow_button.SetActive(false);
            if (gallery_download_button != null)
            {
                gallery_download_button.SetActive(false);
            }
        }
        else
        {
            if (AnalyticsManager.Instance != null)
            {
                AnalyticsManager.Instance.LogPaywallShown("locked_model");
            }
            if (buy_subscription_panel != null)
            {
                buy_subscription_panel.SetActive(true);
            }
        }
    }

    // RVA 0x22F7BDC
    private void OnLockedPreviewSubscriptionChanged(bool isSubscribed)
    {
        if (!isSubscribed || !is_locked_preview)
        {
            return;
        }
        is_locked_preview = false;
        if (IAPManager.Instance != null)
        {
            IAPManager.Instance.OnSubscriptionChanged -= OnLockedPreviewSubscriptionChanged;
        }
        paint_allow_button.SetActive(false);
        if (paint_allow_button_icon_normal != null)
        {
            paint_allow_button_icon_normal.SetActive(true);
        }
        if (paint_allow_button_icon_locked != null)
        {
            paint_allow_button_icon_locked.SetActive(false);
        }
        screen3d_paint_tools.SetActive(true);
    }

    // RVA 0x22F7DC0
    public void savescene([Optional] bool gal)
    {
        if (active_model == null)
        {
            return;
        }
        string pf = "";
        if (gal)
        {
            p_model_info pmi = active_model.GetComponent<p_model_info>();
            string name = active_model.GetComponent<p_model_info>().name.Replace("(Clone)", "");
            if (pmi.checkEqualModels(name))
            {
                Debug.Log("already have this");
                return;
            }
            Debug.Log("dont have this");
            pf = "_gal" + getlastfilenumber(active_model.GetComponent<p_model_info>().name);
            active_model_fullname = active_model.GetComponent<p_model_info>().name.Replace("(Clone)", "") + pf;
        }
        else if (active_model_fullname != "")
        {
            return;
        }
        take_Screenshot(pf);
        active_model.GetComponent<p_model_info>().saveinternalprogressdata(pf);
        if (!gal && glo_alltopaint > 0)
        {
            string key = "i2pct_" + active_model.GetComponent<p_model_info>().name.Replace("(Clone)", "");
            PlayerPrefs.SetInt(key, (int)((float)glo_painted * 100f / (float)glo_alltopaint));
            PlayerPrefs.Save();
        }
        view_main_camera.enabled = false;
        screenshots_are_dirty = Time.time + 1f;
    }

    // RVA 0x22F8414
    public void savescene_and_gallery_if_done()
    {
        hidemessage();
        if (on_back_show != null)
        {
            for (int i = 0; i < on_back_show.Length; i++)
            {
                if (on_back_show[i] != null)
                {
                    on_back_show[i].SetActive(true);
                }
            }
            on_back_show = null;
        }
        if (on_back_hide != null)
        {
            for (int j = 0; j < on_back_hide.Length; j++)
            {
                if (on_back_hide[j] != null)
                {
                    on_back_hide[j].SetActive(false);
                }
            }
            on_back_hide = null;
        }
        if (!is_locked_preview)
        {
            savescene(false);
            if (modelpainted)
            {
                if (active_model_fullname == "")
                {
                    savescene(true);
                }
                if (modelpainted && FreeModelsOfferManager.Instance != null)
                {
                    FreeModelsOfferManager.Instance.TryShowAfterCompletion();
                }
            }
            FlushPendingAbandon();
            return;
        }
        is_locked_preview = false;
        if (paint_allow_button_icon_normal != null)
        {
            paint_allow_button_icon_normal.SetActive(true);
        }
        if (paint_allow_button_icon_locked != null)
        {
            paint_allow_button_icon_locked.SetActive(false);
        }
        if (IAPManager.Instance != null)
        {
            IAPManager.Instance.OnSubscriptionChanged -= OnLockedPreviewSubscriptionChanged;
        }
        view_main_camera.enabled = false;
    }

    // RVA 0x22F818C
    public string getlastfilenumber(string filename)
    {
        int maxIdx = -1;
        string baseName = filename.Replace("(Clone)", "");
        string[] files = System.IO.Directory.GetFiles(Application.persistentDataPath);
        for (int i = 0; i < files.Length; i++)
        {
            if (files[i].Contains(".json") && files[i].Contains(baseName + "_gal"))
            {
                string numPart = files[i].Split("_gal", StringSplitOptions.None)[1].Replace(".json", "");
                if (int.TryParse(numPart, out int n) && n > maxIdx)
                {
                    maxIdx = n;
                }
            }
        }
        Debug.Log(string.Format("max gal index for {0} is {1}", baseName, maxIdx));
        return (maxIdx + 1).ToString("0000");
    }

    // RVA 0x22F87AC
    private void OnApplicationFocus(bool hasFocus)
    {
        Debug.Log(string.Format("Focus! {0}", hasFocus));
        started = false;
        wetouch = false;
        touchcount_all = 0;
        for (int i = 0; i < touches.Length; i++)
        {
            touches[i] = false;
        }
        catch_start_touch = false;
        catch_move_touch = false;
        catch_end_touch = false;
        t0_pos_delta = Vector2.zero;
        dontanimate = Time.time + 0.3f;
        if (!hasFocus)
        {
            FlushPendingAbandon();
            if (active_model != null)
            {
                active_model.GetComponent<p_model_info>().saveinternalprogressdata("");
                screenshots_are_dirty = Time.time + 1f;
            }
        }
    }

    // RVA 0x22EAAA8
    public void resetmodel([Optional] bool save)
    {
        p_actionlist.Clear();
        pcation_active = -1;
        reminderInitialized = false;
        TweenFactory.Clear();
        if (active_model == null)
        {
            return;
        }
        active_model.transform.position = Vector3.zero;
        scene_container.me.resetcolors_u_pal();
        Transform[] parts = active_model.GetComponentsInChildren<Transform>();
        modelpainted = false;
        set_env(0, false);
        List<string> seen = new List<string>();
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i].GetComponent<parameter_lerper>() == null && parts[i].GetComponent<Collider>() != null && parts[i].GetComponent<Renderer>() != null)
            {
                parts[i].gameObject.AddComponent<parameter_lerper>();
            }
            if (parts[i].GetComponent<parameter_lerper>() == null)
            {
                continue;
            }
            string nm = parts[i].name;
            if (seen.Contains(nm))
            {
                Debug.Log("already in model " + parts[i].name);
            }
            else
            {
                seen.Add(nm);
            }
            parameter_lerper plr = parts[i].GetComponent<parameter_lerper>();
            if (parts[i].GetComponent<background_colored>() != null)
            {
                plr.targetColor = clean_background_color;
            }
            else
            {
                plr.targetColor = clean_model_color;
            }
            plr.target_Emission = new Color(0f, 0f, 0f, 1f);
            plr.target_Metallic = 0f;
            plr.target_emission_scale = 0f;
            plr.target_Smoothness = 0.1f;
            plr.colored = false;
            Vector3 c = base.transform.position;
            if (parts[i].GetComponent<Collider>() != null)
            {
                c = parts[i].GetComponent<Collider>().bounds.center;
            }
            plr.shaderpoint_and_lerp = new Vector4(c.x, c.y, c.z, 0f);
            plr.setcolors(false);
            material_default_set mds = parts[i].GetComponent<material_default_set>();
            if (mds != null && mds.to_enable != null)
            {
                for (int k = 0; k < mds.to_enable.Length; k++)
                {
                    mds.to_enable[k].gameObject.SetActive(false);
                }
            }
        }
        if (active_model.GetComponent<Animator>() != null)
        {
            active_model.GetComponent<Animator>().Play("stop");
        }
        if (save)
        {
            active_model.GetComponent<p_model_info>().fillmyitems();
            inProgressRecorded = false;
            if (active_model_fullname == "" && !string.IsNullOrEmpty(active_folder_name) && active_model != null)
            {
                scene_container.me.RemoveInProgress(active_folder_name, active_model.name.Replace("(Clone)", ""));
            }
        }
        view_reset();
    }

    // RVA 0x22F0D6C
    public void checkifmodelisdone()
    {
        if (active_model == null)
        {
            modelpainted = false;
            return;
        }
        Transform[] parts = active_model.GetComponentsInChildren<Transform>();
        glo_shadow_offed = 0;
        glo_painted = 0;
        glo_alltopaint = 0;
        int lightsUsed = 0;
        for (int i = 0; i < parts.Length; i++)
        {
            parameter_lerper pl = parts[i].GetComponent<parameter_lerper>();
            if (pl == null)
            {
                continue;
            }
            float emis = pl.target_emission_scale * Mathf.Max(pl.target_Emission.r, Mathf.Max(pl.target_Emission.g, pl.target_Emission.b));
            if (active_env_preset == 0 || active_env_preset == 2)
            {
                emis = 0f;
            }
            // ? the emission light-group propagation below is register-garbled; reconstructed as enable + set Light.color.
            if (emis > 0.25f)
            {
                if (pl.colored)
                {
                    parts[i].GetComponent<Renderer>().material.SetColor("_Emission_1", pl.target_Emission);
                    material_default_set mds = parts[i].GetComponent<material_default_set>();
                    if (mds != null)
                    {
                        for (int g = 0; g < mds.to_enable.Length; g++)
                        {
                            mds.to_enable[g].gameObject.SetActive(true);
                            if (mds.to_enable[g].GetComponent<Light>() != null)
                            {
                                mds.to_enable[g].GetComponent<Light>().color = pl.target_Emission;
                            }
                        }
                    }
                    else if (pl.allow_light_spawn && lightsUsed < commonlightforemission.Length)
                    {
                        Bounds rb = parts[i].GetComponent<Renderer>().bounds;
                        Light lt = commonlightforemission[lightsUsed];
                        lt.color = pl.target_Emission;
                        lt.transform.position = rb.center;
                        lt.enabled = true;
                        Vector3 sz = rb.extents * 2f;
                        lt.range = Mathf.Sqrt(sz.x * sz.x + sz.y * sz.y + sz.z * sz.z) * Mathf.Clamp(pl.target_emission_scale, 1f, 10000f);
                        lightsUsed++;
                    }
                }
            }
            else if (emis > 0.01f)
            {
                if (pl.colored)
                {
                    parts[i].GetComponent<Renderer>().material.SetColor("_Emission_1", pl.target_Emission);
                    material_default_set mds2 = parts[i].GetComponent<material_default_set>();
                    if (mds2 != null)
                    {
                        for (int g = 0; g < mds2.to_enable.Length; g++)
                        {
                            mds2.to_enable[g].gameObject.SetActive(true);
                            if (mds2.to_enable[g].GetComponent<Light>() != null)
                            {
                                mds2.to_enable[g].GetComponent<Light>().color = pl.target_Emission;
                            }
                        }
                    }
                }
            }
            else
            {
                parts[i].GetComponent<Renderer>().material.SetColor("_Emission_1", new Color(0f, 0f, 0f, 1f));
                material_default_set mds3 = parts[i].GetComponent<material_default_set>();
                if (mds3 != null)
                {
                    for (int g = 0; g < mds3.to_enable.Length; g++)
                    {
                        mds3.to_enable[g].gameObject.SetActive(false);
                    }
                }
            }
            material_default_set mdsC = parts[i].GetComponent<material_default_set>();
            bool counts = (mdsC == null || mdsC.Counts);
            if (counts)
            {
                glo_alltopaint++;
            }
            if (counts && pl.colored)
            {
                glo_painted++;
            }
            if (parts[i].GetComponent<Renderer>().shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.Off)
            {
                glo_shadow_offed++;
            }
        }
        for (int d = lightsUsed; d < commonlightforemission.Length; d++)
        {
            commonlightforemission[d].enabled = false;
        }
        if ((float)glo_alltopaint * 0.8f < (float)glo_painted && !modelpainted)
        {
            modelpainted = true;
            if (active_model != null && active_model_fullname == "" && !string.IsNullOrEmpty(active_folder_name))
            {
                scene_container.me.RemoveInProgress(active_folder_name, active_model.name.Replace("(Clone)", ""));
            }
        }
        if (modelpainted && Time.time > dontanimate && (TutorialManager.Instance == null || !TutorialManager.Instance.IsAnyPanelVisible()))
        {
            magickButton.SetActive(true);
            if (Time.time > buttonbounced)
            {
                tween_bouncescale(magickButton, 1.2f);
                buttonbounced = Time.time + 5f;
            }
        }
        else
        {
            magickButton.SetActive(false);
        }
        if (progressBarFill != null)
        {
            float fill = ((glo_alltopaint < 1) ? 0f : ((float)glo_painted / (float)glo_alltopaint));
            RectTransform rt = progressBarFill.rectTransform;
            Vector2 am = rt.anchorMax;
            am.x = Mathf.MoveTowards(am.x, fill, Time.deltaTime * progressBarFillSpeed);
            rt.anchorMax = am;
            if (progressRing != null)
            {
                progressRing.fillAmount = am.x;
            }
        }
        if (progressPercentText != null)
        {
            int shown = ((glo_alltopaint < 1) ? 0 : ((int)((float)glo_painted * 100f / (float)glo_alltopaint)));
            if (shown != progressPercentShown)
            {
                progressPercentShown = shown;
                progressPercentText.text = shown.ToString() + "%";
            }
        }
        if (glo_alltopaint < 1)
        {
            return;
        }
        int percent = (int)((float)glo_painted * 100f / (float)glo_alltopaint);
        if (!reminderInitialized)
        {
            while (reminderIndex < reminderThresholds.Length && percent >= reminderThresholds[reminderIndex])
            {
                reminderIndex++;
            }
            reminderInitialized = true;
            return;
        }
        int crossed = -1;
        while (reminderIndex < reminderThresholds.Length && percent >= reminderThresholds[reminderIndex])
        {
            crossed = reminderIndex;
            reminderIndex++;
        }
        if (crossed >= 0)
        {
            showmessgae(reminderMessageVariants[UnityEngine.Random.Range(0, reminderMessageVariants.Length)][crossed], reminderDisplayTime, true);
        }
    }

    // RVA 0x22F4B90
    public void tween_bouncescale(GameObject what, float scale)
    {
        Transform tmptrns = what.transform;
        Vector3 scaled = Vector3.one * scale;
        Action<ITween<Vector3>> prog = delegate(ITween<Vector3> t) { tmptrns.localScale = t.CurrentValue; };
        GameObjectTweenExtensions.Tween(what, "Move " + what.name, tmptrns.localScale, scaled, 0.6f, TweenScaleFunctions.QuadraticEaseOut, prog, null).ContinueWith(new Vector3Tween().Setup(scaled, Vector3.one, 0.6f, TweenScaleFunctions.CubicEaseOut, prog, delegate(ITween<Vector3> t) { }));
    }

    // RVA 0x22F89A8
    public void tween_bouncescale_active(GameObject what, float scale, float timeadd, [Optional] float timeend)
    {
        Transform tmptrns = what.transform;
        Vector3 scaled = Vector3.one * scale;
        Action<ITween<Vector3>> prog = delegate(ITween<Vector3> t) { tmptrns.localScale = t.CurrentValue; };
        GameObjectTweenExtensions.Tween(what, "Move " + what.name, tmptrns.localScale, scaled, timeadd + 0.025f, TweenScaleFunctions.CubicEaseIn, prog, null).ContinueWith(new Vector3Tween().Setup(scaled, Vector3.one, timeend, TweenScaleFunctions.QuinticEaseIn, prog, delegate(ITween<Vector3> t) { }));
    }

    // RVA 0x22F8D18
    public void tween_moveto(GameObject what, Vector3 endPos, float time)
    {
        Transform tmptrns = what.transform;
        GameObjectTweenExtensions.Tween(what, "Move " + what.name, tmptrns.position, endPos, time, TweenScaleFunctions.CubicEaseIn, delegate(ITween<Vector3> t) { tmptrns.position = t.CurrentValue; }, null);
    }

    // RVA 0x22F4FA8
    public void tween_moveto_local(GameObject what, Vector3 endPos, float time)
    {
        Transform tmptrns = what.transform;
        GameObjectTweenExtensions.Tween(what, "Move " + what.name, tmptrns.localPosition, endPos, time, TweenScaleFunctions.CubicEaseIn, delegate(ITween<Vector3> t) { tmptrns.localPosition = t.CurrentValue; }, null);
    }

    // RVA 0x22F62C4
    public void tween_rotate_to_local(GameObject what, Vector3 endPos, Quaternion angle, float time)
    {
        Transform tmptrns = what.transform;
        GameObjectTweenExtensions.Tween(what, "Move " + what.name, tmptrns.localRotation, angle, time, TweenScaleFunctions.CubicEaseIn, delegate(ITween<Quaternion> t) { tmptrns.localRotation = t.CurrentValue; }, null).ContinueWith(new Vector3Tween().Setup(tmptrns.position, endPos, time, TweenScaleFunctions.CubicEaseIn, delegate(ITween<Vector3> t) { tmptrns.position = t.CurrentValue; }, null));
    }

    // RVA 0x22F8F84
    private Func<float, float> GetEasing(MagicEasingType type)
    {
        // ? original is a switch on MagicEasingType; written as an if-chain because the DummyDll stubs the enum
        //   as a class with null consts (a switch collapses to duplicate null cases). Resolves against the real enum.
        if (type == MagicEasingType.Linear)
        {
            return TweenScaleFunctions.Linear;
        }
        if (type == MagicEasingType.SineEaseIn)
        {
            return TweenScaleFunctions.SineEaseIn;
        }
        if (type == MagicEasingType.SineEaseOut)
        {
            return TweenScaleFunctions.SineEaseOut;
        }
        if (type == MagicEasingType.QuadraticEaseIn)
        {
            return TweenScaleFunctions.QuadraticEaseIn;
        }
        if (type == MagicEasingType.QuadraticEaseOut)
        {
            return TweenScaleFunctions.QuadraticEaseOut;
        }
        if (type == MagicEasingType.QuadraticEaseInOut)
        {
            return TweenScaleFunctions.QuadraticEaseInOut;
        }
        if (type == MagicEasingType.CubicEaseIn)
        {
            return TweenScaleFunctions.CubicEaseIn;
        }
        if (type == MagicEasingType.CubicEaseOut)
        {
            return TweenScaleFunctions.CubicEaseOut;
        }
        if (type == MagicEasingType.CubicEaseInOut)
        {
            return TweenScaleFunctions.CubicEaseInOut;
        }
        if (type == MagicEasingType.QuarticEaseIn)
        {
            return TweenScaleFunctions.QuarticEaseIn;
        }
        if (type == MagicEasingType.QuarticEaseOut)
        {
            return TweenScaleFunctions.QuarticEaseOut;
        }
        if (type == MagicEasingType.QuarticEaseInOut)
        {
            return TweenScaleFunctions.QuarticEaseInOut;
        }
        if (type == MagicEasingType.QuinticEaseIn)
        {
            return TweenScaleFunctions.QuinticEaseIn;
        }
        if (type == MagicEasingType.QuinticEaseOut)
        {
            return TweenScaleFunctions.QuinticEaseOut;
        }
        if (type == MagicEasingType.QuinticEaseInOut)
        {
            return TweenScaleFunctions.QuinticEaseInOut;
        }
        return TweenScaleFunctions.SineEaseInOut;
    }

    // RVA 0x22F916C
    private void StartMagicRotation(Quaternion startangle, Action<ITween<Quaternion>> onFinish)
    {
        Func<float, float> scaleFunc = GetEasing(magicAnim.easing);
        float duration = magicAnim.stepDuration;
        // ? q1/q2 are the swing rotations (FromEulerRad(0, +/-swingAngleDeg, 0)); the per-step quaternion products were inlined/garbled.
        Quaternion q1 = Quaternion.Euler(0f, magicAnim.swingAngleDeg, 0f);
        Quaternion q2 = Quaternion.Euler(0f, 0f - magicAnim.swingAngleDeg, 0f);
        Action<ITween<Quaternion>> progress = delegate(ITween<Quaternion> t) { active_model.transform.localRotation = t.CurrentValue; };
        if (active_model != null)
        {
            string key = "Rotate " + active_model.name;
            Quaternion swingPos = startangle * q1;
            Quaternion swingNeg = startangle * q2;
            GameObjectTweenExtensions.Tween(active_model, key, startangle, startangle, magicAnim.pauseBefore, TweenScaleFunctions.Linear, progress, null).ContinueWith(new QuaternionTween().Setup(startangle, swingPos, duration, scaleFunc, progress, progress)).ContinueWith(new QuaternionTween().Setup(swingPos, swingNeg, duration, scaleFunc, progress, progress)).ContinueWith(new QuaternionTween().Setup(swingNeg, startangle, duration, scaleFunc, progress, onFinish));
        }
    }

    // RVA 0x22F95EC (iterator body is <ShowScreenRate>d__283.MoveNext, RVA 0x2318164)
    private IEnumerator ShowScreenRate()
    {
        yield return new WaitForSeconds(0.1f);
        screen3d_paint_tools.SetActive(false);
        screen_rate.SetActive(true);
        star_controller sc = screen_rate.GetComponentInChildren<star_controller>();
        if (sc != null)
        {
            sc.LoadAndDisplaySavedRating();
        }
        if (AnalyticsManager.Instance != null && !string.IsNullOrEmpty(_analyticsActiveModelName))
        {
            AnalyticsManager.Instance.LogModelComplete(_analyticsActiveModelName, (int)(Time.realtimeSinceStartup - _analyticsModelStartTime));
            _analyticsActiveModelName = "";
        }
        if (RateUsManager.Instance != null)
        {
            RateUsManager.Instance.TryShowAfterMagic();
        }
        if (FreeModelsOfferManager.Instance != null)
        {
            FreeModelsOfferManager.Instance.TryShowAfterCompletion();
        }
        yield return null;
    }

    // RVA 0x22F9660
    public void animate_model_simple()
    {
        if (Time.time < dontanimate)
        {
            return;
        }
        if (active_model == null)
        {
            return;
        }
        screen3d.SetActive(false);
        tween_bouncescale(magickButton, 1.2f);
        buttonbounced = Time.time + 10f;
        p_model_info pmi = ((active_model != null) ? active_model.GetComponent<p_model_info>() : null);
        Vector3 pivot;
        if (pmi != null && pmi.cameraSettings.useCustom)
        {
            pivot = pmi.cameraSettings.pivot;
            finalrotX = pmi.cameraSettings.rotX;
            finalrotY = pmi.cameraSettings.rotY;
            zoffset = pmi.cameraSettings.zOffset;
        }
        else
        {
            pivot = defaultResetPosition;
            finalrotY = defaultResetRotation.y;
            finalrotX = defaultResetRotation.x;
            zoffset = maxzo + 2f;
        }
        tween_moveto_local(base.gameObject, new Vector3(0f, 0f, zoffset), 0.5f);
        // ? pitch clamped to +/-50 deg (anglelimit) and yaw wrapped via SIMD in the original.
        tween_rotate_to_local(base.transform.parent.gameObject, pivot, Quaternion.Euler(Mathf.Clamp(finalrotX, -50f, 50f), finalrotY, 0f), 0.5f);
        move_little = pivot;
        dontanimate = Time.time + magicAnim.pauseBefore + magicAnim.stepDuration * 4f + 0.1f;
        if (active_model.GetComponentInChildren<Animator>() != null)
        {
            active_model.GetComponentInChildren<Animator>().enabled = true;
            active_model.GetComponentInChildren<Animator>().Play("win");
            StartMagicRotation(active_model.transform.localRotation, delegate(ITween<Quaternion> t)
            {
                dontanimate = 0f;
                Debug.Log("This is magick too!");
                HapticService.PlaySuccess();
                if (active_model_fullname == "")
                {
                    savescene(false);
                }
                savescene(true);
                StartCoroutine(ShowScreenRate());
            });
        }
        else
        {
            Transform[] prts = active_model.GetComponentsInChildren<Transform>();
            for (int i = 0; i < prts.Length; i++)
            {
                if (prts[i].GetComponent<Renderer>() == null || prts[i].GetComponent<background_colored>() != null)
                {
                    continue;
                }
                Transform part = prts[i];
                Vector3 upOff;
                if (part.GetComponent<Collider>() != null)
                {
                    Vector3 sz = part.GetComponent<Collider>().bounds.extents * 2f;
                    float amt = Mathf.Min(Mathf.Sqrt(sz.x * sz.x + sz.y * sz.y + sz.z * sz.z) * 0.1f, 0.2f);
                    upOff = Vector3.up * (0.5f - amt);
                }
                else
                {
                    upOff = Vector3.up * 0.2f;
                }
                part.localPosition += part.parent.InverseTransformVector(upOff);
                // ? the original then builds a per-part scale/position/bounce tween chain (DisplayClass285_0 b__2/b__3/b__4) that did not decompile cleanly.
            }
            StartMagicRotation(active_model.transform.localRotation, delegate(ITween<Quaternion> t)
            {
                dontanimate = 0f;
                Debug.Log("This is magick!");
                HapticService.PlaySuccess();
                if (active_model_fullname == "")
                {
                    savescene(false);
                }
                savescene(true);
                StartCoroutine(ShowScreenRate());
            });
        }
    }

    // RVA 0x22FA538
    private void chec_where_to_rotate()
    {
        // empty in this build
    }

    // RVA 0x22FA53C
    private void reapply_center()
    {
        if (Time.time < lastcenterapply)
        {
            return;
        }
        lastcenterapply = Time.time + 0.3f;
        Physics.queriesHitBackfaces = false;
        Camera cam = GetComponent<Camera>();
        int w = Screen.width;
        int h = Screen.height;
        Ray ray = cam.ScreenPointToRay(new Vector3((float)w / 2f, (float)h / 2f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            return;
        }
        if (hit.collider.GetComponent<background_colored>() != null)
        {
            return;
        }
        if (Vector3.Distance(move_little, hit.point) <= 0.5f)
        {
            move_little = clamp_move_little(move_little, zoffset);
            Debug.DrawRay(move_little, hit.normal);
            return;
        }
        // ? recenter the pivot onto the hit point: project onto the parent's forward axis to adjust zoffset and
        //   shift the pivot. The exact camera/pivot reposition was heavily register-garbled in the decompile.
        Vector3 fwd = base.transform.parent.rotation * Vector3.forward;
        float proj = Vector3.Dot(fwd, hit.point - base.transform.parent.position);
        float newZoffset = Mathf.Clamp(zoffset + proj, minzo, maxzo);
        float dz = newZoffset - zoffset;
        zoffset = newZoffset;
        base.transform.parent.position -= fwd * dz;
        move_little = base.transform.parent.localPosition;
        move_little = clamp_move_little(move_little, zoffset);
    }

    // RVA 0x22FAA04
    private void DrawBounds(Bounds b, Color gcol, [Optional] float delay)
    {
        float minX = b.center.x - b.extents.x;
        float maxX = b.center.x + b.extents.x;
        float minY = b.center.y - b.extents.y;
        float maxY = b.center.y + b.extents.y;
        float minZ = b.center.z - b.extents.z;
        float maxZ = b.center.z + b.extents.z;
        Debug.DrawLine(new Vector3(minX, minY, minZ), new Vector3(maxX, minY, minZ), gcol, delay);
        Debug.DrawLine(new Vector3(maxX, minY, minZ), new Vector3(maxX, minY, maxZ), gcol, delay);
        Debug.DrawLine(new Vector3(maxX, minY, maxZ), new Vector3(minX, minY, maxZ), gcol, delay);
        Debug.DrawLine(new Vector3(minX, minY, maxZ), new Vector3(minX, minY, minZ), gcol, delay);
        Debug.DrawLine(new Vector3(minX, maxY, minZ), new Vector3(maxX, maxY, minZ), gcol, delay);
        Debug.DrawLine(new Vector3(maxX, maxY, minZ), new Vector3(maxX, maxY, maxZ), gcol, delay);
        Debug.DrawLine(new Vector3(maxX, maxY, maxZ), new Vector3(minX, maxY, maxZ), gcol, delay);
        Debug.DrawLine(new Vector3(minX, maxY, maxZ), new Vector3(minX, maxY, minZ), gcol, delay);
        Debug.DrawLine(new Vector3(minX, minY, minZ), new Vector3(minX, maxY, minZ), gcol, delay);
        Debug.DrawLine(new Vector3(maxX, minY, minZ), new Vector3(maxX, maxY, minZ), gcol, delay);
        Debug.DrawLine(new Vector3(maxX, minY, maxZ), new Vector3(maxX, maxY, maxZ), gcol, delay);
        Debug.DrawLine(new Vector3(minX, minY, maxZ), new Vector3(minX, maxY, maxZ), gcol, delay);
    }

    // RVA 0x22FAD28
    public void set_active_surface(int what)
    {
        active_surface = what;
        if (active_model == null)
        {
            return;
        }
        parameter_lerper[] lerpers = active_model.GetComponentsInChildren<parameter_lerper>();
        for (int i = 0; i < lerpers.Length; i++)
        {
            if (lerpers[i].GetComponent<Collider>() != null && lerpers[i].GetComponent<material_default_set>() == null)
            {
                lerpers[i].GetComponent<Renderer>().material.SetTexture("_tsurface", surfaces[what].texture);
            }
        }
    }

    // RVA 0x22F2C00
    private void hide_near_renderer()
    {
        if (Time.time < last_hide_near_renderer)
        {
            return;
        }
        last_hide_near_renderer = Time.time + 0.28f;
        Vector3 camPos = base.transform.position;
        Vector3 fwd = base.transform.forward;
        float mag = Mathf.Sqrt(fwd.x * fwd.x + fwd.y * fwd.y + fwd.z * fwd.z);
        Vector3 ndir = ((mag > 1E-05f) ? (fwd / mag) : Vector3.zero);
        float dist = Mathf.Min(Vector3.Distance(base.transform.parent.position, base.transform.position) * 0.75f, clearviewdst);
        Debug.DrawRay(camPos, ndir * dist);
        Physics.queriesHitBackfaces = false;
        RaycastHit[] hits = Physics.RaycastAll(new Ray(camPos, ndir), dist);
        if (hits.Length == 0)
        {
            badview = 0f;
            return;
        }
        resdst = 0f;
        for (int i = 0; i < hits.Length; i++)
        {
            Bounds b = hits[i].collider.bounds;
            Camera cam = GetComponent<Camera>();
            Vector3 vpMin = cam.WorldToViewportPoint(b.center - b.extents);
            Vector3 vpMax = cam.WorldToViewportPoint(b.center + b.extents);
            // ? "on-screen size" of the collider, used to decide whether it blocks the view.
            if (Vector3.Distance(vpMin, vpMax) <= 2f)
            {
                DrawBounds(hits[i].collider.bounds, Color.gray, 0f);
            }
            else
            {
                // ? blocking collider: nudge the pivot back along the view forward and record the hit distance.
                base.transform.parent.position -= base.transform.forward * Time.deltaTime;
                resdst = Mathf.Max(resdst, hits[i].distance);
                DrawBounds(hits[i].collider.bounds, new Color(1f, 0f, 0f, 1f), 0f);
            }
        }
        badview += Time.deltaTime;
    }

    // RVA 0x22EDD70
    private void UpdateTouch()
    {
        if (Time.time < dontanimate || Time.time < helpdone)
        {
            return;
        }
        scrDivide = camspeedmultipler * (1170f / (float)Screen.width);
        screenaspect = (float)Screen.height / (float)Screen.width;
        if (touchcount_all <= 0)
        {
            return;
        }
        // original indexes Touchscreen.current.touches[0]/[1]; iterated into a list (DummyDll ReadOnlyArray stub has no indexer).
        List<TouchControl> tch = new List<TouchControl>();
        foreach (TouchControl c in Touchscreen.current.touches)
        {
            tch.Add(c);
        }
        touchA.SetActive(true);
        touchA.transform.position = tch[0].position.value;
        blockTouch = false;
        if (blockingtrns != null)
        {
            for (int i = 0; i < blockingtrns.Length; i++)
            {
                if (!(blockingtrns[i] != null) || !blockingtrns[i].gameObject.activeInHierarchy)
                {
                    continue;
                }
                Vector3[] corners = new Vector3[4];
                blockingtrns[i].GetWorldCorners(corners);
                // ? touch-inside-rect test (corners[0] = bottom-left, corners[2] = top-right).
                Vector2 tp0 = tch[0].position.value;
                if (tp0.y < corners[2].y && tp0.y > corners[0].y && tp0.x < corners[2].x && tp0.x > corners[0].x)
                {
                    blockTouch = true;
                }
                if (touchcount_all > 1)
                {
                    Vector2 tp1 = tch[1].position.value;
                    if (tp1.y < corners[2].y && tp1.y > corners[0].y && tp1.x < corners[2].x && tp1.x > corners[0].x)
                    {
                        blockTouch = true;
                    }
                }
            }
            if (blockTouch)
            {
                return;
            }
        }
        if (!catch_start_touch)
        {
            if (!wetouch_last)
            {
                catch_start_touch = wetouch;
                if (wetouch)
                {
                    started = true;
                    t0_pos_start = tch[0].position.value;
                    t0_pos_last = tch[0].position.value;
                    t0_pos_now = tch[0].position.value;
                    t0_pos_delta = Vector2.zero; // ? set from the touch delta control in the original
                    moved = false;
                    zoomed_2finger = false;
                    stylus_over_gate_frames = 0;
                    drag_gate_passed = false;
                    t0_starttime = Time.time + 0.25f;
                }
            }
            else
            {
                catch_start_touch = false;
            }
        }
        if (!catch_end_touch)
        {
            catch_end_touch = !touches[0];
        }
        if (!catch_move_touch)
        {
            catch_move_touch = drag_threshold / scrDivide < (tch[0].position.value - t0_pos_start).magnitude;
        }
        if (touchcount_all < 2)
        {
            zoomed_2finger = false;
            two_finger_start_captured = false;
            return;
        }
        if (!two_finger_start_captured)
        {
            t0_pos_start_2finger = tch[0].position.value;
            t1_pos_start_2finger = tch[1].position.value;
            two_finger_start_captured = true;
        }
        if (!catch_start_touch2)
        {
            catch_start_touch2 = tch[1].phase.value == UnityEngine.InputSystem.TouchPhase.Began;
        }
        if (!catch_end_touch2)
        {
            catch_end_touch2 = tch[1].phase.value == UnityEngine.InputSystem.TouchPhase.Ended;
        }
        if (catch_move_touch2)
        {
            return;
        }
        float d0 = (tch[0].position.value - t0_pos_start_2finger).magnitude;
        float d1 = (tch[1].position.value - t1_pos_start_2finger).magnitude;
        catch_move_touch2 = drag_threshold / scrDivide < d0 + d1;
    }

    // RVA 0x22FAF4C
    private Quaternion pinch_pivot_rotation()
    {
        // ? euler wrapped and pitch clamped to +/-50 deg (anglelimit) via SIMD in the original.
        return Quaternion.Euler(Mathf.Clamp(finalrotX, -50f, 50f), finalrotY, 0f);
    }

    // RVA 0x22FAFD0
    private Vector3 pinch_camera_position()
    {
        return pinch_pivot_rotation() * new Vector3(0f, 0f, zoffset);
    }

    // RVA 0x22FB020
    private Vector3 pinch_ray_direction(Vector2 screenPos)
    {
        Camera cam = GetComponent<Camera>();
        Ray ray = cam.ScreenPointToRay(new Vector3(screenPos.x, screenPos.y, 0f));
        cam.transform.InverseTransformDirection(ray.direction);
        // ? rotate the ray direction into the pivot frame; exact composition (raw vs InverseTransformDirection) was garbled.
        return pinch_pivot_rotation() * Quaternion.Euler(0f, -180f, 0f) * ray.direction;
    }

    // RVA 0x22FB1B0
    private void capture_pinch_anchor(Vector2 midNow)
    {
        // ? pinch-to-point anchor capture; the camera/forward frame and the plane fallback were register-garbled.
        Vector3 camPos = pinch_camera_position();
        Vector3 rayDir = pinch_ray_direction(midNow);
        Vector3 forward = pinch_pivot_rotation() * Quaternion.Euler(0f, -180f, 0f) * Vector3.forward;
        Physics.queriesHitBackfaces = false;
        pinchAnchorScreen = midNow;
        float m = Mathf.Sqrt(rayDir.x * rayDir.x + rayDir.y * rayDir.y + rayDir.z * rayDir.z);
        Vector3 ndir = ((m > 1E-05f) ? (rayDir / m) : Vector3.zero);
        bool valid = true;
        if (Physics.Raycast(new Ray(camPos, ndir), out RaycastHit hit, 100f) && hit.collider.GetComponent<background_colored>() == null)
        {
            pinchAnchor = hit.point;
        }
        else
        {
            float denom = Vector3.Dot(forward, rayDir);
            if (Mathf.Abs(denom) < 0.0001f)
            {
                valid = false;
            }
            else
            {
                float t = Vector3.Dot(forward, move_little - camPos) / denom;
                pinchAnchor = camPos + rayDir * t;
            }
        }
        pinchAnchorValid = valid;
    }

    // RVA 0x22FB530
    private void apply_pinch_anchor()
    {
        if (!pinchAnchorValid)
        {
            return;
        }
        // ? keep the anchor under the same screen point while zooming; forward frame register-garbled.
        Vector3 camPos = pinch_camera_position();
        Vector3 rayDir = pinch_ray_direction(pinchAnchorScreen);
        Vector3 forward = pinch_pivot_rotation() * Quaternion.Euler(0f, -180f, 0f) * Vector3.forward;
        float denom = Vector3.Dot(forward, rayDir);
        if (Mathf.Abs(denom) >= 0.0001f)
        {
            float proj = Vector3.Dot(forward, pinchAnchor - camPos);
            if (proj > 0.01f)
            {
                float t = proj / denom;
                move_little += pinchAnchor - (camPos + rayDir * t);
            }
        }
    }

    // RVA 0x22FB734
    private void settle_pivot_depth_to_anchor()
    {
        if (!pinchAnchorValid)
        {
            return;
        }
        pinchAnchorValid = false;
        // ? snap the pivot depth to the anchor; forward frame register-garbled.
        Vector3 camPos = pinch_camera_position();
        Vector3 forward = pinch_pivot_rotation() * Quaternion.Euler(0f, -180f, 0f) * Vector3.forward;
        float depth = Vector3.Dot(forward, pinchAnchor - camPos);
        if (depth >= minzo && depth <= maxzo)
        {
            Vector3 newPivot = camPos + forward * depth;
            Vector3 clamped = clamp_move_little(newPivot, depth);
            if ((clamped - newPivot).sqrMagnitude <= 0.0001f)
            {
                move_little = newPivot;
                zoffset = depth;
            }
        }
    }

    // RVA 0x22FA9FC
    private Vector3 clamp_move_little(Vector3 v)
    {
        return clamp_move_little(v, zoffset);
    }

    // RVA 0x22FB92C
    private Vector3 clamp_move_little(Vector3 v, float at_zoffset)
    {
        Vector2 lim = new Vector2(move_limit.x, move_limit.y);
        if (zoom_to_pinch_point)
        {
            float z01 = 0f;
            if (minzo != maxzo)
            {
                z01 = Mathf.Clamp01((at_zoffset - minzo) / (maxzo - minzo));
            }
            float mul = pinch_anchor_limit_mul + (1f - pinch_anchor_limit_mul) * z01;
            lim *= mul;
        }
        v.x = Mathf.Clamp(v.x, 0f - lim.x, lim.x);
        v.y = Mathf.Clamp(v.y, 0f - lim.y, lim.y);
        return v;
    }

    // RVA 0x22FB9D4
    private float zoom_scale()
    {
        float dpi = Screen.dpi;
        if (dpi < 100f)
        {
            return scrDivide;
        }
        float dpiScale = zoom_dpi_reference / dpi * camspeedmultipler;
        return dpiScale + (scrDivide - dpiScale) * Mathf.Clamp01(zoom_screen_blend);
    }

    // RVA 0x22FBA40
    private void pan_zoom_act(float difference, float currentMagnitude, Vector2 midpointDelta, Vector2 midNow)
    {
        if (twoFingerMode == TwoFingerMode.Rotate)
        {
            settle_pivot_depth_to_anchor();
            if (rotate_pan)
            {
                float depth = maxzo;
                Physics.queriesHitBackfaces = false;
                Camera cam = GetComponent<Camera>();
                Ray ray = cam.ScreenPointToRay(new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f, 0f));
                if (Physics.Raycast(ray, out RaycastHit hit, 10f))
                {
                    depth = hit.distance;
                }
                // ? two-finger pan: move the pivot along the camera right/up by the midpoint delta, scaled by depth,
                //   scrDivide, deltaTime, camspeedmultipler_pan and a near/far speed ramp (register-garbled).
                float ramp = minimalpanspeedmul + (0.1f - minimalpanspeedmul) * Mathf.Clamp01((depth - minzo) / (maxzo - minzo));
                float k = depth * scrDivide * Time.deltaTime * camspeedmultipler_pan * ramp;
                move_little -= base.transform.right * (midpointDelta.x * k) + base.transform.up * (midpointDelta.y * k);
                reapply_center();
            }
            else
            {
                finalrotX += midpointDelta.y * camspeedreal * scrDivide;
                finalrotY += midpointDelta.x * camspeedreal * scrDivide;
            }
        }
        else if (twoFingerMode == TwoFingerMode.Zoom)
        {
            if (!zoom_to_pinch_point)
            {
                if (difference < 0f - panzoom_diff * scrDivide)
                {
                    reapply_center();
                }
            }
            else if (!pinchAnchorValid)
            {
                capture_pinch_anchor(midNow);
            }
            if (difference > 0f)
            {
                float tabletMul = (feel_tablet.wearetablet ? 2f : 1f);
                difference -= panzoom_diff * scrDivide * tabletMul;
            }
            else if (difference < 0f)
            {
                difference += panzoom_diff * scrDivide;
            }
            zoomed_2finger = true;
            zoffset = Mathf.Clamp(zoffset + difference * camspeedmultipler_zoom * zoom_scale() * Time.deltaTime * 0.3f, minzo, maxzo);
            if (zoffset <= minzo || zoffset >= maxzo)
            {
                pinchEMA *= 0.5f;
            }
            if (zoom_to_pinch_point)
            {
                apply_pinch_anchor();
            }
        }
        move_little = clamp_move_little(move_little, zoffset);
    }

    // RVA 0x22FBEA8
    private void rotate_act()
    {
        finalrotX += t0_pos_delta.y * camspeedreal * scrDivide;
        finalrotY += t0_pos_delta.x * camspeedreal * scrDivide;
    }

    // RVA 0x22FBED4
    private void move_and_pan_act()
    {
        Camera cam = GetComponent<Camera>();
        Ray rayNow = cam.ScreenPointToRay(new Vector3(t0_pos_now.x, t0_pos_now.y, 0f));
        Ray rayLast = cam.ScreenPointToRay(new Vector3(t0_pos_last.x, t0_pos_last.y, 0f));
        // ? project both finger rays to the camera depth and pan the pivot by the world-space delta; the
        //   projection parameter and a dead debug-string loop ("*" x up to |delta|*10) were register-garbled/omitted.
        float depth = base.transform.localPosition.z;
        Vector3 delta = rayLast.origin + rayLast.direction * depth - (rayNow.origin + rayNow.direction * depth);
        move_little += delta;
        move_little = clamp_move_little(move_little, zoffset);
        base.transform.parent.localPosition = Vector3.Lerp(base.transform.parent.localPosition, move_little, Mathf.Clamp01(Time.deltaTime * 10f));
        reapply_center();
    }

    // RVA 0x22FC1FC
    private bool stylus_is_pressing()
    {
        Pen pen = Pen.current;
        if (pen != null)
        {
            // ? the decompile read the button via a garbled base field; the stylus tip/press button.
            return pen.press.isPressed;
        }
        return false;
    }

    // RVA 0x22FC25C
    private bool touch_A_is_moving()
    {
        return catch_move_touch;
    }

    // RVA 0x22EF064
    private void FixedUpdateTouch()
    {
        if (Time.time < dontanimate || Time.time < helpdone)
        {
            if (touchcount_all < 1 || loggedBusyTouch)
            {
                return;
            }
            loggedBusyTouch = true;
            Debug.Log(string.Format("[Tap] ignored while busy: dontanimate={0:F2} helpdone={1:F2}", dontanimate - Time.time, helpdone - Time.time));
            return;
        }
        loggedBusyTouch = false;
        scrDivide = camspeedmultipler * (1170f / (float)Screen.width);
        screenaspect = (float)Screen.height / (float)Screen.width;
        // original indexes Touchscreen.current.touches[0]/[1]; iterated into a list (DummyDll ReadOnlyArray stub has no indexer).
        List<TouchControl> tch = new List<TouchControl>();
        foreach (TouchControl c in Touchscreen.current.touches)
        {
            tch.Add(c);
        }
        if (touchcount_all >= 1)
        {
            touchA.SetActive(true);
            touchA.transform.position = tch[0].position.value;
            blockTouch = false;
            if (blockingtrns != null)
            {
                // ? per-rect touch-inside-corner test (corners[0]=bottom-left, corners[2]=top-right); sets blockTouch.
                for (int i = 0; i < blockingtrns.Length; i++)
                {
                    if (!(blockingtrns[i] != null) || !blockingtrns[i].gameObject.activeInHierarchy)
                    {
                        continue;
                    }
                    Vector3[] corners = new Vector3[4];
                    blockingtrns[i].GetWorldCorners(corners);
                    Vector2 tp0 = tch[0].position.value;
                    if (tp0.y < corners[2].y && tp0.y > corners[0].y && tp0.x < corners[2].x && tp0.x > corners[0].x)
                    {
                        blockTouch = true;
                    }
                    if (touchcount_all > 1)
                    {
                        Vector2 tp1 = tch[1].position.value;
                        if (tp1.y < corners[2].y && tp1.y > corners[0].y && tp1.x < corners[2].x && tp1.x > corners[0].x)
                        {
                            blockTouch = true;
                        }
                    }
                }
            }
        }
        camspeedreal = camspeed * Time.deltaTime;
        t0_pos_now = tch[0].position.value;
        t0_pos_delta = new Vector2(t0_pos_now.x - t0_pos_last.x, t0_pos_now.y - t0_pos_last.y);
        float dragThreshold = drag_threshold / scrDivide;
        if (stylus_is_pressing())
        {
            dragThreshold *= drag_threshold_stylus_mul;
        }
        if (!drag_gate_passed && (t0_pos_now - t0_pos_start).magnitude <= dragThreshold)
        {
            stylus_over_gate_frames = 0;
            t0_pos_last = t0_pos_now;
        }
        else
        {
            bool skip = false;
            if (!rotated && stylus_is_pressing() && stylus_over_gate_frames++ < 1)
            {
                skip = true;
            }
            else
            {
                drag_gate_passed = true;
                if (!started)
                {
                    skip = true;
                }
            }
            if (skip)
            {
                t0_pos_last = t0_pos_now;
            }
            else
            {
                if (touchcount_all == 1 && !nowpan && panmade < Time.time)
                {
                    if (!rotate_pan)
                    {
                        move_and_pan_act();
                    }
                    else
                    {
                        finalrotX += t0_pos_delta.y * camspeedreal * scrDivide;
                        finalrotY += t0_pos_delta.x * camspeedreal * scrDivide;
                    }
                    rotated = true;
                }
                t0_pos_last = t0_pos_now;
                if ((t0_pos_now - t0_pos_start).magnitude > drag_threshold * scrDivide)
                {
                    moved = true;
                }
            }
        }
        if (catch_end_touch && !blockTouch && started)
        {
            panstart = 0f;
            nowpan = false;
            started = false;
            t0_pos_end = tch[0].position.value;
            if (moved || rotated || t0_starttime <= Time.time || Time.time <= touches_more)
            {
                Debug.Log(string.Format("[Tap] not painted: moved={0} rotated={1} tapWindowLeft={2:F2} multiTouchBlockLeft={3:F2} touches={4}", moved, rotated, t0_starttime - Time.time, touches_more - Time.time, touchcount_all));
            }
        }
        if (!scene_container.me.use1fingercontrol)
        {
            if (catch_end_touch && !blockTouch && started && !rotated && !moved && touchcount_all == 1)
            {
                // ? tap -> set up a deferred paint ray (applied by tapcontrol_paint in Update).
                waspaintpointRay = GetComponent<Camera>().ScreenPointToRay(new Vector3(t0_pos_start.x, t0_pos_start.y, 0f));
                needtopaintsmth = Time.time;
                Debug.Log(string.Format("Paint {0}", Time.time));
            }
            if (touchcount_all == 1 && !rotated && !blockTouch)
            {
                if (!catch_move_touch)
                {
                    panstart += Time.deltaTime;
                    if (panstart > panstart_thres)
                    {
                        nowpan = true;
                        if (replace_pan_with_coloring && !rotated && !moved && lastpanpaint < Time.time)
                        {
                            // ? paint along the current touch ray; collect painted colliders.
                            waspaintpointRay = GetComponent<Camera>().ScreenPointToRay(new Vector3(tch[0].position.value.x, tch[0].position.value.y, 0f));
                            Physics.queriesHitBackfaces = false;
                            lastpaintedcollider = new List<Collider>();
                            if (Physics.Raycast(waspaintpointRay, out RaycastHit h1, 100f) && h1.collider != null && h1.collider.GetComponent<background_colored>() == null)
                            {
                                paintnow(h1);
                                lastpaintedcollider.Add(h1.collider);
                            }
                            lastpanpaint = Time.time + 0.3f;
                        }
                    }
                }
                else if (nowpan)
                {
                    if (!replace_pan_with_coloring)
                    {
                        if (!rotate_pan)
                        {
                            finalrotX += t0_pos_delta.y * camspeedreal * scrDivide;
                            finalrotY += t0_pos_delta.x * camspeedreal * scrDivide;
                        }
                        else
                        {
                            move_and_pan_act();
                        }
                    }
                    else
                    {
                        if (lastpanpaint < Time.time)
                        {
                            waspaintpointRay = GetComponent<Camera>().ScreenPointToRay(new Vector3(tch[0].position.value.x, tch[0].position.value.y, 0f));
                            Physics.queriesHitBackfaces = false;
                            if (Physics.Raycast(waspaintpointRay, out RaycastHit h2, 100f) && !lastpaintedcollider.Contains(h2.collider) && h2.collider != null && h2.collider.GetComponent<background_colored>() == null)
                            {
                                paintnow(h2);
                                lastpaintedcollider.Add(h2.collider);
                            }
                            lastpanpaint = Time.time + 0.03f;
                        }
                        panmade = Time.time + 0.03f;
                    }
                }
            }
        }
        else if (!rotated && !moved && touchcount_all == 1 && !started)
        {
            // ? one-finger-control mode: immediate tap paint.
            waspaintpointRay = GetComponent<Camera>().ScreenPointToRay(new Vector3(t0_pos_start.x, t0_pos_start.y, 0f));
            needtopaintsmth = Time.time;
            tapcontrol_paint(true);
        }
        // ? finalrotX wrapped and clamped to +/-50 deg (anglelimit) via SIMD.
        finalrotX = Mathf.Clamp(finalrotX, -50f, 50f);
        base.transform.parent.rotation = Quaternion.Lerp(base.transform.parent.rotation, Quaternion.Euler(finalrotX, finalrotY, 0f), Time.deltaTime * 10f);
        if (touchcount_all < 2)
        {
            zoomed_2finger = false;
            twoFingerMode = TwoFingerMode.Undecided;
            pinchEMA = 0f;
            rotateEMA = 0f;
            settle_pivot_depth_to_anchor();
            if (touchcount_all < 2)
            {
                goto reset;
            }
        }
        if (blockTouch || !started)
        {
            goto reset;
        }
        touchB.SetActive(true);
        touchB.transform.position = tch[1].position.value;
        panmade = Time.time + 0.03f;
        touches_more = Time.time + 0.1f;
        if (catch_start_touch2 || !two_finger_ready)
        {
            two_finger_ready = true;
            gotpointtozoom = false;
            touches_more_start = Time.time + 0.05f;
            touchZeroPrevPos = tch[0].position.value;
            touchOnePrevPos = tch[1].position.value;
            twoFingerMode = TwoFingerMode.Undecided;
            pinchEMA = 0f;
            rotateEMA = 0f;
            pinchAnchorValid = false;
            twoFingerStartMag = Mathf.Max((tch[0].position.value - tch[1].position.value).magnitude, 1f);
        }
        float prevMag = (touchZeroPrevPos - touchOnePrevPos).magnitude;
        float curMag = (tch[0].position.value - tch[1].position.value).magnitude;
        Vector2 mid = new Vector2((tch[0].position.value.x + tch[1].position.value.x) * 0.5f, (tch[0].position.value.y + tch[1].position.value.y) * 0.5f);
        Vector2 midDelta = new Vector2(mid.x - (touchZeroPrevPos.x + touchOnePrevPos.x) * 0.5f, mid.y - (touchZeroPrevPos.y + touchOnePrevPos.y) * 0.5f);
        touchZeroPrevPos = tch[0].position.value;
        touchOnePrevPos = tch[1].position.value;
        if (!catch_move_touch2)
        {
            goto reset;
        }
        // ? EMA-smoothed pinch vs rotate decision (TWO_FINGER_* thresholds).
        pinchEMA += (Mathf.Abs(prevMag - curMag) / twoFingerStartMag - pinchEMA) * 0.3f;
        rotateEMA += (midDelta.magnitude - rotateEMA) * 0.3f;
        float pinchNorm = pinchEMA / 0.0015f;
        float rotateNorm = rotateEMA / (1.2f / scrDivide);
        bool act = true;
        if (pinchNorm > 0.7f && pinchNorm > rotateNorm * 1.5f)
        {
            twoFingerMode = TwoFingerMode.Zoom;
        }
        else if (pinchNorm * 1.5f < rotateNorm && rotateNorm > 0.7f)
        {
            twoFingerMode = TwoFingerMode.Rotate;
        }
        else if (twoFingerMode == TwoFingerMode.Undecided)
        {
            act = false;
        }
        if (act)
        {
            pan_zoom_act(prevMag - curMag, pinchNorm, midDelta, mid);
        }
        reset:;
        catch_start_touch = false;
        catch_move_touch = false;
        catch_end_touch = false;
        catch_start_touch2 = false;
        catch_move_touch2 = false;
        catch_end_touch2 = false;
        t0_pos_last = t0_pos_now;
    }

    // RVA 0x22FC264
    public cam3dmanager()
    {
        messageMaxAlpha = 0.5f;
        messageBoxPadding = 26f;
        messageBoxMinHeight = 52f;
        messageDisplayTime = 2f;
        reminderDisplayTime = 6f;
        messageFadeInSpeed = 20f;
        messageFadeOutSpeed = 5f;
        minzo = 0.25f;
        maxzo = 12f;
        was_zoffset = 2.5f;
        now_zoffset = 2.5f;
        // ? defaultResetPosition.x/y, startMaxzo and camspeed are loaded from a SIMD constant that was not decoded; values assumed.
        defaultResetPosition = new Vector3(0f, 0f, 1f);
        startMaxzo = 12f;
        camspeed = 10f;
        defaultResetRotation = new Vector3(-30f, 45f, 0f);
        magicAnim.pauseBefore = 1.5f;
        magicAnim.swingAngleDeg = 45f;
        magicAnim.stepDuration = 1f;
        magicAnim.easing = MagicEasingType.SineEaseInOut;
        move_limit = new Vector3(0.5f, 1f, 0.5f);
        // ? doubleTap* and camspeedmultipler are loaded from a SIMD constant that was not decoded; values assumed.
        doubleTapRayDistance = 100f;
        doubleTapTimeWindow = 0.3f;
        doubleTapDistanceMultiplier = 2f;
        camspeedmultipler = 1f;
        zoom_screen_blend = 0.5f;
        camspeedmultipler_pan = 1f;
        camspeedmultipler_zoom = 1f;
        zoom_dpi_reference = 188f;
        screenaspect = 1f;
        drag_threshold = 5f;
        replace_pan_with_coloring = true;
        clean_model_color = new Color(0.95f, 0.95f, 0.95f, 1f);
        clean_background_color = new Color(1f, 1f, 1f, 1f);
        zoffset = 2.5f;
        pointzoom_Scale = 2f;
        panzoom_diff = 10f;
        drag_threshold_stylus_mul = 2.5f;
        progressBarFillSpeed = 1.5f;
        progressPercentShown = -1;
        active_model_index = -1;
        active_folder_index = -1;
        active_model_fullname = "";
        active_folder_name = "";
        _analyticsActiveModelName = "";
        activequality = 1;
        blinktime = 1E+08f;
        touches = new bool[10];
        averframes = new List<float>();
        pcation_active = -1;
        zoom_to_pinch_point = true;
        detectionRange = 5f;
        startbias = 0.1f;
        rayCount = 50;
        scrDivide = 1f;
        panstart_thres = 1f;
        twoFingerStartMag = 1f;
        pinch_anchor_limit_mul = 2f;
        clearviewdst = 30f;
        nearsizethes = 3f;
        minimalpanspeedmul = 0.01f;
    }
}
