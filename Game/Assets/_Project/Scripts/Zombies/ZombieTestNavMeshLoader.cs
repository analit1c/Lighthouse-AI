using UnityEngine;
using UnityEngine.AI;

public sealed class ZombieTestNavMeshLoader : MonoBehaviour
{
    [SerializeField] private NavMeshData navMeshData;
    private NavMeshDataInstance instance;
    private void OnEnable()
    {
        if (navMeshData == null) { Debug.LogError("TEST NAVMESH: no NavMeshData assigned.", this); return; }
        instance = NavMesh.AddNavMeshData(navMeshData);
        bool sample = NavMesh.SamplePosition(Vector3.zero, out var hit, 20f, NavMesh.AllAreas);
        Debug.Log($"TEST NAVMESH loaded={instance.valid}, sample={sample}, point={(sample ? hit.position.ToString() : "none")}", this);
    }
    private void OnDisable() { if (instance.valid) instance.Remove(); }
}
