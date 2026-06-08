using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    [Header("Weapon Prefabs")]
    public GameObject weaponGameObjectPrefab;
    public GameObject pickupPrefab;

    private PlayerWeaponManager currentPlayer;
    private bool playerInRange = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerWeaponManager playerWeapon = collision.GetComponent<PlayerWeaponManager>();
        if (playerWeapon != null)
        {
            currentPlayer = playerWeapon;
            playerInRange = true;

            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateInteractText("Press E to pickup weapon");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerWeaponManager playerWeapon = collision.GetComponent<PlayerWeaponManager>();
        if (playerWeapon != null)
        {
            currentPlayer = null;
            playerInRange = false;

        
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateInteractText("");
            }
        }
    }

    public void OnInteract()
    {
        if (playerInRange && currentPlayer != null)
        {
            currentPlayer.SwapWeapon(weaponGameObjectPrefab, pickupPrefab);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.Play("WeaponPickup");
            }

            // Hide prompt
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateInteractText("");
            }

            Destroy(gameObject);
        }
    }
}