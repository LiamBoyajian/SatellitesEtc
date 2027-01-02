using System;
using library;
using Scenes.classes;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class Manager : MonoBehaviour
{
    // ----- Game State Fields -----
    private Counter _keycardCounter;
    
    
    // ----- Scene Fields -----
    public GameObject keycardSpawnPoints;
    private (Transform, GameObject)[] _keycardSpawnTransforms; //keycard transform and the corresponding keycard or null
    public GameObject keycardPrefab;
    //TODO connect keycard depositor and update fields when keycard deposited
    
    private void Start()
    {
        Util.EnsureInitialized(keycardPrefab, "keycardPrefab");
        Util.EnsureInitialized(keycardSpawnPoints, "keycardSpawnPoints");
        
        _keycardSpawnTransforms = new (Transform, GameObject)[keycardSpawnPoints.transform.childCount];
        _keycardCounter = new Counter(0, _keycardSpawnTransforms.Length);

        var index = 0;
        foreach (Transform child in keycardSpawnPoints.transform)
        {
            _keycardSpawnTransforms[index] = (child.transform, null);
            Destroy(child.gameObject); //remove temporary keycard prefabs from scene
            ++index;
        }
        Destroy(keycardSpawnPoints); //scene cleanup
        
        
        Debug.Log(SpawnKeycard(UnityEngine.Random.Range(2, (int) (_keycardCounter.Max - _keycardCounter.Value))));
    }
    
    private void Update()
    {
        
    }
    
    /**
     * <param name="count">Keycards to attempt to add</param>
     * <returns>Change in keycards</returns>
     */
    private int SpawnKeycard(int count)
    {
        var result = count;
        if (_keycardCounter.AtMax()) return 0;
        
        if (_keycardCounter.Max - _keycardCounter.Value < count) 
            result = (int) (_keycardCounter.Max - _keycardCounter.Value);
        
        for (var i = 0; i < result; i++)
        {
            var index = UnityEngine.Random.Range(0, _keycardSpawnTransforms.Length - 1);
            for (var step = 0; step < _keycardSpawnTransforms.Length; step++)
            {
                var steppedIndex = (index + step) % _keycardSpawnTransforms.Length;
                if (_keycardSpawnTransforms[steppedIndex].Item2 != null) continue;
                
                var newKeycard= Instantiate(keycardPrefab);
                var oldTransform = _keycardSpawnTransforms[steppedIndex].Item1;
                _keycardSpawnTransforms[steppedIndex].Item2 = newKeycard;
                
                newKeycard.transform.position = oldTransform.position;
                newKeycard.transform.rotation = oldTransform.rotation;
                Debug.Log("keycard added");
                if (_keycardCounter.AtMax())
                {
                    throw new Exception("Keycard added when counter maxed");
                }
                _keycardCounter.Push();
                break;
            }
        }
        
        return result;
    }
    
    private int GetKeycardCount()
    {
        return 0;
    }
}
