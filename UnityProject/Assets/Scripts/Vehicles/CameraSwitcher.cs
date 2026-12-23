using UnityEngine;
public class CameraSwitcher : MonoBehaviour {
 public Camera chaseCamera, cockpitCamera; bool cockpit;
 void Start(){SetCamera(false);}
 void Update(){if(Input.GetKeyDown(KeyCode.C))SetCamera(!cockpit);}
 public void Toggle(){SetCamera(!cockpit);}
 void SetCamera(bool value){cockpit=value;if(chaseCamera)chaseCamera.enabled=!cockpit;if(cockpitCamera)cockpitCamera.enabled=cockpit;}
}