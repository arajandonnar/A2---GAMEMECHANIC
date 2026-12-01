using System.Collections.Generic;
using UnityEngine;


namespace WMG_HealthSystem
{
    [System.Serializable]
    public struct HealthSystemStruct
    {
        
        public float MaxHealthDefault,MaxHealth, Health, MinHealth, MaxHPUp, HealthRegen, HealthRegenLength, Damage;


        public Tier tier;
       
        public Dictionary<Tier, int> tiervalue;
        
    }

    public enum Tier
    {
        tier1, tier2, tier3, tier4, tier5
    }


}
