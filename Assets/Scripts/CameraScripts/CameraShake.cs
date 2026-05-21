using UnityEngine;
public class CameraShake : MonoBehaviour 
{ 
    public static bool Enabled = true; 
    public static CameraShake instance; 

    [Header("Target")] 
    public Transform cameraTarget; 

    [Header("Defaults")] 
    public float defaultDuration = 0.12f; 
    public float defaultMagnitude = 0.15f; 
    
    private Vector3 shakeOffset; 
    private float timer; 
    private float duration; 
    private float magnitude; 
    
    private void Awake() 
    { 
        if (instance != null && instance != this) 
        { 
            Destroy(gameObject); 
            return; 
        } 
        instance = this; 
    } 
    
    private void LateUpdate() 
    { 
        if (!Enabled || cameraTarget == null) 
            return;
        
        if (timer > 0f) 
        { 
            timer -= Time.unscaledDeltaTime;
            
            float strength = timer / duration; 
            shakeOffset = (Vector3)(Random.insideUnitCircle * magnitude * strength); 
        }    
        else 
        { 
            shakeOffset = Vector3.zero; 
        }        
        cameraTarget.position += shakeOffset; 
    } 
    
    public static void Shake() 
    { 
        if (instance == null || !Enabled) 
            return; 
        instance.StartShake(instance.defaultDuration, instance.defaultMagnitude); 
    } 
    
    public static void Shake(float duration, float magnitude) 
    { 
        if (instance == null || !Enabled) 
            return; 
        
        instance.StartShake(duration, magnitude); 
    } 
    
    private void StartShake(float dur, float mag) 
    { 
        Debug.Log($"SHAKE START -> duration={duration}, magnitude={magnitude}"); 
        
        duration = Mathf.Max(0.01f, dur); 
        timer = duration; 
        magnitude = mag; 
    } 
    
    public void ForceReset() 
    { 
        timer = 0f; 
        shakeOffset = Vector3.zero; 
    } 
}