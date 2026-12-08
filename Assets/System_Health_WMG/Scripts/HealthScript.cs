using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace WMG_HealthSystem.HealthMathScript
{


    public class HealthScript : MonoBehaviour
    {
        [SerializeField] HealthSystemStruct healthData;

        [SerializeField] float flatArmourValue;
        [SerializeField] float percentageArmourValue;
        [SerializeField] float remainingDamage;
        public float newDamage;


        private void Start()
        {

            MaxHealthSet();


            
        }

        

        private void Update()
        {
            
            
        }

        public void DebugMyDude()
        {
            Debug.Log("FlatArmour" + healthData.ArmourFlat);
            Debug.Log("percentageArmour" + healthData.ArmourPC);
        }
        //this sets your Max Health
        public void MaxHealthSet()
        {

            healthData.MaxHealth = healthData.MaxHealthDefault + (healthData.Tier * 250);
            Debug.Log("MAXHEALTH:" + healthData.MaxHealth);
        }
        //this damages you
        public void Damage()
        {
            
            newDamage = healthData.Damage - healthData.ArmourFlat - (healthData.Damage * healthData.ArmourPC); 

            if (healthData.Shield == 0)
            {

             healthData.Health = Mathf.Clamp(healthData.Health - newDamage, healthData.MinHealth, healthData.MaxHealth);
             
            }

            if (healthData.Shield != 0)
            {

                remainingDamage += (healthData.Shield - newDamage);
                healthData.Shield = Mathf.Clamp(healthData.Shield - newDamage, healthData.ShieldMin, healthData.ShieldMax);
                if (remainingDamage != 0)
                {
                    healthData.Health = Mathf.Clamp(healthData.Health - (remainingDamage * -1), healthData.MinHealth, healthData.MaxHealth);
                    remainingDamage = 0;
                }

            }

            

            Debug.Log("Health:" + healthData.Health);
            Debug.Log("Shield:" + healthData.Shield);


        }
        //heals you for a percentage of your max amount of hp
        public void Heal()
        {
            healthData.Health = Mathf.Clamp(healthData.Health += healthData.MaxHealth / 10, healthData.MinHealth, healthData.MaxHealth);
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

        //this is the armour adders and taker for 
        //adds flat armour
        public void AFA()
        {
            healthData.ArmourFlat = Mathf.Clamp(healthData.ArmourFlat + flatArmourValue, 0, 1000000);
        }
        //takes flat armour
        public void TFA()
        {
            healthData.ArmourFlat = Mathf.Clamp(healthData.ArmourFlat - flatArmourValue, 0, 1000000);
        }
        //adds percentage armour
        public void APcA()
        {
            healthData.ArmourPC = Mathf.Clamp(healthData.ArmourPC + percentageArmourValue, 0, 1);
        }
        //takes percentage armour
        public void TPcA()
        {
            healthData.ArmourPC = Mathf.Clamp(healthData.ArmourPC - percentageArmourValue, 0, 1);
        }














    }


}
