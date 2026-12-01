using UnityEngine;
using WMG_HealthSystem.ObjectScript
    ;
public class ScriptableObject_TestScript : MonoBehaviour
{
    // The GameObject to instantiate.
    public GameObject entityToSpawn;

    // An instance of the ScriptableObject defined above.
    public ObjectScript_HealthSystem Initializer;

    // This will be appended to the name of the created entities and increment when each is created.
    int instanceNumber = 1;

    void Start()
    {

    } 

    
}
