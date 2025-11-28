using System.Collections.Generic;
using UnityEngine;

namespace _Scripts.Utilities.ObjectPooling
{
    public class ObjectPool<T> where T : Component
    {
        private T prefab;
        private Queue<T> pool;
        private Transform parentTransform;
        private int initialSize;
        
        public ObjectPool(T prefab, int initialSize = 10, Transform parent = null)
        {
            this.prefab = prefab;
            this.initialSize = initialSize;
            this.parentTransform = parent;
            this.pool = new Queue<T>();

            for (int i = 0; i < initialSize; i++)
            {
                CreateNewObject();
            }
        }
        
        private T CreateNewObject()
        {
            T obj = Object.Instantiate(prefab, parentTransform);
            obj.gameObject.SetActive(false);
            pool.Enqueue(obj);
            return obj;
        }
        
        public T Get()
        {
            T obj;

            if (pool.Count > 0)
            {
                obj = pool.Dequeue();
            }
            else
            {
                obj = CreateNewObject();
                obj = pool.Dequeue();
            }

            obj.gameObject.SetActive(true);
            return obj;
        }
        
        public T Get(Vector3 position, Quaternion rotation)
        {
            T obj = Get();
            obj.transform.position = position;
            obj.transform.rotation = rotation;
            return obj;
        }
        
        public void Return(T obj)
        {
            if (obj == null) return;

            obj.gameObject.SetActive(false);
            pool.Enqueue(obj);
        }
        
        public void ReturnAfterDelay(T obj, float delay, MonoBehaviour coroutineRunner)
        {
            if (obj == null || coroutineRunner == null) return;

            coroutineRunner.StartCoroutine(ReturnAfterDelayCoroutine(obj, delay));
        }

        private System.Collections.IEnumerator ReturnAfterDelayCoroutine(T obj, float delay)
        {
            yield return new WaitForSeconds(delay);
            Return(obj);
        }

        public int AvailableCount => pool.Count;
        
        public void Clear()
        {
            while (pool.Count > 0)
            {
                T obj = pool.Dequeue();
                if (obj != null)
                {
                    Object.Destroy(obj.gameObject);
                }
            }
        }
    }
}