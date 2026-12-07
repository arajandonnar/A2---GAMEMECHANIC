using System.Collections.Generic;
using UnityEngine;


namespace WMG_HealthSystem
{
    [System.Serializable]
    public struct HealthSystemStruct
    {
        
        public float MaxHealthDefault,MaxHealth, Health, MinHealth, MaxHPUp, HealthRegen, HealthRegenLength, Damage, Tier;

        public HealthSystemStruct(float _MaxHealthDefault = 1000, float _MaxHealth = 0 , float _Health = 0 , float _MinHealth = 0, float _MaxHPUp = 0, float _HealthRegen = 0, float _HealthRegenLength = 0, float _Damage = 0, float _Tier = 0)
        {
            MaxHealthDefault = _MaxHealthDefault;
            MaxHealth = _MaxHealth;
            Health = _Health;
            MinHealth = _MinHealth;
            MaxHPUp = _MaxHPUp;
            HealthRegen = _HealthRegen;
            HealthRegenLength = _HealthRegenLength;
            Damage = _Damage;
            Tier = _Tier;

        }
        
       
       
        
    }

    


}
