using UnityEngine;

public class TrainingBot : MonoBehaviour
{
    public static bool CombatActive;

    public float maxHealth = 100f;
    public float moveSpeed = 2.1f;
    public float detectionRange = 18f;
    public float attackRange = 2.1f;
    public float attackDamage = 8f;
    public float attackInterval = 1.15f;

    float hp;
    float nextAttack;
    float strafeSeed;
    Vector3 origin;
    Renderer bodyRenderer;
    Color baseColor;
    AssaultHeroController target;
    bool dead;

    void Start()
    {
        hp = maxHealth;
        origin = transform.position;
        strafeSeed = Random.Range(0f, 10f);
        bodyRenderer = GetComponent<Renderer>();
        if (bodyRenderer != null) baseColor = bodyRenderer.material.color;
        target = FindObjectOfType<AssaultHeroController>();
    }

    void Update()
    {
        if (!CombatActive || dead) return;
        if (target == null) target = FindObjectOfType<AssaultHeroController>();
        if (target == null) return;

        Vector3 toPlayer = target.transform.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        if (distance <= detectionRange && distance > attackRange)
        {
            Vector3 direction = toPlayer.normalized;
            transform.position += direction * moveSpeed * Time.deltaTime;
            transform.position += Vector3.right * Mathf.Sin(Time.time * 1.4f + strafeSeed) * .35f * Time.deltaTime;
        }
        else if (distance > detectionRange)
        {
            transform.position = Vector3.Lerp(transform.position,
                origin + Vector3.right * Mathf.Sin(Time.time + strafeSeed) * .45f,
                Time.deltaTime * .5f);
        }

        if (distance > .1f) transform.rotation = Quaternion.Slerp(
            transform.rotation, Quaternion.LookRotation(toPlayer), Time.deltaTime * 5f);

        if (distance <= attackRange && Time.time >= nextAttack)
        {
            nextAttack = Time.time + attackInterval;
            target.TakeDamage(attackDamage);
            Flash(Color.red, .12f);
        }
    }

    public void Hit() { Hit(34f); }

    public void Hit(float damage)
    {
        if (dead) return;
        hp -= damage;
        if (hp <= 0f)
        {
            dead = true;
            var col = GetComponent<Collider>();
            if (col != null) col.enabled = false;
            if (bodyRenderer != null) bodyRenderer.material.color = Color.gray;
            Destroy(gameObject, .18f);
            return;
        }
        float healthRatio = hp / maxHealth;
        if (bodyRenderer != null) bodyRenderer.material.color = Color.Lerp(Color.red, baseColor, healthRatio);
    }

    void Flash(Color color, float duration)
    {
        if (bodyRenderer == null) return;
        bodyRenderer.material.color = color;
        CancelInvoke(nameof(RestoreColor));
        Invoke(nameof(RestoreColor), duration);
    }

    void RestoreColor()
    {
        if (bodyRenderer != null && !dead)
            bodyRenderer.material.color = Color.Lerp(Color.red, baseColor, hp / maxHealth);
    }
}