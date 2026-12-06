using UnityEngine;

public class BabyLevel1Interactable : MonoBehaviour
{
    public enum Kind { MilkBottle, Baby }
    public Kind kind;
    public GameObject objectToHideOnPickup;

    public string Prompt(bool hasBottle)
    {
        if (kind == Kind.MilkBottle) return hasBottle ? "You already have the milk bottle" : "Press E to pick up milk bottle";
        return hasBottle ? "Press E to feed baby" : "Find the milk bottle first";
    }

    public void Interact(BabyLevel1Game game)
    {
        if (game == null || game.IsComplete) return;
        if (kind == Kind.MilkBottle && !game.HasBottle)
        {
            game.PickUpBottle();
            if (objectToHideOnPickup != null) objectToHideOnPickup.SetActive(false);
            else gameObject.SetActive(false);
        }
        else if (kind == Kind.Baby && game.HasBottle) game.FeedBaby();
    }
}
