using UnityEngine;
using System;
using System.Collections;

public class AssaultHeroController : MonoBehaviour
{
    public int magazineSize = 24;
    public int reserveAmmo = 120;
    public float damage = 34f;
    public float fireInterval = 0.12f;
    public float reloadDuration = 1.35f;
    public float dashDistance = 6f;
    public float dashCooldown = 5f;
    public float grenadeCooldown = 9f;
    public float grenadeRadius = 5f;
    public float grenadeDamage = 85f;
    public float maxHealth = 100f;

    int ammo;
    float health;
    float nextShot;
    float reloadTimer;
    float nextDash;
    float nextGrenade;
    bool reloading;
    Camera playerCamera;

    public int Ammo => ammo;
    public int ReserveAmmo => reserveAmmo;
    public float Health => health;
    public float DashReadyIn => Mathf.Max(0f, nextDash - Time.time);
    public float GrenadeReadyIn => Mathf.Max(0f, nextGrenade - Time.time);
    public bool IsReloading => reloading;
    public event Action OnStatsChanged;
    public event Action<string> OnCombatMessage;

    void Awake()
    {
        ammo = magazineSize;
        health = maxHealth;
        playerCamera = GetComponentInChildren<Camera>();
    }

    void Update()
    {
        if (!reloading) return;
        reloadTimer -= Time.deltaTime;
        if (reloadTimer <= 0f) FinishReload();
    }

    public void Shoot(Camera camera)
    {
        if (reloading || Time.time < nextShot) return;
        if (ammo <= 0) { OnCombatMessage?.Invoke("탄창이 비었습니다. 재장전하세요."); return; }
        ammo--;
        nextShot = Time.time + fireInterval;
        Vector3 end = camera.transform.position + camera.transform.forward * 75f;
        if (Physics.Raycast(camera.transform.position, camera.transform.forward, out RaycastHit hit, 75f))
        {
            end = hit.point;
            TrainingBot bot = hit.collider.GetComponent<TrainingBot>();
            if (bot != null) bot.Hit(damage);
            CreateImpact(hit.point, hit.normal);
        }
        CreateTracer(camera.transform.position + camera.transform.forward * .45f, end);
        OnStatsChanged?.Invoke();
    }

    void CreateTracer(Vector3 start, Vector3 end)
    {
        var obj = new GameObject("Shot Tracer");
        var line = obj.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.SetPosition(0, start);
        line.SetPosition(1, end);
        line.startWidth = .035f;
        line.endWidth = .008f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = new Color(1f, .82f, .35f, .95f);
        line.endColor = new Color(1f, .25f, .08f, .15f);
        line.numCapVertices = 2;
        Destroy(obj, .075f);
    }

    void CreateImpact(Vector3 point, Vector3 normal)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        obj.name = "Impact Spark";
        obj.transform.position = point + normal * .035f;
        obj.transform.localScale = Vector3.one * .12f;
        obj.GetComponent<Collider>().enabled = false;
        obj.GetComponent<Renderer>().material.color = new Color(1f, .72f, .2f);
        Destroy(obj, .12f);
    }

    public void TakeDamage(float amount)
    {
        if (health <= 0f) return;
        health = Mathf.Max(0f, health - amount);
        OnCombatMessage?.Invoke(health <= 0f ? "전투 불능! 체력이 회복되지 않습니다." : "피격! -" + amount.ToString("0") + " HP");
        OnStatsChanged?.Invoke();
    }

    public void Respawn()
    {
        health = maxHealth;
        ammo = magazineSize;
        reserveAmmo = 120;
        reloading = false;
        reloadTimer = 0f;
        OnCombatMessage?.Invoke("전투 복귀!");
        OnStatsChanged?.Invoke();
    }

    public void Reload()
    {
        if (health <= 0f || reloading || ammo >= magazineSize || reserveAmmo <= 0) return;
        reloading = true;
        reloadTimer = reloadDuration;
        OnCombatMessage?.Invoke("재장전 중...");
        OnStatsChanged?.Invoke();
    }

    void FinishReload()
    {
        int needed = magazineSize - ammo;
        int loaded = Mathf.Min(needed, reserveAmmo);
        ammo += loaded;
        reserveAmmo -= loaded;
        reloading = false;
        OnCombatMessage?.Invoke("재장전 완료");
        OnStatsChanged?.Invoke();
    }

    public void Dash(CharacterController controller, Transform facing)
    {
        if (Time.time < nextDash) return;
        nextDash = Time.time + dashCooldown;
        Vector3 direction = facing.forward;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.01f) direction = Vector3.forward;
        controller.Move(direction.normalized * dashDistance);
        OnCombatMessage?.Invoke("전술 돌진!");
        OnStatsChanged?.Invoke();
    }

    public void ThrowPulseGrenade(Transform origin)
    {
        if (Time.time < nextGrenade) return;
        nextGrenade = Time.time + grenadeCooldown;
        Vector3 center = origin.position + origin.forward * 7f;
        Collider[] hits = Physics.OverlapSphere(center, grenadeRadius);
        foreach (Collider hit in hits)
        {
            TrainingBot bot = hit.GetComponent<TrainingBot>();
            if (bot != null) bot.Hit(grenadeDamage);
        }
        var blast = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        blast.name = "Pulse Blast";
        blast.transform.position = center;
        blast.transform.localScale = Vector3.one * grenadeRadius * 2f;
        blast.GetComponent<Collider>().enabled = false;
        var renderer = blast.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = new Color(.15f, .65f, 1f, .28f);
        Destroy(blast, .22f);
        OnCombatMessage?.Invoke("충격 수류탄 폭발!");
        OnStatsChanged?.Invoke();
    }
}
