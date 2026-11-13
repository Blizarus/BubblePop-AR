using UnityEngine;
using UnityEngine.XR.ARFoundation;

/// <summary>
/// Управляет сбросом AR-окружения и перезапуском игрового раунда.
/// </summary>
public class ResetPlane : MonoBehaviour
{
    [SerializeField] private ARSession arSession;

    private void Start()
    {
        if (arSession == null)
        {
            arSession = FindObjectOfType<ARSession>();
        }
    }

    /// <summary>
    /// Вызывается по кнопке "RESET" в интерфейсе.
    /// Перезапускает отслеживание плоскостей AR и начинает новый игровой раунд.
    /// </summary>
    public void ResetARSession()
    {
        // 1. Сброс трекинга AR Foundation
        if (arSession == null)
        {
            arSession = FindObjectOfType<ARSession>();
        }

        if (arSession != null)
        {
            arSession.Reset();
        }

        // 2. Очистка старых пузырей на сцене
        SpawnScript spawner = FindObjectOfType<SpawnScript>();
        if (spawner != null)
        {
            spawner.ClearAllBubbles();
        }

        // 3. Сброс таймера и очков
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.RestartGame();
        }
    }
}
