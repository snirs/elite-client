using UnityEngine;
using System.Collections;

/// <summary>
/// Memory management utility to reduce garbage collection and memory allocation
/// </summary>
public class MemoryManager : MonoBehaviour
{
    [Header("Memory Management Settings")]
    [SerializeField] private bool enableMemoryOptimization = true;
    [SerializeField] private float garbageCollectionInterval = 30f; // Run GC every 30 seconds
    
    private void Start()
    {
        if (enableMemoryOptimization)
        {
            StartCoroutine(PeriodicGarbageCollection());
        }
    }
    
    /// <summary>
    /// Periodically run garbage collection to free up memory
    /// </summary>
    private IEnumerator PeriodicGarbageCollection()
    {
        while (true)
        {
            yield return new WaitForSeconds(garbageCollectionInterval);
            
            // Force garbage collection during idle time
            if (Time.timeScale > 0)
            {
                System.GC.Collect();
                System.GC.WaitForPendingFinalizers();
                System.GC.Collect();
            }
        }
    }
    
    /// <summary>
    /// Force garbage collection (call this during loading screens or transitions)
    /// </summary>
    public void ForceGarbageCollection()
    {
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
        System.GC.Collect();
    }
    
    /// <summary>
    /// Log current memory usage for debugging
    /// </summary>
    public void LogMemoryUsage()
    {
        long totalMemory = System.GC.GetTotalMemory(false);
        long managedMemory = System.GC.GetTotalMemory(true);
        
        Debug.Log($"Memory Usage - Total: {totalMemory / 1024 / 1024}MB, Managed: {managedMemory / 1024 / 1024}MB");
    }
}
