using System.Collections.Generic;
using UnityEngine;


namespace WMG_HealthSystem
{
    [System.Serializable]
    public struct HealthSystemStruct
    {
        
        public float MaxHealthDefault,MaxHealth, Health, MinHealth,  HealthRegen, HealthRegenLength, Damage, DamageOverTime, HealthDOTLength, Tier, ArmourPC, ArmourFlat, Shield, ShieldMin, ShieldMax;

        public HealthSystemStruct(float _MaxHealthDefault = 1000, float _MaxHealth = 0 , float _Health = 0 , float _MinHealth = 0,  float _HealthRegen = 0, 
            float _HealthRegenLength = 0, float _Damage = 0, float _DamageOverTime = 0, float _HealthDOTLength = 0, float _Tier = 0, float _ArmourPC = 0, float _ArmourFlat = 0 , float _Shield = 0,float _ShieldMin = 0,float  _ShieldMax = 1000)
        {
            //this sets the default max health points
            MaxHealthDefault = _MaxHealthDefault;
            //this sets actual max health points
            MaxHealth = _MaxHealth;
            //this is health points
            Health = _Health;
            //this is dictates the minimum possible health points used in the Mathf.clamp for health calculations
            MinHealth = _MinHealth;
            // this determins how much health you get during a regen function
            HealthRegen = _HealthRegen;
            // this will set health regeneration length for health regen over time effects
            HealthRegenLength = _HealthRegenLength;
            //this is a bog standard damage float it is general purpose for use with just about any form of damage dealing
            Damage = _Damage;
            //this is damage for damage over time effects like fire and poison 
            DamageOverTime = _DamageOverTime;
            //operates in the same way as HealthRegenLength however in reverse so for damage over time.
            HealthDOTLength = _HealthDOTLength;

            Tier = _Tier;
            //this is armour as a percentage modifier example: ArmourPC = 10 Damage = 1000    health -  (Damage - (Damage / ArmourPC)) = Damage: 900 put simply it removes a given percentage 
            ArmourPC = _ArmourPC;
            //this is armour as a flat number reduction. Example: ArmourFlat = 10 Damage = 1000 health - (Damage - ArmourFlat) = Damage 990
            ArmourFlat = _ArmourFlat;
            //this acts as bonus health however tracked seperatly
            Shield = _Shield;

            ShieldMin = _ShieldMin;

            ShieldMax = _ShieldMax;
        }
        
       
       
        
    }

    


}
