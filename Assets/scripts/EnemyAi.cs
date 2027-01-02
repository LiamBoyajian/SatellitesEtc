using System;
using System.Collections.Generic;
using library;
using Scenes.classes;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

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
    private readonly Counter MissedPlayerFrames = new Counter(0, 7.5f, 7.5f);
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
    
    // Update is called once per frame
    void Update()
    {
        AiFrame();
    }

    private void AiFrame()
    {
        
        var vectorToPlayer = player.transform.position - transform.position;
        var ray = Physics.Raycast(transform.position, vectorToPlayer, out RaycastHit hit, _sightRange);
        if (ray && hit.collider.gameObject == player)
        {
            MissedPlayerFrames.Reset();
            _state = AiState.Chase;
        }
        else
        {
            MissedPlayerFrames.Push(Time.deltaTime);
        }

        if (MissedPlayerFrames.AtMax())
        {
            _state = AiState.Patrol;
        }
        

        if (_state == AiState.Patrol)
        {
            if (!_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance)
            {
                _agent.SetDestination(_waypoints[Random.Range(0, _waypoints.Count)].position);
            }
        } else if (_state == AiState.Chase)
        {
            _agent.SetDestination(player.transform.position);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _state = AiState.Patrol;
            MissedPlayerFrames.Set(MissedPlayerFrames.Max);
        }
    }
}