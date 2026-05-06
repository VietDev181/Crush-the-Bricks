using UnityEngine;

public class TimingBarView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform indicator;
    [SerializeField] private Transform leftEdge;
    [SerializeField] private Transform rightEdge;

    [Header("Speed (world units / second)")]
    [SerializeField] private float baseSpeed = 4f;
    [SerializeField] private float speedPerPoint = 0.15f;
    [SerializeField] private float maxSpeed = 18f;

    [Header("Target zone width (world units)")]
    [SerializeField] private float baseZoneWidth = 1.5f;
    [SerializeField] private float zoneShrinkPerPoint = 0.04f;
    [SerializeField] private float minZoneWidth = 0.25f;

    [Header("Target zone visual")]
    [SerializeField] private float zoneHeight = 0.5f;
    [SerializeField] private Color zoneColor = new Color(0f, 1f, 0.3f, 0.55f);
    [SerializeField] private int zoneSortingOrder = -1;
    [SerializeField] private string zoneSortingLayer = "Default";

    private Transform targetZone;
    private SpriteRenderer zoneRenderer;

    private float minX;
    private float maxX;
    private float currentSpeed;
    private float currentZoneWidth;
    private float currentX;
    private int direction = 1;
    private bool active;

    private void Awake()
    {
        if (leftEdge != null) minX = leftEdge.position.x;
        if (rightEdge != null) maxX = rightEdge.position.x;
        currentZoneWidth = baseZoneWidth;
        CreateTargetZone();
    }

    private void CreateTargetZone()
    {
        GameObject obj = new GameObject("TargetZone");
        targetZone = obj.transform;
        targetZone.SetParent(transform, false);
        targetZone.localPosition = Vector3.zero;

        zoneRenderer = obj.AddComponent<SpriteRenderer>();
        zoneRenderer.sprite = BuildWhiteSprite();
        zoneRenderer.color = zoneColor;
        zoneRenderer.sortingLayerName = zoneSortingLayer;
        zoneRenderer.sortingOrder = zoneSortingOrder;

        targetZone.localScale = new Vector3(baseZoneWidth, zoneHeight, 1f);
    }

    private static Sprite BuildWhiteSprite()
    {
        Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, Color.white);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.Apply();
        return Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
    }

    public void Activate(int score)
    {
        ApplyDifficulty(score);
        RandomizeTargetZonePosition();
        currentX = minX;
        direction = 1;
        UpdateIndicatorPosition();
        active = true;
    }

    public void Deactivate()
    {
        active = false;
    }

    public bool IsInTargetZone()
    {
        if (targetZone == null) return false;
        float halfWidth = currentZoneWidth * 0.5f;
        return Mathf.Abs(currentX - targetZone.position.x) <= halfWidth;
    }

    private void Update()
    {
        if (!active) return;

        currentX += direction * currentSpeed * Time.deltaTime;

        if (currentX >= maxX)
        {
            currentX = maxX;
            direction = -1;
        }
        else if (currentX <= minX)
        {
            currentX = minX;
            direction = 1;
        }

        UpdateIndicatorPosition();
    }

    private void UpdateIndicatorPosition()
    {
        if (indicator == null) return;
        Vector3 p = indicator.position;
        indicator.position = new Vector3(currentX, p.y, p.z);
    }

    private void RandomizeTargetZonePosition()
    {
        if (targetZone == null) return;
        float halfWidth = currentZoneWidth * 0.5f;
        float randomX = Random.Range(minX + halfWidth, maxX - halfWidth);
        Vector3 p = targetZone.position;
        targetZone.position = new Vector3(randomX, p.y, p.z);
    }

    private void ApplyDifficulty(int score)
    {
        currentSpeed = Mathf.Min(baseSpeed + speedPerPoint * score, maxSpeed);
        currentZoneWidth = Mathf.Max(baseZoneWidth - zoneShrinkPerPoint * score, minZoneWidth);

        if (targetZone != null)
        {
            targetZone.localScale = new Vector3(currentZoneWidth, zoneHeight, 1f);
        }
    }
}
