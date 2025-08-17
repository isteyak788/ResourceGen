using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New Resource", menuName = "Resource System/Resource Data", order = 1)]
public class ResourceData : ScriptableObject
{
    [Header("Resource Details")]
    public string resourceName;
    public Sprite icon;
    public float price;
    public float generationPerInterval;
    public int intervalDays;
    public float spacePerUnit;

    [Header("Expiration Settings")]
    [Tooltip("The number of days after which stock starts to expire if not moved.")]
    public int daysUntilExpiration = 90;
    [Tooltip("The amount of stock that expires per expiration interval.")]
    public float expireAmountPerInterval = 1f;
    [Tooltip("The number of in-game days in each expiration interval.")]
    public int expireIntervalDays = 1;
}
