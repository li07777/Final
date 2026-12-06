using UnityEngine;
namespace JANBComplete {
public sealed class JANBInteractable : MonoBehaviour {
 public enum Item { Bottle, Diaper, Baby, WalkMarker, Slingshot, MilkBuff, PacifierBuff, Door }
 public Item type;
 public string Label {get {switch(type){case Item.Bottle:return "Pick up milk bottle";case Item.Diaper:return "Pick up diaper";case Item.Baby:return "Care for baby";case Item.WalkMarker:return "Help baby learn to walk";case Item.Slingshot:return "Pick up slingshot";case Item.MilkBuff:return "Milk buff (+power)";case Item.PacifierBuff:return "Pacifier buff (+accuracy)";default:return "Open door";}}}
 public void Use(){if(JANBGame.Instance!=null) JANBGame.Instance.Interact(this);}
}
}
