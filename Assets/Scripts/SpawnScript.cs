using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Управляет генерацией (спавном) мыльных пузырей вокруг пользователя в AR:
/// контролирует лимит одновременных объектов, частоту спавна и позиционирование.
/// </summary>
public class SpawnScript : MonoBehaviour
{
    [Header("Префабы пузырей")]
    public GameObject[] balloons;

    [Header("Границы генерации (относительно игрока)")]
    public float minX = -2.5f;
    public float maxX = 2.5f;
    public float minY = -0.5f;
    public float maxY = 0.5f;
    public float minZ = 1.0f;
    public float maxZ = 3.5f;

    [Header("Ограничения")]
    [SerializeField] private int maxActiveBubbles = 10;
    [SerializeField] private float minSpawnInterval = 1.0f;
    [SerializeField] private float maxSpawnInterval = 2.2f;

    private readonly List<GameObject> activeBubbles = new List<GameObject>();
    private Camera mainCam;
    private Coroutine spawnCoroutine;

    private void Start()
    {
        mainCam = Camera.main;
        spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(1.5f);

        while (true)
        {
            // Очищаем список от уже уничтоженных или лопнувших объектов
            activeBubbles.RemoveAll(item => item == null);

            // Спавним, только если раунд активен и не превышен лимит
            bool canSpawn = (ScoreManager.instance == null || !ScoreManager.instance.IsGameOver) 
                            && activeBubbles.Count < maxActiveBubbles
                            && balloons != null && balloons.Length > 0;

            if (canSpawn)
            {
                SpawnRandomBubble();
            }

            float delay = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(delay);
        }
    }

    private void SpawnRandomBubble()
    {
        int randomIndex = Random.Range(0, balloons.Length);
        GameObject prefab = balloons[randomIndex];

        if (prefab == null) return;

        // Позиция спавна рассчитывается относительно позиции камеры в AR
        Vector3 origin = (mainCam != null) ? mainCam.transform.position : transform.position;

        // Случайное смещение
        float offsetX = Random.Range(minX, maxX);
        float offsetY = Random.Range(minY, maxY);
        float offsetZ = Random.Range(minZ, maxZ);

        // Если камера повернута, разворачиваем вектор спавна по направлению взгляда
        Vector3 localOffset = new Vector3(offsetX, offsetY, offsetZ);
        Vector3 spawnPos = (mainCam != null) 
            ? origin + (mainCam.transform.TransformDirection(localOffset))
            : origin + localOffset;

        GameObject newBubble = Instantiate(prefab, spawnPos, Quaternion.identity);
        activeBubbles.Add(newBubble);
    }

    /// <summary>
    /// Удаляет все текущие пузыри при перезапуске раунда.
    /// </summary>
    public void ClearAllBubbles()
    {
        foreach (var bubble in activeBubbles)
        {
            if (bubble != null)
            {
                Destroy(bubble);
            }
        }
        activeBubbles.Clear();
    }
}
