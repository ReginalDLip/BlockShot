using UnityEngine;

public class ArenaSpawner : MonoBehaviour
{
    [Header("References")]
    public GameObject hardBlockPrefab;
    public GameObject weakBlockPrefab;

    [Header("Dynamic Settings (Diatur GameManager)")]
    public float currentSpawnInterval = 2f;
    public float currentMoveSpeed = 5f;
    public float currentWeakChance = 0.5f;
    
    [Header("Arena Config")]
    public Vector2 arenaSize = new Vector2(22, 12);
    public float blockSize = 1f;

    private float timer;

    void Update()
    {
       
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            SpawnWallLine();
            timer = currentSpawnInterval; 
        }
    }

    void SpawnWallLine()
    {
        
        int randomSide = Random.Range(0, 4);
        GameObject lineContainer = new GameObject("EnemyLine");
        lineContainer.transform.position = transform.position;
        
       
        WallMover mover = lineContainer.AddComponent<WallMover>();
        mover.speed = currentMoveSpeed;
        Vector3 startOffset = Vector3.zero;
        int blockCount = 0;
        bool isHorizontalLine = false;
        float halfWidth = arenaSize.x / 2f;
        float halfHeight = arenaSize.y / 2f;

        switch (randomSide)
        {
            case 0: // Atas
                startOffset = new Vector3(0, halfHeight + 1, 0);
                mover.moveDirection = Vector3.down;
                blockCount = Mathf.CeilToInt(arenaSize.x / blockSize);
                isHorizontalLine = true;
                break;
            case 1: // Bawah
                startOffset = new Vector3(0, -halfHeight - 1, 0);
                mover.moveDirection = Vector3.up;
                blockCount = Mathf.CeilToInt(arenaSize.x / blockSize);
                isHorizontalLine = true;
                break;
            case 2: // Kiri
                startOffset = new Vector3(-halfWidth - 1, 0, 0);
                mover.moveDirection = Vector3.right;
                blockCount = Mathf.CeilToInt(arenaSize.y / blockSize);
                isHorizontalLine = false;
                break;
            case 3: // Kanan
                startOffset = new Vector3(halfWidth + 1, 0, 0);
                mover.moveDirection = Vector3.left;
                blockCount = Mathf.CeilToInt(arenaSize.y / blockSize);
                isHorizontalLine = false;
                break;
        }

        lineContainer.transform.position += startOffset;
        GenerateBlocks(lineContainer.transform, blockCount, isHorizontalLine);
    }

    void GenerateBlocks(Transform parent, int count, bool horizontal)
    {
        float startPos = -(count * blockSize) / 2f + (blockSize / 2f);
        for (int i = 0; i < count; i++)
        {
            Vector3 localPos = horizontal ? new Vector3(startPos + (i * blockSize), 0, 0) : new Vector3(0, startPos + (i * blockSize), 0);
            GameObject prefab = (Random.value < currentWeakChance) ? weakBlockPrefab : hardBlockPrefab;

            GameObject block = Instantiate(prefab, parent);
            block.transform.localPosition = localPos;
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, new Vector3(arenaSize.x, arenaSize.y, 0));
    }
}