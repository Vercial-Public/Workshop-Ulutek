using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Workshop
{
    [System.Serializable]
    public class SpawnEntry
    {
        [Tooltip("Dusecek prefab")]
        public GameObject prefab;

        [Tooltip("Secilme agirligi")]
        public float weight = 1f;

        [Tooltip("Listede gorunecek isim")]
        public string displayName = "Yeni Obje";
    }

    public class ObjectSpawner : MonoBehaviour
    {
        [Header("Objeler")]
        [Tooltip("Dusebilecek objeler ve agirliklari")]
        [SerializeField] private List<SpawnEntry> spawnableObjects = new List<SpawnEntry>();

        [Header("Uretim")]
        [Tooltip("Iki obje arasi sure (sn)")]
        [SerializeField] private float spawnInterval = 1.8f;

        [Tooltip("Dogma yuksekligi")]
        [SerializeField] private float spawnHeight = 7f;

        [Tooltip("Yatay aralik: -X ile +X")]
        [SerializeField] private float spawnRangeX = 4f;

        [Header("Referanslar")]
        [SerializeField] private ObjectPool objectPool;

        private void Start()
        {
            StartCoroutine(SpawnLoop());
        }

        // Spawn dongusu
        private IEnumerator SpawnLoop()
        {
            while (true)
            {
                GameManager oyun = GameManager.Instance;

                if (oyun != null && oyun.Durum != GameState.Oynaniyor)
                {
                    yield break;
                }

                BirObjeUret();

                float aralik = spawnInterval;
                if (oyun != null)
                {
                    aralik = Mathf.Max(oyun.MinSpawnInterval, spawnInterval * oyun.SpawnIntervalMultiplier);
                }

                yield return new WaitForSeconds(aralik);
            }
        }

        private void BirObjeUret()
        {
            SpawnEntry secilen = AgirlikliRastgeleSec();
            if (secilen == null || secilen.prefab == null || objectPool == null)
            {
                return;
            }

            GameObject obje = objectPool.Get(secilen.prefab);

            float x = Random.Range(-spawnRangeX, spawnRangeX);
            obje.transform.position = new Vector3(x, spawnHeight, 0f);

            obje.transform.rotation = Quaternion.identity;

            FallingObject dusen = obje.GetComponent<FallingObject>();
            if (dusen != null)
            {
                dusen.SpawnHazirla(objectPool);
            }
        }

        // Agirlikli rastgele secim
        private SpawnEntry AgirlikliRastgeleSec()
        {
            float toplamAgirlik = 0f;
            for (int i = 0; i < spawnableObjects.Count; i++)
            {
                if (spawnableObjects[i].weight > 0f)
                {
                    toplamAgirlik += spawnableObjects[i].weight;
                }
            }

            if (toplamAgirlik <= 0f)
            {
                return null;
            }

            float zar = Random.Range(0f, toplamAgirlik);
            float birikim = 0f;

            for (int i = 0; i < spawnableObjects.Count; i++)
            {
                if (spawnableObjects[i].weight <= 0f)
                {
                    continue;
                }

                birikim += spawnableObjects[i].weight;
                if (zar <= birikim)
                {
                    return spawnableObjects[i];
                }
            }

            return spawnableObjects[spawnableObjects.Count - 1];
        }
    }
}
