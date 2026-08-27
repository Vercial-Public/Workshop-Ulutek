using System.Collections.Generic;
using UnityEngine;

namespace Workshop
{
    public class ObjectPool : MonoBehaviour
    {
        private readonly Dictionary<GameObject, Stack<GameObject>> _havuzlar =
            new Dictionary<GameObject, Stack<GameObject>>();

        private readonly Dictionary<GameObject, GameObject> _kaynakPrefab =
            new Dictionary<GameObject, GameObject>();

        public GameObject Get(GameObject prefab)
        {
            if (!_havuzlar.TryGetValue(prefab, out Stack<GameObject> yigin))
            {
                yigin = new Stack<GameObject>();
                _havuzlar.Add(prefab, yigin);
            }

            GameObject kopya;
            if (yigin.Count > 0)
            {
                kopya = yigin.Pop();
            }
            else
            {
                kopya = Instantiate(prefab, transform);
                _kaynakPrefab.Add(kopya, prefab);
            }

            kopya.SetActive(true);
            return kopya;
        }

        public void Release(GameObject kopya)
        {
            if (!_kaynakPrefab.TryGetValue(kopya, out GameObject prefab))
            {
                Destroy(kopya);
                return;
            }

            kopya.SetActive(false);
            _havuzlar[prefab].Push(kopya);
        }
    }
}
