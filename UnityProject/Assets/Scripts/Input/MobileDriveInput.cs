using UnityEngine;
public class MobileDriveInput : MonoBehaviour {
 public VehicleController vehicle; [Range(-1,1)] public float steering; [Range(0,1)] public float throttle,brake;
 void Update(){if(vehicle)vehicle.SetInput(steering,throttle,brake);}
 public void SetSteering(float value){steering=Mathf.Clamp(value,-1,1);}
 public void SetThrottle(float value){throttle=Mathf.Clamp01(value);}
 public void SetBrake(float value){brake=Mathf.Clamp01(value);}
}