using System.ComponentModel.Design;
using UnityEngine;
namespace WMG_HealthSystem.ObjectScript
{
    [CreateAssetMenu(fileName = "Initailizer", menuName = "SciptableObjects/ObjectScript_HealthSystem", order = 1)]
    public class ObjectScript_HealthSystem : ScriptableObject
    {
        public string prefabName;

        public int numberOfPrefabsToCreate;
        public Vector3[] spawnPoints;
    }
}
