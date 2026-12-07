using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace WMG_HealthSystem.HealthMath
{


    public class HealthScript : MonoBehaviour
    {
        [SerializeField]
        
        HealthSystemStruct healthData;

        [SerializeField]
        float remainingDamage;
        private void Start()
        {
            healthData.Health = healthData.MaxHealth;
            Damage();
        }

        

        private void Update()
        {
            Debug.Log("maxshield:" + healthData.ShieldMax);
            
        }

        //this sets your Max Health
        public void MaxHealthSet()
        {

            healthData.MaxHealth = healthData.MaxHealthDefault + (healthData.Tier * 250);

        }
        //this damages you
        public void Damage()
        {
            for (float i = 0; i < 2; i++) 
            {
                if (healthData.Shield > 0)
                {

                     remainingDamage += (healthData.Shield - healthData.Damage) * -1;
                    Mathf.Clamp(healthData.Shield -= healthData.Damage, healthData.ShieldMin, healthData.ShieldMax);


                }
                if(healthData.Shield == 0)
                {
                    if(remainingDamage > 0 )
                    {
                        Mathf.Clamp(healthData.Health -= remainingDamage, healthData.MinHealth, healthData.MaxHealth);
                        remainingDamage = 0;
                    }
                }
            }
            
        }

        
        //this heals you over time
        public void HealOverTime()
        {
            for(float i = 0; i < healthData.HealthRegenLength; i++)
            {
                


                Mathf.Clamp(healthData.Health += healthData.HealthRegen, healthData.MinHealth, healthData.MaxHealth);
            }
        }
        //this hurts you over time
        public void DamageOverTime()
        {
            for(float i = 0; i < healthData.HealthDOTLength; i++)
            {
                Mathf.Clamp(healthData.Health -= healthData.DamageOverTime, healthData.MinHealth, healthData.MaxHealth);
            }
        }








       

         





    }


}
