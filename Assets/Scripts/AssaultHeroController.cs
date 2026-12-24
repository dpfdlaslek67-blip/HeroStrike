using UnityEngine;
using System;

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

    int ammo;
    float nextShot;
    float reloadTimer;
    float nextDash;
    float nextGrenade;
    bool reloading;

    public int Ammo => ammo;
    public int ReserveAmmo => reserveAmmo;
    public float DashReadyIn => Mathf.Max(0f, nextDash - Time.time);
    public float GrenadeReadyIn => Mathf.Max(0f, nextGrenade - Time.time);
    public bool IsReloading => reloading;
    public event Action OnStatsChanged;
    public event Action<string> OnCombatMessage;

    void Awake() { ammo = magazineSize; }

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
        if (Physics.Raycast(camera.transform.position, camera.transform.forward, out RaycastHit hit, 75f))
        {
            TrainingBot bot = hit.collider.GetComponent<TrainingBot>();
            if (bot != null) bot.Hit(damage);
        }
        OnStatsChanged?.Invoke();
    }

    public void Reload()
    {
        if (reloading || ammo >= magazineSize || reserveAmmo <= 0) return;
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
        OnCombatMessage?.Invoke("충격 수류탄 투척!");
        OnStatsChanged?.Invoke();
    }
}
