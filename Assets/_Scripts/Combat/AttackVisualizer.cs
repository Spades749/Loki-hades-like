using System.Collections;
using UnityEngine;

namespace Loki.Combat.Visual
{
    public class AttackVisualizer : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField]
        [Tooltip("Active la visualisation des attaques")]
        private bool showAttackZones = true;

        [SerializeField]
        [Tooltip("Duree d'affichage de la zone")]
        private float displayDuration = 0.3f;

        [SerializeField]
        [Tooltip("Nombre de segments pour l'arc")]
        private int arcSegments = 30;

        [SerializeField]
        [Tooltip("Largeur des lignes")]
        private float lineWidth = 0.05f;

        [Header("Colors")]
        [SerializeField]
        [Tooltip("Couleur de l'attaque normale")]
        private Color normalAttackColor = new Color(1f, 0f, 0f, 0.8f);

        [SerializeField]
        [Tooltip("Couleur de l'attaque speciale")]
        private Color specialAttackColor = new Color(0f, 0.5f, 1f, 0.8f);

        [Header("Material")]
        [SerializeField]
        [Tooltip("Material pour les LineRenderers (utilise Sprites-Default si null)")]
        private Material lineMaterial;

        private GameObject visualContainer;
        private LineRenderer[] lineRenderers;

        private void Awake()
        {
            visualContainer = new GameObject("AttackZoneVisuals");
            visualContainer.transform.SetParent(transform);
            visualContainer.transform.localPosition = Vector3.zero;
            visualContainer.SetActive(false);

            CreateLineRenderers();
        }

        private void CreateLineRenderers()
        {
            lineRenderers = new LineRenderer[3];

            for (int i = 0; i < lineRenderers.Length; i++)
            {
                GameObject lineObj = new GameObject($"Line_{i}");
                lineObj.transform.SetParent(visualContainer.transform);
                lineObj.transform.localPosition = Vector3.zero;

                LineRenderer lr = lineObj.AddComponent<LineRenderer>();
                lr.startWidth = lineWidth;
                lr.endWidth = lineWidth;
                lr.useWorldSpace = true;
                lr.positionCount = 2;

                if (lineMaterial != null)
                {
                    lr.material = lineMaterial;
                }
                else
                {
                    lr.material = new Material(Shader.Find("Sprites/Default"));
                }

                lineRenderers[i] = lr;
            }
        }

        public void ShowAttackZone(Vector3 origin, Vector3 direction, float range, float angle, bool isSpecialAttack)
        {
            if (!showAttackZones) return;

            StopAllCoroutines();
            StartCoroutine(DisplayAttackZone(origin, direction, range, angle, isSpecialAttack, false));
        }

        public void ShowRectangleAttackZone(Vector3 origin, Vector3 direction, float length, float width, bool isSpecialAttack)
        {
            if (!showAttackZones) return;

            StopAllCoroutines();
            StartCoroutine(DisplayRectangleAttackZone(origin, direction, length, width, isSpecialAttack));
        }

        private IEnumerator DisplayAttackZone(Vector3 origin, Vector3 direction, float range, float angle, bool isSpecialAttack, bool isRectangle)
        {
            Color color = isSpecialAttack ? specialAttackColor : normalAttackColor;
            
            visualContainer.SetActive(true);
            DrawCone(origin, direction, range, angle, color);
            yield return new WaitForSeconds(displayDuration);

            visualContainer.SetActive(false);
        }

        private IEnumerator DisplayRectangleAttackZone(Vector3 origin, Vector3 direction, float length, float width, bool isSpecialAttack)
        {
            Color color = isSpecialAttack ? specialAttackColor : normalAttackColor;
            
            visualContainer.SetActive(true);
            DrawRectangle(origin, direction, length, width, color);
            yield return new WaitForSeconds(displayDuration);

            visualContainer.SetActive(false);
        }

        private void DrawCone(Vector3 origin, Vector3 direction, float range, float angle, Color color)
        {
            float halfAngle = angle / 2f;
            
            Vector3 leftBound = Quaternion.Euler(0, -halfAngle, 0) * direction;
            Vector3 rightBound = Quaternion.Euler(0, halfAngle, 0) * direction;
            
            lineRenderers[0].positionCount = 2;
            lineRenderers[0].SetPosition(0, origin);
            lineRenderers[0].SetPosition(1, origin + leftBound * range);
            lineRenderers[0].startColor = color;
            lineRenderers[0].endColor = color;
            
            lineRenderers[1].positionCount = 2;
            lineRenderers[1].SetPosition(0, origin);
            lineRenderers[1].SetPosition(1, origin + rightBound * range);
            lineRenderers[1].startColor = color;
            lineRenderers[1].endColor = color;
            
            lineRenderers[2].positionCount = arcSegments + 1;
            lineRenderers[2].startColor = color;
            lineRenderers[2].endColor = color;

            for (int i = 0; i <= arcSegments; i++)
            {
                float currentAngle = Mathf.Lerp(-halfAngle, halfAngle, (float)i / arcSegments);
                Vector3 rotatedDir = Quaternion.Euler(0, currentAngle, 0) * direction;
                Vector3 point = origin + rotatedDir * range;
                lineRenderers[2].SetPosition(i, point);
            }
        }

        private void DrawRectangle(Vector3 origin, Vector3 direction, float length, float width, Color color)
        {
            Vector3 forward = direction.normalized;
            Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
            
            Vector3 frontLeft = origin + forward * length - right * (width / 2f);
            Vector3 frontRight = origin + forward * length + right * (width / 2f);
            Vector3 backLeft = origin - right * (width / 2f);
            Vector3 backRight = origin + right * (width / 2f);

            lineRenderers[0].positionCount = 2;
            lineRenderers[0].SetPosition(0, backLeft);
            lineRenderers[0].SetPosition(1, frontLeft);
            lineRenderers[0].startColor = color;
            lineRenderers[0].endColor = color;

            lineRenderers[1].positionCount = 2;
            lineRenderers[1].SetPosition(0, backRight);
            lineRenderers[1].SetPosition(1, frontRight);
            lineRenderers[1].startColor = color;
            lineRenderers[1].endColor = color;

            lineRenderers[2].positionCount = 2;
            lineRenderers[2].SetPosition(0, frontLeft);
            lineRenderers[2].SetPosition(1, frontRight);
            lineRenderers[2].startColor = color;
            lineRenderers[2].endColor = color;
        }
        
        public void SetVisualizationEnabled(bool enabled)
        {
            showAttackZones = enabled;
            
            if (!enabled && visualContainer != null)
            {
                visualContainer.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (visualContainer != null)
            {
                Destroy(visualContainer);
            }
        }
    }
}