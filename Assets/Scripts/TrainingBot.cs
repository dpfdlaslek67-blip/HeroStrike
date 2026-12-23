using UnityEngine;

public class TrainingBot : MonoBehaviour
{
    float hp = 100f;
    float strafeSeed;
    Vector3 origin;

    void Start()
    {
        origin = transform.position;
        strafeSeed = Random.Range(0f, 10f);
    }

    void Update()
    {
        transform.position = origin + Vector3.right * Mathf.Sin(Time.time + strafeSeed) * 1.2f;
        transform.LookAt(new Vector3(0, 1, -10));
    }

    public void Hit()
    {
        hp -= 34f;
        if (hp <= 0) Destroy(gameObject);
        else
        {
            var r = GetComponent<Renderer>();
            if (r) r.material.color = Color.yellow;
        }
    }
}