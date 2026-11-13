using UnityEngine;

/// <summary>
/// Создает парящий в 3D-пространстве текст (+10, +25, -15), который плавно всплывает,
/// разворачивается лицом к камере игрока и исчезает.
/// </summary>
public class FloatingScore : MonoBehaviour
{
    private TextMesh textMesh;
    private Color startColor;
    private float lifetime = 0.9f;
    private float timer = 0f;
    private Camera targetCam;

    public static void Create(Vector3 worldPos, int points)
    {
        GameObject go = new GameObject("FloatingScore");
        go.transform.position = worldPos + Vector3.up * 0.15f;

        TextMesh tm = go.AddComponent<TextMesh>();
        tm.text = points > 0 ? $"+{points}" : $"{points}";
        tm.fontSize = 44;
        tm.characterSize = 0.038f;
        tm.alignment = TextAlignment.Center;
        tm.anchor = TextAnchor.MiddleCenter;

        // Золотой для бонуса, голубой для обычного, красный для ловушки
        Color col;
        if (points >= 20)
        {
            col = new Color(1f, 0.85f, 0.1f, 1f); // Gold
        }
        else if (points > 0)
        {
            col = new Color(0.35f, 0.85f, 1f, 1f); // Cyan
        }
        else
        {
            col = new Color(1f, 0.25f, 0.25f, 1f); // Red
        }

        tm.color = col;

        FloatingScore fs = go.AddComponent<FloatingScore>();
        fs.textMesh = tm;
        fs.startColor = col;
    }

    private void Start()
    {
        targetCam = Camera.main;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        // Плавный подъем вверх
        transform.position += Vector3.up * (0.6f * Time.deltaTime);

        // Всегда разворачиваем текст к игроку (Billboard effect)
        if (targetCam == null)
        {
            targetCam = Camera.main;
        }
        if (targetCam != null)
        {
            transform.rotation = Quaternion.LookRotation(transform.position - targetCam.transform.position);
        }

        // Плавное затухание
        float alpha = Mathf.Clamp01(1f - (timer / lifetime));
        if (textMesh != null)
        {
            textMesh.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
        }

        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
