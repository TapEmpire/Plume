// Reconstructed for study from IL2CPP pseudo-C (decompiled/meta/NotificationScheduler.c); not the original source.
// Declarations come from the metadata and are exact; method bodies are translated. "// ?" marks uncertain spots.
using System;
using System.Collections;
using Unity.Notifications.Android;
using UnityEngine;
using UnityEngine.Android;

public class NotificationScheduler : MonoBehaviour
{
    private static NotificationScheduler _instance;

    private const string PrefIsSubscribed = "is_subscribed";

    private const string PrefIsLifetime = "is_lifetime_access";

    // .cctor (RVA 0x22D2994): days offset -> localized message key
    private static readonly (int, string)[] Notifications = new (int, string)[]
    {
        (1, "Your little world is waiting 🎨"),
        (5, "Even five minutes of coloring changes your mood"),
        (10, "Your cozy corner is one tap away"),
        (20, "It's been a while. We saved your progress 🎨"),
        (30, "Come back for five minutes. No pressure.")
    };

    private const int DeliveryHourStart = 10;

    private const int DeliveryHourEnd = 21;

    private const string AndroidChannelId = "plume_reminders";

    // RVA 0x22D1FAC
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoCreate()
    {
        new GameObject("NotificationScheduler").AddComponent<NotificationScheduler>();
    }

    // RVA 0x22D2038
    private void Awake()
    {
        if (_instance != null)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // RVA 0x22D216C (iterator body is <Start>d__8.MoveNext, RVA 0x22D2BB4; completes in one step, no yield return)
    private IEnumerator Start()
    {
        RegisterAndroidChannel();
        if (!Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS"))
        {
            Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS");
        }
        yield break;
    }

    // RVA 0x22D21EC
    private static void RegisterAndroidChannel()
    {
        AndroidNotificationChannel channel = new AndroidNotificationChannel(AndroidChannelId, Loc.L("Reminders"), Loc.L("Gentle reminders to come back to coloring"), Importance.Default);
        AndroidNotificationCenter.RegisterNotificationChannel(channel);
    }

    // RVA 0x22D2344
    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
        {
            ScheduleNotifications();
        }
        else
        {
            CancelNotifications();
        }
    }

    // RVA 0x22D26EC
    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
        {
            CancelNotifications();
        }
        else
        {
            ScheduleNotifications();
        }
    }

    // RVA 0x22D2754
    private static bool IsUserSubscribed()
    {
        // IAPManager.IsSubscribed() (inlined by the compiler) is "_isLifetime || _isSubscribed"
        if (IAPManager.Instance != null)
        {
            return IAPManager.Instance.IsSubscribed();
        }
        if (PlayerPrefs.GetInt(PrefIsSubscribed, 0) == 1)
        {
            return true;
        }
        return PlayerPrefs.GetInt(PrefIsLifetime, 0) == 1;
    }

    // RVA 0x22D23AC
    private static void ScheduleNotifications()
    {
        CancelNotifications();
        if (IsUserSubscribed())
        {
            return;
        }
        DateTime now = DateTime.Now;
        for (int i = 0; i < Notifications.Length; i++)
        {
            int days = Notifications[i].Item1;
            string message = Notifications[i].Item2;
            DateTime fireTime = ShiftIntoDeliveryWindow(now.AddDays(days));
            if (fireTime - now > TimeSpan.Zero)
            {
                AndroidNotification notification = new AndroidNotification
                {
                    Title = "Plume",
                    Text = Loc.L(message),
                    SmallIcon = "ic_stat_plume",
                    FireTime = fireTime,
                    LargeIcon = "ic_plume_large"
                };
                AndroidNotificationCenter.SendNotification(notification, AndroidChannelId);
            }
        }
    }

    // RVA 0x22D2890
    private static DateTime ShiftIntoDeliveryWindow(DateTime t)
    {
        DateTime result;
        if (t.Hour < DeliveryHourStart)
        {
            result = t.Date;
        }
        else
        {
            if (t.Hour < DeliveryHourEnd)
            {
                return t;
            }
            result = t.Date.AddDays(1.0);
        }
        return result.AddHours(DeliveryHourStart);
    }

    // RVA 0x22D2694
    private static void CancelNotifications()
    {
        AndroidNotificationCenter.CancelAllScheduledNotifications();
        AndroidNotificationCenter.CancelAllDisplayedNotifications();
    }
}
