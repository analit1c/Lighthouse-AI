using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[DisallowMultipleComponent]
public sealed class ZombieSpawner : MonoBehaviour
{
    [SerializeField] private GameObject zombiePrefab;
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 islandCenter;
    [SerializeField] private Vector3 islandExtents = new Vector3(40f,4f,40f);
    [SerializeField, Range(1,2)] private int maxAlive = 2;
    [SerializeField, Min(60f)] private float spawnInterval = 60f;
    [SerializeField] private bool testCooldownOverride;
    [SerializeField, Min(1f)] private float testSpawnInterval = 3f;
    [SerializeField, Min(1f)] private float minPlayerDistance = 12f;
    [SerializeField, Min(1)] private int attemptsPerSpawn = 24;
    [SerializeField, Min(.1f)] private float navMeshSampleRadius = 2f;
    [SerializeField] private LayerMask obstructionMask = ~0;
    [SerializeField] private Vector3 clearanceHalfExtents = new Vector3(.45f,.9f,.45f);
    private void Start() { if(player==null) { var p=FindFirstObjectByType<PlayerSurvival>(); if(p!=null) player=p.transform; } StartCoroutine(SpawnLoop()); }
    private IEnumerator SpawnLoop() { yield return new WaitForSeconds(EffectiveInterval); while(true) { if(zombiePrefab!=null && CountAlive()<maxAlive) TrySpawn(); yield return new WaitForSeconds(EffectiveInterval); } }
    private float EffectiveInterval => testCooldownOverride ? Mathf.Max(1f,testSpawnInterval) : Mathf.Max(60f,spawnInterval);
    private int CountAlive() { var all=FindObjectsByType<ZombieHealth>(FindObjectsSortMode.None); int n=0; foreach(var z in all) if(z!=null&&!z.IsDead) n++; return n; }
    private void TrySpawn()
    {
        for(int i=0;i<attemptsPerSpawn;i++) {
            Vector3 raw=islandCenter+new Vector3(Random.Range(-islandExtents.x,islandExtents.x),Random.Range(-islandExtents.y,islandExtents.y),Random.Range(-islandExtents.z,islandExtents.z));
            if(!NavMesh.SamplePosition(raw,out var hit,navMeshSampleRadius,NavMesh.AllAreas)) continue;
            if(player!=null && Vector3.Distance(hit.position,player.position)<minPlayerDistance) continue;
            if(Physics.CheckBox(hit.position+Vector3.up*1.2f,clearanceHalfExtents,Quaternion.identity,obstructionMask,QueryTriggerInteraction.Ignore)) continue;
            Instantiate(zombiePrefab,hit.position,Quaternion.Euler(0,Random.Range(0,360),0)); return;
        }
        Debug.LogWarning("ZombieSpawner: no valid dry and clear NavMesh spawn position was found; retrying later.",this);
    }
}


