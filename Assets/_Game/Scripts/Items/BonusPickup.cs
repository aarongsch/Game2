using UnityEngine;

// A bonus item lying on the floor (holy water or cross).
// Any player picks it up by walking over it.
// Put the pivot on the floor line.
public class BonusPickup : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    // How close (in X) a player must be to pick it up
    public float pickupRange = 0.5f;
    public AudioClip pickupSound;

    ItemData item;
    Floor floor;
    PlayerController[] players;

    // Called by the spawner right after the pickup is created
    public void Setup(ItemData bonusItem)
    {
        item = bonusItem;

        if (item.dropSprite != null) spriteRenderer.sprite = item.dropSprite;
        else spriteRenderer.color = PlaceholderColor();
    }

    void Start()
    {
        floor = Floor.GetFloorAt(transform.position.y);
        players = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
    }

    void Update()
    {
        foreach (PlayerController player in players)
        {
            if (player.CurrentFloor != floor) continue;
            if (Mathf.Abs(player.transform.position.x - transform.position.x) > pickupRange) continue;

            // A player stands on it. If the inventory is full, it stays here.
            if (Inventory.Instance.Add(item))
            {
                AudioManager.Instance.PlaySFX(pickupSound);
                Destroy(gameObject);
            }
            return;
        }
    }

    // Placeholder colours until the item art arrives
    Color PlaceholderColor()
    {
        if (item.kind == ItemKind.HolyWater) return new Color(0.4f, 0.7f, 1f);
        return new Color(1f, 0.85f, 0.3f);
    }
}