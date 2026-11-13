using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Управляет прицеливанием и стрельбой/лопанием мыльных пузырей в AR:
/// поддерживает выстрел по прицелу (кнопка Shoot) и прямой тап по экрану (Screen Touch).
/// </summary>
public class ShootScript : MonoBehaviour
{
    [Header("Ссылки")]
    public GameObject arCamera;
    public GameObject smoke; // Префаб эффекта лопания (частицы/звук)

    [Header("Настройки")]
    [SerializeField] private float maxRaycastDistance = 20f;
    [SerializeField] private bool enableDirectTouch = true;

    private Camera camComponent;

    private void Start()
    {
        if (arCamera != null)
        {
            camComponent = arCamera.GetComponent<Camera>();
        }
        if (camComponent == null)
        {
            camComponent = Camera.main;
        }
    }

    private void Update()
    {
        // Поддержка прямого тапа по пузырю на экране смартфона
        if (enableDirectTouch && Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                // Не стреляем, если палец нажат на элемент UI (кнопку и т.д.)
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                {
                    return;
                }

                if (camComponent != null)
                {
                    Ray ray = camComponent.ScreenPointToRay(touch.position);
                    ProcessRaycast(ray);
                }
            }
        }
    }

    /// <summary>
    /// Вызывается кнопкой "Выстрел" на UI по центру прицела.
    /// </summary>
    public void Shoot()
    {
        if (camComponent == null && arCamera != null)
        {
            camComponent = arCamera.GetComponent<Camera>();
        }

        Vector3 origin = arCamera != null ? arCamera.transform.position : transform.position;
        Vector3 direction = arCamera != null ? arCamera.transform.forward : transform.forward;

        Ray ray = new Ray(origin, direction);
        ProcessRaycast(ray);
    }

    private void ProcessRaycast(Ray ray)
    {
        // Если раунд завершен, новые пузыри лопать нельзя
        if (ScoreManager.instance != null && ScoreManager.instance.IsGameOver)
        {
            return;
        }

        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, maxRaycastDistance))
        {
            // Поиск компонента пузыря (на коллайдере или родительском объекте)
            BalloonScript bubble = hit.collider.GetComponentInParent<BalloonScript>();

            if (bubble != null)
            {
                // Начисление очков с учетом типа пузыря
                if (ScoreManager.instance != null)
                {
                    ScoreManager.instance.AddScore(bubble.PointValue);
                }

                // Эффект лопания и уничтожение
                bubble.Pop(smoke);
            }
        }
    }
}
