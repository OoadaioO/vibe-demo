using UnityEngine;
using System.Collections;

namespace VibeDemo.Enemy
{
    /// <summary>
    /// 敌人生成器 - 在屏幕外围生成敌人，随时间增强
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        [Header("生成设置")]
        [SerializeField] private GameObject enemyPrefab;
        [SerializeField] private float initialSpawnInterval = 2f;
        [SerializeField] private float minSpawnInterval = 0.3f;
        [SerializeField] private float spawnIntervalDecreaseRate = 0.99f;
        
        [Header("生成区域")]
        [SerializeField] private float spawnDistance = 12f; // 距离摄像机的生成距离
        [SerializeField] private UnityEngine.Camera mainCamera;
        
        [Header("难度提升")]
        [SerializeField] private float difficultyIncreaseInterval = 30f; // 每30秒提升难度
        [SerializeField] private float difficultyMultiplier = 1.1f; // 每次提升10%
        
        private float currentSpawnInterval;
        private float spawnTimer;
        private float currentDifficulty = 1f;
        private float difficultyTimer;
        private bool isSpawning = true;
        
        private void Awake()
        {
            if (mainCamera == null)
            {
                mainCamera = UnityEngine.Camera.main;
            }
        }
        
        private void Start()
        {
            currentSpawnInterval = initialSpawnInterval;
            spawnTimer = 0f;
            difficultyTimer = 0f;
            
            if (enemyPrefab == null)
            {
                Debug.LogError("EnemySpawner: 未设置敌人预制体！");
                enabled = false;
            }
        }
        
        private void Update()
        {
            if (!isSpawning) return;
            
            // 生成计时器
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= currentSpawnInterval)
            {
                SpawnEnemy();
                spawnTimer = 0f;
                
                // 逐渐减少生成间隔（增加生成频率）
                currentSpawnInterval = Mathf.Max(minSpawnInterval, currentSpawnInterval * spawnIntervalDecreaseRate);
            }
            
            // 难度提升计时器
            difficultyTimer += Time.deltaTime;
            if (difficultyTimer >= difficultyIncreaseInterval)
            {
                IncreaseDifficulty();
                difficultyTimer = 0f;
            }
        }
        
        /// <summary>
        /// 生成一个敌人
        /// </summary>
        private void SpawnEnemy()
        {
            Vector2 spawnPosition = GetRandomSpawnPosition();
            GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

            // 设置敌人难度
            EnemyBase enemyBase = enemy.GetComponent<EnemyBase>();
            if (enemyBase != null)
            {
                enemyBase.SetDifficulty(currentDifficulty);
            }
        }
        
        /// <summary>
        /// 获取随机生成位置（屏幕外围）
        /// </summary>
        private Vector2 GetRandomSpawnPosition()
        {
            if (mainCamera == null) return Vector2.zero;
            
            // 获取摄像机位置
            Vector3 cameraPos = mainCamera.transform.position;
            
            // 随机选择一个边（上下左右）
            int side = Random.Range(0, 4);
            Vector2 spawnPos = Vector2.zero;
            
            switch (side)
            {
                case 0: // 上方
                    spawnPos = new Vector2(
                        cameraPos.x + Random.Range(-spawnDistance, spawnDistance),
                        cameraPos.y + spawnDistance
                    );
                    break;
                case 1: // 下方
                    spawnPos = new Vector2(
                        cameraPos.x + Random.Range(-spawnDistance, spawnDistance),
                        cameraPos.y - spawnDistance
                    );
                    break;
                case 2: // 左侧
                    spawnPos = new Vector2(
                        cameraPos.x - spawnDistance,
                        cameraPos.y + Random.Range(-spawnDistance, spawnDistance)
                    );
                    break;
                case 3: // 右侧
                    spawnPos = new Vector2(
                        cameraPos.x + spawnDistance,
                        cameraPos.y + Random.Range(-spawnDistance, spawnDistance)
                    );
                    break;
            }
            
            return spawnPos;
        }
        
        /// <summary>
        /// 提升难度
        /// </summary>
        private void IncreaseDifficulty()
        {
            currentDifficulty *= difficultyMultiplier;
            Debug.Log($"难度提升！当前难度倍数: {currentDifficulty:F2}");
        }
        
        /// <summary>
        /// 开始生成
        /// </summary>
        public void StartSpawning()
        {
            isSpawning = true;
        }
        
        /// <summary>
        /// 停止生成
        /// </summary>
        public void StopSpawning()
        {
            isSpawning = false;
        }
        
        /// <summary>
        /// 重置生成器
        /// </summary>
        public void ResetSpawner()
        {
            currentSpawnInterval = initialSpawnInterval;
            currentDifficulty = 1f;
            spawnTimer = 0f;
            difficultyTimer = 0f;
        }
    }
}
