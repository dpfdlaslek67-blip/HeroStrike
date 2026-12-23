using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class HeroStrikeBootstrap : MonoBehaviour
{
    CharacterController player;
    Camera cam;
    float yaw, pitch;
    float health = 100f;
    float fireCooldown;
    Vector2 moveInput;
    Vector2 lookInput;
    int lookFinger = -1;
    Text status;
    Button fireButton;

    void Start()
    {
        Application.targetFrameRate = 60;
        BuildArena();
        BuildPlayer();
        BuildUI();
    }

    void BuildArena()
    {
        RenderSettings.ambientLight = new Color(.55f, .58f, .65f);
        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Arena Floor";
        floor.transform.position = new Vector3(0, -0.5f, 0);
        floor.transform.localScale = new Vector3(36, 1, 36);
        floor.GetComponent<Renderer>().material.color = new Color(.18f, .22f, .25f);
        for (int i = 0; i < 8; i++)
        {
            var cover = GameObject.CreatePrimitive(PrimitiveType.Cube);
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
        var root = new GameObject("Player");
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
        canvasObj.AddComponent<GraphicRaycaster>();
        new GameObject("EventSystem").AddComponent<EventSystem>();
        new GameObject("InputModule").AddComponent<StandaloneInputModule>();

        status = MakeText(canvas.transform, "HERO STRIKE  |  HP 100  |  ELIMS 0", 22, new Vector2(.5f,.94f), new Vector2(650,55));
        status.alignment = TextAnchor.MiddleCenter;
        var fire = new GameObject("FIRE");
        fire.transform.SetParent(canvas.transform, false);
        var image = fire.AddComponent<Image>();
        image.color = new Color(.85f,.22f,.15f,.85f);
        var rect = fire.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.86f,.18f);
        rect.sizeDelta = new Vector2(130,90);
        fireButton = fire.AddComponent<Button>();
        fireButton.onClick.AddListener(Fire);
        var label = MakeText(fire.transform, "FIRE", 24, new Vector2(.5f,.5f), new Vector2(130,90));
        label.alignment = TextAnchor.MiddleCenter;
    }

    Text MakeText(Transform parent, string value, int size, Vector2 anchor, Vector2 dimensions)
    {
        var obj = new GameObject("Label");
        obj.transform.SetParent(parent, false);
        var t = obj.AddComponent<Text>();
        t.text = value; t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        t.fontSize = size; t.color = Color.white;
        var r = obj.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = anchor; r.sizeDelta = dimensions;
        return t;
    }

    void Update()
    {
        ReadTouch();
#if UNITY_EDITOR || UNITY_STANDALONE
        moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (Input.GetMouseButton(1)) lookInput = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 5f;
        if (Input.GetMouseButtonDown(0)) Fire();
#endif
        yaw += lookInput.x * 2.2f;
        pitch = Mathf.Clamp(pitch - lookInput.y * 2.2f, -75, 75);
        cam.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
        player.transform.rotation = Quaternion.Euler(0, yaw, 0);
        Vector3 move = player.transform.right * moveInput.x + player.transform.forward * moveInput.y;
        if (move.sqrMagnitude > 1) move.Normalize();
        player.Move((move * 5.5f + Vector3.down * 8f) * Time.deltaTime);
        lookInput = Vector2.zero;
        fireCooldown -= Time.deltaTime;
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
            else
            {
                if (touch.phase == TouchPhase.Began) lookFinger = touch.fingerId;
                if (touch.fingerId == lookFinger && touch.phase == TouchPhase.Moved)
                    lookInput += touch.deltaPosition * .12f;
                if (touch.phase == TouchPhase.Ended && touch.fingerId == lookFinger) lookFinger = -1;
            }
        }
    }

    void Fire()
    {
        if (fireCooldown > 0) return;
        fireCooldown = .22f;
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, 60f))
        {
            var target = hit.collider.GetComponent<TrainingBot>();
            if (target) target.Hit();
        }
        if (status) status.text = "HERO STRIKE  |  HP " + Mathf.RoundToInt(health) + "  |  FIRE";
    }
}