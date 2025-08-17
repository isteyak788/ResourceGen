using UnityEngine;

public enum ResourceCategory
{
    Grain,
    Fish,
    Meat,
    // Add more categories as needed
}

public class ResourceGen : MonoBehaviour
{
    [Header("Generator Settings")]
    public ResourceData resourceData;
    public ResourceCategory category;

    private int daysSinceLastGeneration = 0;
    private float currentStock = 0f; // Track how much resource is currently in the generator

    // Expiration variables
    private int daysStale = 0;
    private int daysSinceLastExpiration = 0;

    void Start()
    {
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.OnNewDay += OnNewDay;
        }
    }

    void OnDestroy()
    {
        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.OnNewDay -= OnNewDay;
        }
    }

    private void OnNewDay(int day, int month, int year)
    {
        daysSinceLastGeneration++;
        daysStale++;

        // Check for new resource generation
        if (daysSinceLastGeneration >= resourceData.intervalDays)
        {
            GenerateResource();
            FindAndDeliverToStorage();
            daysSinceLastGeneration = 0;
        }

        // Handle expiration
        if (daysStale >= resourceData.daysUntilExpiration)
        {
            daysSinceLastExpiration++;
            if (daysSinceLastExpiration >= resourceData.expireIntervalDays)
            {
                ExpireResource();
                daysSinceLastExpiration = 0;
            }
        }
    }

    private void GenerateResource()
    {
        // Add the new resources to the generator's internal stock
        currentStock += resourceData.generationPerInterval;
        Debug.Log($"{gameObject.name} generated {resourceData.generationPerInterval} units of {resourceData.resourceName}. Current stock: {currentStock}");
    }
    
    private void ExpireResource()
    {
        float expiredAmount = Mathf.Min(currentStock, resourceData.expireAmountPerInterval);
        currentStock -= expiredAmount;
        Debug.LogWarning($"Resource expired! Lost {expiredAmount} units of {resourceData.resourceName}. Remaining stock: {currentStock}");
    }

    private void FindAndDeliverToStorage()
    {
        if (currentStock <= 0) return;

        Collider[] colliders = Physics.OverlapSphere(transform.position, 5f);
        foreach (Collider collider in colliders)
        {
            Storage storage = collider.GetComponent<Storage>();
            if (storage != null && storage.category == this.category)
            {
                // Attempt to add the entire stock to it.
                float amountTransferred = storage.AddResource(resourceData, currentStock);

                // Update the generator's stock based on what was transferred
                currentStock -= amountTransferred;

                Debug.Log($"Transferred {amountTransferred} units of {resourceData.resourceName} to a storage. Remaining stock: {currentStock}");

                // If we successfully transferred something, reset the stale counter.
                if (amountTransferred > 0)
                {
                    daysStale = 0;
                    return; // Stop after finding one storage
                }
            }
        }
    }
}
