using UnityEngine;
using UnityEngine.InputSystem;
using WMG_HealthSystem.HealthMathScript;
public class cheese_script : MonoBehaviour
{
    [SerializeField]
    HealthScript healthScript;
    public void CheeseDamaged(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            healthScript.Damage();
        }
        
    }
    public void CheeseHealed(InputAction.CallbackContext context)
    {
        if(context.started )
        {
            healthScript.Heal();
        }
        
        
    }
    
    public void AddFLatArmour(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            Debug.Log("Started");
            healthScript.AFA();
        }
    }

    public void TakeFlatArmour(InputAction.CallbackContext context)
    {
        if (context.started) 
        {
            Debug.Log("Started");
            healthScript.TFA();
        }
    }

    public void AddPercentileArmour(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            Debug.Log("Started");
            healthScript.APcA();
        }
    }

    public void TakePercentileArmour(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            Debug.Log("Started");
            healthScript.TPcA();
        }
    }


    //this debugs
    public void DebugLogger(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            Debug.Log("newdamage" + healthScript.newDamage);
            healthScript.DebugMyDude();
        }
    }

}
