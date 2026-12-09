using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [System.Serializable]
    public class PoolConfig
    {
        public string poolName;
        public GameObject prefab;
        public int initialSize = 15;
        public bool expandable = true;
    }

    public static ObjectPool Instance { get; private set; }

    [SerializeField] private List<PoolConfig> pools = new List<PoolConfig>();

    private readonly Dictionary<GameObject, Queue<GameObject>> availableByPrefab = new Dictionary<GameObject, Queue<GameObject>>();
    private readonly Dictionary<GameObject, GameObject> instanceToPrefab = new Dictionary<GameObject, GameObject>();
    private readonly Dictionary<GameObject, Transform> parentsByPrefab = new Dictionary<GameObject, Transform>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        InitializePools();
    }

    private void InitializePools()
    {
        foreach (var config in pools)
        {
            if (config.prefab == null) continue;

            if (!availableByPrefab.ContainsKey(config.prefab))
            {
                availableByPrefab[config.prefab] = new Queue<GameObject>();

                GameObject containerObj = new GameObject(string.IsNullOrEmpty(config.poolName)
                    ? $"Pool_{config.prefab.name}"
                    : config.poolName);
                containerObj.transform.SetParent(transform);
                parentsByPrefab[config.prefab] = containerObj.transform;
            }

            for (int i = 0; i < config.initialSize; i++)
            {
                GameObject obj = CreateNewInstance(config.prefab, parentsByPrefab[config.prefab]);
                obj.SetActive(false);
                availableByPrefab[config.prefab].Enqueue(obj);
            }
        }
    }

    private GameObject CreateNewInstance(GameObject prefab, Transform parent)
    {
        GameObject instance = Instantiate(prefab, parent);
        instanceToPrefab[instance] = prefab;
        return instance;
    }

    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null) return null;

        if (!availableByPrefab.ContainsKey(prefab))
        {
            availableByPrefab[prefab] = new Queue<GameObject>();
            GameObject containerObj = new GameObject($"Pool_{prefab.name}");
            containerObj.transform.SetParent(transform);
            parentsByPrefab[prefab] = containerObj.transform;
        }

        Queue<GameObject> queue = availableByPrefab[prefab];
        GameObject obj = null;

        while (queue.Count > 0 && obj == null)
        {
            obj = queue.Dequeue();
        }

        if (obj == null)
        {
            obj = CreateNewInstance(prefab, parentsByPrefab[prefab]);
        }

        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
        return obj;
    }

    public void ReturnToPool(GameObject instance)
    {
        if (instance == null) return;

        if (instanceToPrefab.TryGetValue(instance, out GameObject prefab) &&
            availableByPrefab.TryGetValue(prefab, out Queue<GameObject> queue))
        {
            instance.SetActive(false);
            instance.transform.SetParent(parentsByPrefab[prefab]);
            queue.Enqueue(instance);
        }
        else
        {
            instance.SetActive(false);
            Destroy(instance);
        }
    }
}