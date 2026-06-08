using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Blockade : MonoBehaviour
{
    [SerializeField] private GameObject cratePrefab;
    private GameObject crateInstance;
    [SerializeField] private float health;
    [SerializeField] private float maxHealth;
    [SerializeField] private float damageTick;

    private bool playerInRange;
    private bool crateActive;

    private void Start()
    {
        health = maxHealth;
        crateActive = false;
      
    }

    private void Update()
    {
        if (health > 0 && crateActive)
        {
            health -= damageTick * Time.deltaTime;
        }
        else if (health <= 0 && crateActive)
        {
            // Barricade broke!
            if (crateInstance != null)
            {
                crateInstance.SetActive(false);
            }
            crateActive = false;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.Play("BarricadeBreak");
            }
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!playerInRange)
        {
            return;
        }

        if (crateActive)
        {
            return;
        }

        if (crateInstance == null)
        {
            crateInstance = Instantiate(cratePrefab, transform.position, transform.rotation);
        }
        else
        {
            crateInstance.SetActive(true);
        }

        health = maxHealth;
        crateActive = true;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play("BuildBarricade");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateInteractText("Press E to build barricade");
            }
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateInteractText("");
            }
            playerInRange = false;
        }
    }


}
