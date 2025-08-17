using UnityEngine;
using System.Collections.Generic;

public class Storage : MonoBehaviour
{
    [Header("Storage Settings")]
    [Tooltip("Defines which type of resources this storage can hold.")]
    public ResourceCategory category;

    [Tooltip("The total space available in this storage.")]
    public float storageSpaceLimit;
    
    [Header("Trigger Zone")]
    [Tooltip("The collider that defines the area for collecting resources.")]
    public Collider triggerZoneCollider;

    [Header("Current State (Exposed for Debugging)")]
    [Tooltip("The current amount of resources stored.")]
    public float currentlyStoredAmount = 0f;

    [Tooltip("The total space currently occupied.")]
    public float currentOccupiedSpace = 0f;

    private Dictionary<ResourceData, float> storedResources = new Dictionary<ResourceData, float>();

    void Awake()
    {
        // Ensure the assigned collider is a trigger
        if (triggerZoneCollider != null)
        {
            triggerZoneCollider.isTrigger = true;
        }
        else
        {
            Debug.LogError("Storage script requires a Trigger Zone Collider to be assigned and set as a trigger.");
            this.enabled = false;
        }
    }

    /// <summary>
    /// Attempts to add a specific resource to the storage.
    /// </summary>
    /// <param name="resource">The ResourceData of the resource to add.</param>
    /// <param name="amount">The amount of the resource to add.</param>
    /// <returns>The amount of resource that was successfully added.</returns>
    public float AddResource(ResourceData resource, float amount)
    {
        if (resource == null) return 0;
        if (resource.spacePerUnit <= 0)
        {
            Debug.LogWarning("Resource has zero or negative space per unit. Cannot store.");
            return 0;
        }

        float spaceNeeded = amount * resource.spacePerUnit;
        float remainingSpace = storageSpaceLimit - currentOccupiedSpace;

        float amountToAdd = 0;
        if (spaceNeeded <= remainingSpace)
        {
            amountToAdd = amount;
        }
        else
        {
            amountToAdd = remainingSpace / resource.spacePerUnit;
        }

        if (amountToAdd > 0)
        {
            if (storedResources.ContainsKey(resource))
            {
                storedResources[resource] += amountToAdd;
            }
            else
            {
                storedResources.Add(resource, amountToAdd);
            }
            currentlyStoredAmount += amountToAdd;
            currentOccupiedSpace += amountToAdd * resource.spacePerUnit;
        }

        return amountToAdd;
    }

    /// <summary>
    /// Removes a specific resource from the storage.
    /// </summary>
    /// <param name="resource">The ResourceData of the resource to remove.</param>
    /// <param name="amount">The amount of the resource to remove.</param>
    /// <returns>The amount of resource that was successfully removed.</returns>
    public float RemoveResource(ResourceData resource, float amount)
    {
        if (resource == null || !storedResources.ContainsKey(resource))
        {
            return 0;
        }

        float amountToRemove = Mathf.Min(amount, storedResources[resource]);
        storedResources[resource] -= amountToRemove;
        currentlyStoredAmount -= amountToRemove;
        currentOccupiedSpace -= amountToRemove * resource.spacePerUnit;

        if (storedResources[resource] <= 0)
        {
            storedResources.Remove(resource);
        }

        return amountToRemove;
    }
}
