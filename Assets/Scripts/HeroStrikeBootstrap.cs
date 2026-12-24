using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class HeroStrikeBootstrap : MonoBehaviour
{
    CharacterController player;
    Camera cam;
    AssaultHeroController assault;
    float yaw, pitch;
    Vector2 moveInput;
    Vector2 lookInput;
    int lookFinger = -1;
    Text status;
    Text message;

    void Start()
    {
        Application.targetFrameRate = 60;
        BuildArena();
        BuildPlayer();
        assault = player.gameObject.AddComponent<AssaultHeroController>();
        assault.OnStatsChanged += RefreshHud;
        assault.OnCombatMessage += ShowMessage;
        BuildUI();
        gameObject.AddComponent<CombatRoundManager>().Initialize(player, assault);
        RefreshHud();
    }

    void BuildArena()
    {
        RenderSettings.ambientLight = new Color(.55f, .58f, .65f);
        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Arena Floor";
        floor.transform.position = new Vector3(0, -.5f, 0);
        floor.transform.localScale = new Vector3(36, 1, 36);
        floor.GetComponent<Renderer>().material.color = new Color(.18f, .22f, .25f);
        for (int i = 0; i < 8; i++)
        {
            var cover = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cover.name = "Cover " + i;
            cover.transform.position = new Vector3((i % 4) * 7 - 10, 1, (i / 4) * 9 - 4);
            cover.transform.localScale = new Vector3(2.5f, 2, 2.5f);
            cover.GetComponent<Renderer>().material.color = new Color(.28f, .34f, .39f);
        }
        var light = new GameObject("Sun").AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        light.transform.rotation = Quaternion.Euler(50, -30, 0);
    }

    void BuildPlayer()
    {
        var root = new GameObject("Player - Assault");
        root.transform.position = new Vector3(0, 1, -10);
        player = root.AddComponent<CharacterController>();
        player.height = 1.8f;
        player.radius = .35f;
        var eye = new GameObject("Player Camera");
        eye.transform.SetParent(root.transform);
        eye.transform.localPosition = new Vector3(0, .65f, 0);
        cam = eye.AddComponent<Camera>();
        cam.fieldOfView = 78;
        cam.tag = "MainCamera";
        yaw = 0;
    }

    void BuildUI()
    {
        var canvasObj = new GameObject("HUD");
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObj.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();
        if (FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        status = MakeText(canvas.transform, "", 25, new Vector2(.5f,.94f), new Vector2(1100,60));
        status.alignment = TextAnchor.MiddleCenter;
        message = MakeText(canvas.transform, "", 24, new Vector2(.5f,.83f), new Vector2(700,50));
        message.alignment = TextAnchor.MiddleCenter;

        MakeButton(canvas.transform, "FIRE", new Vector2(.88f,.20f), new Vector2(150,110), new Color(.82f,.18f,.12f,.9f), () => assault.Shoot(cam));
        MakeButton(canvas.transform, "DASH", new Vector2(.72f,.18f), new Vector2(125,85), new Color(.12f,.42f,.78f,.9f), () => assault.Dash(player, player.transform));
        MakeButton(canvas.transform, "PULSE", new Vector2(.88f,.38f), new Vector2(135,80), new Color(.55f,.25f,.75f,.9f), () => assault.ThrowPulseGrenade(cam.transform));
        MakeButton(canvas.transform, "RELOAD", new Vector2(.72f,.37f), new Vector2(125,80), new Color(.22f,.30f,.35f,.9f), assault.Reload);
    }

    void MakeButton(Transform parent, string title, Vector2 anchor, Vector2 size, Color color, UnityEngine.Events.UnityAction action)
    {
        var obj = new GameObject(title);
        obj.transform.SetParent(parent, false);
        obj.AddComponent<CanvasRenderer>();
        var image = obj.AddComponent<Image>();
        image.color = color;
        var rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = size;
        var button = obj.AddComponent<Button>();
        button.onClick.AddListener(action);
        var label = MakeText(obj.transform, title, 22, new Vector2(.5f,.5f), size);
        label.alignment = TextAnchor.MiddleCenter;
    }

    Text MakeText(Transform parent, string value, int size, Vector2 anchor, Vector2 dimensions)
    {
        var obj = new GameObject("Label");
        obj.transform.SetParent(parent, false);
        var t = obj.AddComponent<Text>();
        t.text = value;
        t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        t.fontSize = size;
        t.color = Color.white;
        var r = obj.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = anchor;
        r.sizeDelta = dimensions;
        return t;
    }

    void RefreshHud()
    {
        if (status == null || assault == null) return;
        status.text = "ASSAULT  |  HP " + assault.Health.ToString("0") +
            "  |  AMMO " + assault.Ammo + "/" + assault.ReserveAmmo +
            "  |  DASH " + (assault.DashReadyIn <= 0 ? "READY" : assault.DashReadyIn.ToString("0.0") + "s") +
            "  |  PULSE " + (assault.GrenadeReadyIn <= 0 ? "READY" : assault.GrenadeReadyIn.ToString("0.0") + "s");
    }

    void ShowMessage(string value)
    {
        if (message != null) message.text = value;
        CancelInvoke(nameof(ClearMessage));
        Invoke(nameof(ClearMessage), 1.4f);
    }

    void ClearMessage() { if (message != null) message.text = ""; }

    void Update()
    {
        if (assault != null && assault.Health <= 0f)
        {
            moveInput = Vector2.zero;
            lookInput = Vector2.zero;
            return;
        }
        ReadTouch();
#if UNITY_EDITOR || UNITY_STANDALONE
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (Input.GetMouseButton(1)) lookInput = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 5f;
        if (Input.GetMouseButtonDown(0)) assault.Shoot(cam);
        if (Input.GetKeyDown(KeyCode.R)) assault.Reload();
        if (Input.GetKeyDown(KeyCode.LeftShift)) assault.Dash(player, player.transform);
        if (Input.GetKeyDown(KeyCode.Q)) assault.ThrowPulseGrenade(cam.transform);
#endif
        yaw += lookInput.x * 2.2f;
        pitch = Mathf.Clamp(pitch - lookInput.y * 2.2f, -75, 75);
        cam.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
        player.transform.rotation = Quaternion.Euler(0, yaw, 0);
        Vector3 move = player.transform.right * moveInput.x + player.transform.forward * moveInput.y;
        if (move.sqrMagnitude > 1) move.Normalize();
        player.Move((move * 5.5f + Vector3.down * 8f) * Time.deltaTime);
        lookInput = Vector2.zero;
        RefreshHud();
    }

    void ReadTouch()
    {
        moveInput = Vector2.zero;
        for (int i=0;i<Input.touchCount;i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.position.x < Screen.width * .45f)
            {
                Vector2 center = new Vector2(Screen.width*.19f, Screen.height*.2f);
                moveInput = Vector2.ClampMagnitude((touch.position-center)/95f,1);
            }
            else if (touch.position.y < Screen.height * .58f)
            {
                if (touch.phase == TouchPhase.Began) lookFinger = touch.fingerId;
                if (touch.fingerId == lookFinger && touch.phase == TouchPhase.Moved)
                    lookInput += touch.deltaPosition * .12f;
                if (touch.phase == TouchPhase.Ended && touch.fingerId == lookFinger) lookFinger = -1;
            }
        }
    }
}
