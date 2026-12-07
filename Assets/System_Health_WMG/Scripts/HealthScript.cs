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
            
        }

        public void MaxHealthSet()
        {

            healthData.MaxHealth = healthData.MaxHealthDefault + (healthData.Tier * 250);
            
        }

        private void Update()
        {

            Mathf.Clamp(healthData.Health , healthData.MinHealth , healthData.MaxHealth);
        }
        
        //this damages you
        public void Damage()
        {
            Mathf.Clamp(healthData.Health -= healthData.Damage, healthData.MinHealth, healthData.MaxHealth);
        }

        
        //this heals you
        public void HealOverTime()
        {
            for(float i = 0; i < healthData.HealthRegenLength; i++)
            {
                Mathf.Clamp(healthData.Health += healthData.HealthRegen, healthData.MinHealth, healthData.MaxHealth);
            }
        }
        






       

         





    }


}
