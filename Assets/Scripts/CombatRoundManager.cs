using UnityEngine;
using UnityEngine.UI;

public class CombatRoundManager : MonoBehaviour
{
    CharacterController player;
    AssaultHeroController hero;
    Vector3 spawnPosition;
    Text targetStatus;
    GameObject defeatPanel;
    float nextRespawn;
    bool defeatShown;
    bool waitingForWave;

    public void Initialize(CharacterController playerController, AssaultHeroController heroController)
    {
        player = playerController;
        hero = heroController;
        spawnPosition = player.transform.position;
        BuildRoundUI();
        if (FindObjectsOfType<TrainingBot>().Length == 0)
            SpawnBots();
    }

    void Update()
    {
        if (hero == null || player == null) return;

        TrainingBot[] bots = FindObjectsOfType<TrainingBot>();
        if (targetStatus != null)
            targetStatus.text = "HOSTILES  " + bots.Length;

        if (hero.Health <= 0f && !defeatShown)
        {
            defeatShown = true;
            if (defeatPanel != null) defeatPanel.SetActive(true);
        }

        if (defeatShown) return;

        if (bots.Length == 0 && !waitingForWave)
        {
            waitingForWave = true;
            nextRespawn = Time.time + 3f;
        }
        else if (bots.Length == 0 && waitingForWave && Time.time >= nextRespawn)
        {
            SpawnBots();
        }
    }

    void BuildRoundUI()
    {
        GameObject canvasObject = GameObject.Find("HUD");
        Canvas canvas = canvasObject != null ? canvasObject.GetComponent<Canvas>() : null;
        if (canvas == null) return;

        targetStatus = CreateText(canvas.transform, "HOSTILES  5", 25,
            new Vector2(.5f, .86f), new Vector2(350, 48));
        targetStatus.alignment = TextAnchor.MiddleCenter;

        defeatPanel = new GameObject("Defeat Panel");
        defeatPanel.transform.SetParent(canvas.transform, false);
        defeatPanel.AddComponent<Image>().color = new Color(.025f, .035f, .05f, .94f);
        RectTransform panelRect = defeatPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = panelRect.anchorMax = new Vector2(.5f, .5f);
        panelRect.sizeDelta = new Vector2(620, 300);

        Text title = CreateText(defeatPanel.transform, "MISSION FAILED", 42,
            new Vector2(.5f, .68f), new Vector2(560, 75));
        title.alignment = TextAnchor.MiddleCenter;
        Text subtitle = CreateText(defeatPanel.transform, "전투 불능 상태입니다.", 25,
            new Vector2(.5f, .43f), new Vector2(520, 55));
        subtitle.alignment = TextAnchor.MiddleCenter;

        GameObject buttonObject = new GameObject("Respawn Button");
        buttonObject.transform.SetParent(defeatPanel.transform, false);
        buttonObject.AddComponent<Image>().color = new Color(.08f, .48f, .78f, 1f);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = buttonRect.anchorMax = new Vector2(.5f, .2f);
        buttonRect.sizeDelta = new Vector2(260, 70);
        Button button = buttonObject.AddComponent<Button>();
        button.onClick.AddListener(RestartCombat);
        Text buttonLabel = CreateText(buttonObject.transform, "RESPAWN", 26,
            new Vector2(.5f, .5f), new Vector2(250, 65));
        buttonLabel.alignment = TextAnchor.MiddleCenter;

        defeatPanel.SetActive(false);
    }

    Text CreateText(Transform parent, string value, int size, Vector2 anchor, Vector2 dimensions)
    {
        GameObject obj = new GameObject("Round UI Text");
        obj.transform.SetParent(parent, false);
        Text text = obj.AddComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = size;
        text.color = Color.white;
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = dimensions;
        return text;
    }

    void RestartCombat()
    {
        player.enabled = false;
        player.transform.position = spawnPosition;
        player.transform.rotation = Quaternion.identity;
        player.enabled = true;
        hero.Respawn();
        defeatShown = false;
        defeatPanel.SetActive(false);
        nextRespawn = Time.time + 1f;
    }

    void SpawnBots()
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject bot = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            bot.name = "Training Bot " + (i + 1);
            bot.transform.position = new Vector3((i - 2) * 3f, 1f, 5f + (i % 2) * 3f);
            bot.GetComponent<Renderer>().material.color = new Color(.1f, .65f, .85f);
            bot.AddComponent<TrainingBot>();
        }
        waitingForWave = false;
    }
}