using System.Collections.Generic;
using UnityEngine;

namespace WMG_HealthSystem.Math
{


    public class HealthScript : MonoBehaviour
    {
        [SerializeField]
        
        HealthSystemStruct healthData;

        
        private void Start()
        {
            //healthData.tiervalue = 
            MaxHealthUpOnStart();
        }

        public void MaxHealthUpOnStart()
        {

            if (healthData.tiervalue.TryGetValue(healthData.tier, out int val))
            {
                healthData.MaxHealth = healthData.MaxHealthDefault + (val * 250);
            }
        }

        private void Update()
        {

            Mathf.Clamp(healthData.Health , healthData.MinHealth , healthData.MaxHealth);
        }
        
        //this damages you
        public void Damage()
        {
            healthData.Health -= healthData.Damage;
        }

        
        //this heals you
        public void HealOverTime()
        {
            for(float i = 0; i < healthData.HealthRegenLength; i++)
            {
                healthData.Health = +healthData.HealthRegen;
            }
        }
        public void HealOnDamagedByEnemy()
        {
            float heal = healthData.Damage * -1;
            healthData.Health -= heal;
        }

        //this increases max health

         





    }


}
