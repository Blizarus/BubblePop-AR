using UnityEngine;

/// <summary>
/// Управляет стрельбой и лопанием пузырей:
/// - Левый клик мыши / прямой тап на экране бьет прямо в пузырь под курсором;
/// - Пробел / кнопка Shoot стреляет по центральному прицелу;
/// - Зажатая правая кнопка мыши в редакторе Unity позволяет вращать камеру и осматриваться в 3D;
/// - Воспроизводит чистый звук лопания и гарантирует наличие AudioListener на камере.
/// </summary>
public class ShootScript : MonoBehaviour
{
    [Header("Ссылки")]
    public GameObject arCamera;
    public GameObject smoke; // Префаб эффекта лопания

    [Header("Звук лопания")]
    public AudioClip popSound;
    private AudioSource audioSource;

    [Header("Настройки")]
    [SerializeField] private float maxRaycastDistance = 25f;

    private Camera camComponent;

#if UNITY_EDITOR
    private float yaw = 0f;
    private float pitch = 0f;
#endif

    private void Start()
    {
        Camera cam = GetCamera();

        // 1. Гарантируем наличие AudioListener на камере игрока
        if (cam != null && cam.GetComponent<AudioListener>() == null)
        {
            cam.gameObject.AddComponent<AudioListener>();
        }

        // 2. Настраиваем AudioSource для воспроизведения чистого 2D-звука в динамики
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = 1.0f;

        // Если клип не назначен вручную, подхватываем из префаба smoke
        if (popSound == null && smoke != null)
        {
            AudioSource smokeAudio = smoke.GetComponent<AudioSource>();
            if (smokeAudio != null && smokeAudio.clip != null)
            {
                popSound = smokeAudio.clip;
            }
        }
    }

    private Camera GetCamera()
    {
        if (camComponent != null) return camComponent;
        if (arCamera != null) camComponent = arCamera.GetComponent<Camera>();
        if (camComponent == null) camComponent = Camera.main;
        if (camComponent == null) camComponent = FindObjectOfType<Camera>();
        return camComponent;
    }

    private void Update()
    {
        // 1. Прямой клик левой кнопкой мыши по пузырю на экране ПК
        if (Input.GetMouseButtonDown(0))
        {
            HandleScreenClick(Input.mousePosition);
        }

        // 2. Клавиша "Пробел" для выстрела по центральному прицелу на ПК
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }

        // 3. Прямой тап пальцем по пузырю на мобильном устройстве
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                HandleScreenClick(touch.position);
            }
        }
    }

#if UNITY_EDITOR
    private void LateUpdate()
    {
        // Управление в редакторе на ПК: зажми правую кнопку мыши, чтобы крутить камеру и искать пузыри вокруг!
        if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * 3f;
            pitch -= Input.GetAxis("Mouse Y") * 3f;
            pitch = Mathf.Clamp(pitch, -85f, 85f);

            Camera cam = GetCamera();
            if (cam != null)
            {
                cam.transform.eulerAngles = new Vector3(pitch, yaw, 0f);
            }
        }
    }
#endif

    private void HandleScreenClick(Vector3 screenPos)
    {
        Camera cam = GetCamera();
        if (cam == null) return;

        // 1. Стреляем лучом прямо туда, куда кликнули мышкой / нажали пальцем
        Ray ray = cam.ScreenPointToRay(screenPos);
        bool hit = ProcessRaycast(ray);

        // 2. Если кликнули в пустое место, стреляем также через центральный прицел
        if (!hit)
        {
            Vector3 origin = arCamera != null ? arCamera.transform.position : cam.transform.position;
            Vector3 direction = arCamera != null ? arCamera.transform.forward : cam.transform.forward;
            ProcessRaycast(new Ray(origin, direction));
        }
    }

    /// <summary>
    /// Вызывается кнопкой выстрела на UI
    /// </summary>
    public void Shoot()
    {
        Camera cam = GetCamera();
        if (cam == null) return;

        Vector3 origin = arCamera != null ? arCamera.transform.position : cam.transform.position;
        Vector3 direction = arCamera != null ? arCamera.transform.forward : cam.transform.forward;

        ProcessRaycast(new Ray(origin, direction));
    }

    private bool ProcessRaycast(Ray ray)
    {
        if (ScoreManager.instance != null && ScoreManager.instance.IsGameOver)
        {
            return false;
        }

        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, maxRaycastDistance))
        {
            BalloonScript bubble = hit.collider.GetComponentInParent<BalloonScript>();
            if (bubble != null)
            {
                // Начисляем очки
                if (ScoreManager.instance != null)
                {
                    ScoreManager.instance.AddScore(bubble.PointValue);
                }

                // Звук лопания
                PlayPopSound();

                // Всплывающие 3D-очки в воздухе
                FloatingScore.Create(bubble.transform.position, bubble.PointValue);

                // Тактильная виброотдача на смартфоне
                TriggerHaptic();

                // Эффект
                bubble.Pop(smoke);
                return true;
            }
        }
        return false;
    }

    private void PlayPopSound()
    {
        if (popSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(popSound);
        }
    }

    private void TriggerHaptic()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            Handheld.Vibrate();
        }
        catch { }
#endif
    }
}
