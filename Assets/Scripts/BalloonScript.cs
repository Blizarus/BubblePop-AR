using UnityEngine;

/// <summary>
/// Управляет поведением мыльного пузыря в AR-пространстве:
/// плавный подъем, физическое покачивание (wobble effect), тип пузыря и начисление очков.
/// </summary>
public class BalloonScript : MonoBehaviour
{
    public enum BubbleType
    {
        Standard,   // Обычный пузырь (+10 очков)
        Bonus,      // Золотой / бонусный (+25 очков)
        Trap        // Пузырь-ловушка (-15 очков)
    }

    [Header("Параметры пузыря")]
    [SerializeField] private BubbleType bubbleType = BubbleType.Standard;
    [SerializeField] private int pointValue = 10;
    [SerializeField] private float floatSpeed = 0.25f;
    [SerializeField] private float heightThreshold = 3.5f;

    [Header("Анимация покачивания")]
    [SerializeField] private float wobbleSpeed = 2.5f;
    [SerializeField] private float wobbleAmount = 0.08f;

    private float wobbleSeed;
    private bool isPopped = false;

    public int PointValue => pointValue;
    public BubbleType Type => bubbleType;
    public bool IsTrap => bubbleType == BubbleType.Trap;

    private void Awake()
    {
        // Случайный сдвиг фазы покачивания, чтобы пузыри двигались независимо
        wobbleSeed = Random.Range(0f, 100f);

        // Автоопределение параметров по имени префаба (для полной совместимости)
        string lowerName = gameObject.name.ToLower();
        if (lowerName.Contains("balloon2") || lowerName.Contains("red") || lowerName.Contains("trap"))
        {
            bubbleType = BubbleType.Trap;
            pointValue = -15;
            floatSpeed = 0.32f;
        }
        else if (lowerName.Contains("balloon3") || lowerName.Contains("yellow") || lowerName.Contains("bonus") || lowerName.Contains("gold"))
        {
            bubbleType = BubbleType.Bonus;
            pointValue = 25;
            floatSpeed = 0.28f;
        }
        else
        {
            bubbleType = BubbleType.Standard;
            pointValue = 10;
            floatSpeed = 0.22f;
        }
    }

    private void Update()
    {
        if (isPopped) return;

        // Плавный подъем вверх
        transform.position += Vector3.up * (floatSpeed * Time.deltaTime);

        // Горизонтальное покачивание (эффект мыльного пузыря в воздухе)
        float wobbleX = Mathf.Sin((Time.time * wobbleSpeed) + wobbleSeed) * wobbleAmount * Time.deltaTime;
        float wobbleZ = Mathf.Cos((Time.time * (wobbleSpeed * 0.8f)) + wobbleSeed) * wobbleAmount * Time.deltaTime;
        transform.position += new Vector3(wobbleX, 0f, wobbleZ);

        // Физическое взаимодействие с реальным миром в AR:
        // Если пузырь касается обнаруженного реального пола или стола — он лопается
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit planeHit, 0.15f))
        {
            if (planeHit.collider != null && planeHit.collider.GetComponentInParent<UnityEngine.XR.ARFoundation.ARPlane>() != null)
            {
                Pop();
                return;
            }
        }

        // Удаление при превышении высоты
        if (transform.position.y > heightThreshold)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponentInParent<UnityEngine.XR.ARFoundation.ARPlane>() != null)
        {
            Pop();
        }
    }

    /// <summary>
    /// Вызывается при попадании выстрела по пузырю.
    /// </summary>
    public void Pop(GameObject effectPrefab = null)
    {
        if (isPopped) return;
        isPopped = true;

        if (effectPrefab != null)
        {
            Instantiate(effectPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
