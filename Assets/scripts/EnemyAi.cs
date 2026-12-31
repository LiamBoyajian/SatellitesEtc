using System.Collections.Generic;
using library;
using Scenes.classes;
using UnityEditor.Rendering.Universal;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAi : MonoBehaviour
{
    // ----- TODO: Temporary Fields for Testing -----
    public GameObject player;
    
    // ----- Child Fields -----
    private AiState _state;
    public GameObject waypointParent;
    private List<Transform> _waypoints = new();
    private NavMeshAgent _agent;
    
    
    // ----- Config Fields -----
    private readonly ScaledFloat _sightRange = new ScaledFloat(25f);
    private readonly Counter MissedPlayerFrames = new Counter(0, 25);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _agent = GetComponent<NavMeshAgent>(); 
        Util.EnsureInitialized(waypointParent, "Waypoints' parent");
        Util.EnsureInitialized(_agent, "NavMeshAgent");
        
        foreach (Transform child in waypointParent.transform)
        {
            _waypoints.Add(child);
        }
        _state = AiState.Patrol;
    }
    
    private float _elapsedTime = 0;
    // Update is called once per frame
    void Update()
    {
        AiFrame(_state);
    }

    private void AiFrame(AiState state)
    {
        
        var vectorToPlayer = player.transform.position - transform.position;
        if (vectorToPlayer.magnitude <= _sightRange.Value)
        {
            var ray = Physics.Raycast(transform.position, vectorToPlayer, out RaycastHit hit, _sightRange);
            if (ray && hit.collider.gameObject == player)
            {
                MissedPlayerFrames.Reset();
                Debug.Log("SPOTTED PLAYER");
            }
            else
            {
                if (MissedPlayerFrames.Push())
                {
                    _state = AiState.Patrol;
                    Debug.Log("PATROLLING");
                }

                Debug.Log("MISSED PLAYER");
            }
        }

        if (state == AiState.Patrol)
        {
            if (!_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance)
            {
                _agent.SetDestination(_waypoints[Random.Range(0, _waypoints.Count)].position);
            }
        } else if (state == AiState.Chase)
        {
            Debug.unityLogger.Log("Chase");
        }
        

    }
}