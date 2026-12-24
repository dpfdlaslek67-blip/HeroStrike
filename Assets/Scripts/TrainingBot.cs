using UnityEngine;

public class TrainingBot : MonoBehaviour
{
    float hp = 100f;
    float strafeSeed;
    Vector3 origin;
    Renderer bodyRenderer;

    void Start()
    {
        origin = transform.position;
        strafeSeed = Random.Range(0f, 10f);
        bodyRenderer = GetComponent<Renderer>();
    }

    void Update()
    {
        transform.position = origin + Vector3.right * Mathf.Sin(Time.time + strafeSeed) * 1.2f;
        Vector3 player = new Vector3(0, 1, -10);
        transform.LookAt(player);
    }

    public void Hit() { Hit(34f); }

    public void Hit(float damage)
    {
        hp -= damage;
        if (hp <= 0f)
        {
            Destroy(gameObject);
            return;
        }
        if (bodyRenderer != null) bodyRenderer.material.color = Color.Lerp(Color.yellow, Color.red, 1f - hp / 100f);
    }
}