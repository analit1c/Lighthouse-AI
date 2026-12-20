using UnityEngine;
using UnityEngine.AI;

[DisallowMultipleComponent]
public sealed class ZombieSceneNavMesh : MonoBehaviour
{
    [SerializeField] private NavMeshData navMeshData;
    private NavMeshDataInstance instance;

    private void OnEnable()
    {
        if (navMeshData != null && !instance.valid)
            instance = NavMesh.AddNavMeshData(navMeshData);
    }

    private void OnDisable()
    {
        if (instance.valid) instance.Remove();
    }
}