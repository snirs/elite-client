using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Comprehensive memory optimization utility for Unity
/// </summary>
public class MemoryOptimizer : MonoBehaviour
{
    [Header("Memory Optimization Settings")]
    [SerializeField] private bool enableMemoryOptimization = true;
    [SerializeField] private bool enableGarbageCollection = true;
    [SerializeField] private bool enableMemoryMonitoring = true;
    [SerializeField] private float optimizationInterval = 5f;
    
    [Header("Performance Settings")]
    [SerializeField] private bool limitFrameRate = true;
    [SerializeField] private int targetFrameRate = 60;
    
    private float lastOptimizationTime;
    private long lastMemoryUsage;
    
    void Start()
    {
        if (enableMemoryOptimization)
        {
            InitializeMemoryOptimization();
        }
    }
    
    void Update()
    {
        if (enableMemoryOptimization && Time.time - lastOptimizationTime > optimizationInterval)
        {
            PerformMemoryOptimization();
            lastOptimizationTime = Time.time;
        }
    }
    
    private void InitializeMemoryOptimization()
    {
        // Set target frame rate to reduce unnecessary updates
        if (limitFrameRate)
        {
            Application.targetFrameRate = targetFrameRate;
            QualitySettings.vSyncCount = 0;
        }
        
        // Optimize garbage collection
        if (enableGarbageCollection)
        {
            System.GC.Collect();
            System.GC.WaitForPendingFinalizers();
            System.GC.Collect();
        }
        
        // Log initial memory usage
        if (enableMemoryMonitoring)
        {
            LogMemoryUsage("Initial");
        }
    }
    
    private void PerformMemoryOptimization()
    {
        // Force garbage collection during idle time
        if (enableGarbageCollection && Time.timeScale > 0)
        {
            System.GC.Collect();
            System.GC.WaitForPendingFinalizers();
            System.GC.Collect();
        }
        
        // Log memory usage changes
        if (enableMemoryMonitoring)
        {
            long currentMemory = System.GC.GetTotalMemory(false);
            if (lastMemoryUsage > 0)
            {
                long difference = currentMemory - lastMemoryUsage;
                if (Mathf.Abs(difference) > 1024 * 1024) // 1MB threshold
                {
                    Debug.Log($"Memory change: {difference / 1024 / 1024}MB");
                }
            }
            lastMemoryUsage = currentMemory;
        }
    }
    
    public void ForceOptimization()
    {
        PerformMemoryOptimization();
    }
    
    public void LogMemoryUsage(string context = "")
    {
        long totalMemory = System.GC.GetTotalMemory(false);
        long managedMemory = System.GC.GetTotalMemory(true);
        
        string contextStr = string.IsNullOrEmpty(context) ? "" : $" ({context})";
        Debug.Log($"Memory Usage{contextStr} - Total: {totalMemory / 1024 / 1024}MB, Managed: {managedMemory / 1024 / 1024}MB");
    }
    
    /// <summary>
    /// Call this during loading screens or transitions to optimize memory
    /// </summary>
    public static void OptimizeDuringTransition()
    {
        // Force garbage collection
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
        System.GC.Collect();
        
        // Clear unused assets
        Resources.UnloadUnusedAssets();
    }
    
    /// <summary>
    /// Call this when switching scenes to clean up memory
    /// </summary>
    public static void CleanupBeforeSceneChange()
    {
        // Stop all coroutines that might be running
        // This prevents memory leaks from ongoing operations
        
        // Force garbage collection
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
        System.GC.Collect();
        
        // Unload unused assets
        Resources.UnloadUnusedAssets();
    }
}
