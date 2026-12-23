using UnityEngine;
public class GasStation : MonoBehaviour {
 public float pricePerLitre=2.2f;
 public bool Refuel(FuelTank tank,float litres){if(!tank||!GameSession.Instance)return false;float amount=Mathf.Min(litres,tank.capacity-tank.current);int cost=Mathf.CeilToInt(amount*pricePerLitre);if(amount<=0||!GameSession.Instance.SpendCredits(cost))return false;return tank.Refuel(amount);}
}