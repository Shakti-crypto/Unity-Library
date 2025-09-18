namespace Shakti.Core
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;


    public class ObjectPool : Singleton<ObjectPool>
    {

        [System.Serializable]
        public class Pool
        {
            public string tag;
            public int startingAmount;
            public GameObject prefab;
            public Queue<GameObject> objectPool;
        }

        public Dictionary<string, Pool> poolDictionary = new Dictionary<string, Pool>();
        public List<Pool> pools = new List<Pool>();

        public void SpawnPoolObjectsAtStart()
        {
            foreach (Pool pool in pools)
            {
                SetupObjectPool(pool);
            }
        }

        private void SetupObjectPool(Pool pool)
        {
            if (poolDictionary.ContainsKey(pool.tag))
            {
                return;
            }
            poolDictionary.Add(pool.tag, pool);
            Queue<GameObject> objectPool = new Queue<GameObject>();
            pool.objectPool = objectPool;

            GameObject parentObject = new GameObject(pool.tag);
            parentObject.transform.parent = transform;

            for (int i = 0; i < pool.startingAmount; i++)
            {
                AddObjectToPool(pool.tag);
            }
        }

        private void AddObjectToPool(string tag)
        {
            Pool pool = poolDictionary[tag];
            GameObject temp = Instantiate(pool.prefab);
            if (!temp.TryGetComponent(out RectTransform rectTransform))
            {
                temp.transform.parent = transform;
            }

            temp.SetActive(false);

            pool.objectPool.Enqueue(temp);
        }

        public GameObject GetPooledObject(string tag)
        {
            if (!poolDictionary.ContainsKey(tag))
            {
                return null;
            }
            if (poolDictionary[tag].objectPool.Count == 0)
            {
                AddObjectToPool(tag);
            }

            return poolDictionary[tag].objectPool.Dequeue();
        }

        public void AddObjectBackToPool(GameObject gameObject, string objectPoolTag)
        {
            poolDictionary[objectPoolTag].objectPool.Enqueue(gameObject);
            gameObject.SetActive(false);
        }

    }



}