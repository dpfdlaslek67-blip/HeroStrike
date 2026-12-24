using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class HeroStrikeBootstrap : MonoBehaviour
{
    CharacterController player;
    Camera cam;
    AssaultHeroController assault;
    float yaw, pitch, verticalVelocity;
    Vector2 moveInput;
    Vector2 lookInput;
    int lookFinger = -1;
    Text status;
    Text message;
    GameObject landingPanel;
    Vector3 spawnPosition;
    bool gameStarted;

    void Start()
    {
        Application.targetFrameRate = 60;
        TrainingBot.CombatActive = false;
        BuildArena();
        BuildPlayer();
        spawnPosition = player.transform.position;
        assault = player.gameObject.AddComponent<AssaultHeroController>();
        assault.OnStatsChanged += RefreshHud;
        assault.OnCombatMessage += ShowMessage;
        BuildUI();
        BuildLandingScreen();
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
        root.transform.position = new Vector3(0, .05f, -10);
        player = root.AddComponent<CharacterController>();
        player.height = 1.8f;
        player.radius = .35f;
        player.center = new Vector3(0, .9f, 0);
        player.skinWidth = .08f;
        player.stepOffset = .3f;
        player.minMoveDistance = 0f;
        var eye = new GameObject("Player Camera");
        eye.transform.SetParent(root.transform);
        eye.transform.localPosition = new Vector3(0, 1.58f, 0);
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

        MakeButton(canvas.transform, "FIRE", new Vector2(.88f,.20f), new Vector2(150,110), new Color(.82f,.18f,.12f,.9f), () => { if (gameStarted) assault.Shoot(cam); });
        MakeButton(canvas.transform, "DASH", new Vector2(.72f,.18f), new Vector2(125,85), new Color(.12f,.42f,.78f,.9f), () => { if (gameStarted) assault.Dash(player, player.transform); });
        MakeButton(canvas.transform, "PULSE", new Vector2(.88f,.38f), new Vector2(135,80), new Color(.55f,.25f,.75f,.9f), () => { if (gameStarted) assault.ThrowPulseGrenade(cam.transform); });
        MakeButton(canvas.transform, "RELOAD", new Vector2(.72f,.37f), new Vector2(125,80), new Color(.22f,.30f,.35f,.9f), () => { if (gameStarted) assault.Reload(); });
    }

    void BuildLandingScreen()
    {
        Canvas canvas = GameObject.Find("HUD").GetComponent<Canvas>();
        landingPanel = new GameObject("Landing Screen");
        landingPanel.transform.SetParent(canvas.transform, false);
        Image backdrop = landingPanel.AddComponent<Image>();
        backdrop.color = new Color(.015f, .025f, .045f, .96f);
        RectTransform panelRect = landingPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Text logo = MakeText(landingPanel.transform, "HERO STRIKE", 76,
            new Vector2(.5f, .64f), new Vector2(1100, 130));
        logo.alignment = TextAnchor.MiddleCenter;
        logo.fontStyle = FontStyle.Bold;
        logo.color = new Color(.35f, .82f, 1f);

        Text tagline = MakeText(landingPanel.transform, "ENTER THE ARENA  •  TAKE YOUR SHOT", 25,
            new Vector2(.5f, .53f), new Vector2(1000, 60));
        tagline.alignment = TextAnchor.MiddleCenter;
        tagline.color = new Color(.78f, .84f, .92f);

        MakeButton(landingPanel.transform, "TAP TO START",
            new Vector2(.5f, .34f), new Vector2(440, 105),
            new Color(.08f, .48f, .78f, 1f), StartGame);

        Text hint = MakeText(landingPanel.transform, "화면을 눌러 전투를 시작하세요",
            22, new Vector2(.5f, .22f), new Vector2(850, 55));
        hint.alignment = TextAnchor.MiddleCenter;
        hint.color = new Color(.68f, .74f, .82f);
    }

    void StartGame()
    {
        if (gameStarted) return;
        gameStarted = true;
        TrainingBot.CombatActive = true;
        if (landingPanel != null) landingPanel.SetActive(false);
        verticalVelocity = -2f;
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
        label.fontStyle = FontStyle.Bold;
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
        if (!gameStarted) return;
        if (assault != null && assault.Health <= 0f)
        {
            moveInput = Vector2.zero;
            lookInput = Vector2.zero;
            return;
        }

        if (player.transform.position.y < -3f)
            RecoverPlayer();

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

        if (player.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        else
            verticalVelocity += Physics.gravity.y * Time.deltaTime;

        Vector3 velocity = move * 5.5f;
        velocity.y = verticalVelocity;
        player.Move(velocity * Time.deltaTime);

        lookInput = Vector2.zero;
        RefreshHud();
    }

    void RecoverPlayer()
    {
        player.enabled = false;
        player.transform.position = spawnPosition;
        player.enabled = true;
        verticalVelocity = -2f;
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