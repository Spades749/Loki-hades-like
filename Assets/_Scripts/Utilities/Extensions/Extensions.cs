using UnityEngine;

namespace _Scripts.Utilities.Extensions
{
    public static class TransformExtensions
    {
        public static void ResetTransform(this Transform transform)
        {
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
        }
        
        public static void ResetPosition(this Transform transform)
        {
            transform.localPosition = Vector3.zero;
        }
        
        public static void ResetRotation(this Transform transform)
        {
            transform.localRotation = Quaternion.identity;
        }
        
        public static void ResetScale(this Transform transform)
        {
            transform.localScale = Vector3.one;
        }
        
        public static void SetPositionX(this Transform transform, float x)
        {
            Vector3 pos = transform.position;
            pos.x = x;
            transform.position = pos;
        }
        
        public static void SetPositionY(this Transform transform, float y)
        {
            Vector3 pos = transform.position;
            pos.y = y;
            transform.position = pos;
        }
        
        public static void SetPositionZ(this Transform transform, float z)
        {
            Vector3 pos = transform.position;
            pos.z = z;
            transform.position = pos;
        }
        
        public static Transform[] FindChildrenWithTag(this Transform transform, string tag)
        {
            System.Collections.Generic.List<Transform> children = new System.Collections.Generic.List<Transform>();

            foreach (Transform child in transform)
            {
                if (child.CompareTag(tag))
                {
                    children.Add(child);
                }
            }

            return children.ToArray();
        }
        
        public static void DestroyAllChildren(this Transform transform)
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Object.Destroy(transform.GetChild(i).gameObject);
            }
        }
    }
    
    public static class Vector3Extensions
    {
        public static Vector3 WithX(this Vector3 vector, float x)
        {
            return new Vector3(x, vector.y, vector.z);
        }
        
        public static Vector3 WithY(this Vector3 vector, float y)
        {
            return new Vector3(vector.x, y, vector.z);
        }

        public static Vector3 WithZ(this Vector3 vector, float z)
        {
            return new Vector3(vector.x, vector.y, z);
        }
        
        public static Vector3 Flatten(this Vector3 vector)
        {
            return new Vector3(vector.x, 0f, vector.z);
        }
        
        public static Vector3 HorizontalDirection(this Vector3 from, Vector3 to)
        {
            Vector3 direction = to - from;
            direction.y = 0f;
            return direction.normalized;
        }

        public static bool Approximately(this Vector3 vector, Vector3 other, float tolerance = 0.01f)
        {
            return Vector3.Distance(vector, other) < tolerance;
        }
        
        public static Vector3 ClampMagnitude(this Vector3 vector, float maxMagnitude)
        {
            return Vector3.ClampMagnitude(vector, maxMagnitude);
        }
    }
    
    public static class LayerMaskExtensions
    {
        public static bool Contains(this LayerMask mask, int layer)
        {
            return (mask.value & (1 << layer)) != 0;
        }
    }
    
    public static class NumberExtensions
    {
        public static float Remap(this float value, float fromMin, float fromMax, float toMin, float toMax)
        {
            return (value - fromMin) / (fromMax - fromMin) * (toMax - toMin) + toMin;
        }
        
        public static bool IsBetween(this float value, float min, float max)
        {
            return value >= min && value <= max;
        }
        
        public static bool IsBetween(this int value, int min, int max)
        {
            return value >= min && value <= max;
        }
    }
}