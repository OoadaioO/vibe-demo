using UnityEngine;
using System.Collections.Generic;

namespace VibeDemo.Environment
{
    public class InfiniteBackground : MonoBehaviour
    {
        [Header("背景设置")]
        [SerializeField] private GameObject tilePrefab;
        [SerializeField] private float tileSize = 10.24f;
        [SerializeField] private int gridRadius = 2;

        [Header("跟随目标")]
        [SerializeField] private Transform target;

        private Dictionary<Vector2Int, GameObject> activeTiles = new Dictionary<Vector2Int, GameObject>();
        private Vector2Int currentGridPosition;

        private void Start()
        {
            if (target == null)
            {
                GameObject player = GameObject.Find("Player");
                if (player != null)
                    target = player.transform;
            }

            UpdateTiles();
        }

        private void Update()
        {
            if (target == null)
                return;

            Vector2Int newGridPosition = GetGridPosition(target.position);

            if (newGridPosition != currentGridPosition)
            {
                currentGridPosition = newGridPosition;
                UpdateTiles();
            }
        }

        private Vector2Int GetGridPosition(Vector3 worldPosition)
        {
            int x = Mathf.FloorToInt(worldPosition.x / tileSize);
            int y = Mathf.FloorToInt(worldPosition.y / tileSize);
            return new Vector2Int(x, y);
        }

        private void UpdateTiles()
        {
            HashSet<Vector2Int> requiredTiles = new HashSet<Vector2Int>();

            for (int x = -gridRadius; x <= gridRadius; x++)
            {
                for (int y = -gridRadius; y <= gridRadius; y++)
                {
                    Vector2Int gridPos = currentGridPosition + new Vector2Int(x, y);
                    requiredTiles.Add(gridPos);

                    if (!activeTiles.ContainsKey(gridPos))
                    {
                        CreateTile(gridPos);
                    }
                }
            }

            List<Vector2Int> tilesToRemove = new List<Vector2Int>();
            foreach (var kvp in activeTiles)
            {
                if (!requiredTiles.Contains(kvp.Key))
                {
                    tilesToRemove.Add(kvp.Key);
                }
            }

            foreach (var gridPos in tilesToRemove)
            {
                RemoveTile(gridPos);
            }
        }

        private void CreateTile(Vector2Int gridPosition)
        {
            if (tilePrefab == null)
                return;

            Vector3 worldPosition = new Vector3(
                gridPosition.x * tileSize + tileSize / 2f,
                gridPosition.y * tileSize + tileSize / 2f,
                0
            );

            GameObject tile = Instantiate(tilePrefab, worldPosition, Quaternion.identity, transform);
            tile.name = $"Tile_{gridPosition.x}_{gridPosition.y}";
            activeTiles[gridPosition] = tile;
        }

        private void RemoveTile(Vector2Int gridPosition)
        {
            if (activeTiles.TryGetValue(gridPosition, out GameObject tile))
            {
                Destroy(tile);
                activeTiles.Remove(gridPosition);
            }
        }
    }
}
