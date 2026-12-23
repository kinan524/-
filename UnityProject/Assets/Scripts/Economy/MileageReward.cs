using UnityEngine;
public class MileageReward : MonoBehaviour {
 public float rewardPerKm=25f; public float totalDistanceKm; float paidDistance;
 public void AddDistance(float km){if(km<=0)return;totalDistanceKm+=km;int whole=Mathf.FloorToInt(totalDistanceKm-paidDistance);if(whole>0){if(GameSession.Instance)GameSession.Instance.AddCredits(Mathf.RoundToInt(whole*rewardPerKm));paidDistance+=whole;}}
}