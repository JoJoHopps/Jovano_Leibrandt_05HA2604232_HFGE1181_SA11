using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Player UI")]
    public Slider healthSlider;
    public TMP_Text healthText;

    [Header("Wave UI")]
    public TMP_Text nextWaveTimerText;

    [Header("Reload UI")]
    public Slider reloadSlider;

    [Header("Interact UI")]
    public TMP_Text interactText;

    [Header("Weapon UI")]
    public TMP_Text ammoText;
    public Image currentGunIcon;
    public TMP_Text gunNameText;

    [Header("Wave UI")]
    public TMP_Text waveText;
    

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void UpdateHealth(float current, float max)
    {
        if (healthSlider != null)
        {
            healthSlider.value = current; // Use current directly
            healthSlider.maxValue = max;  // Set max value
        }

        if (healthText != null)
        {
            healthText.text = $"{Mathf.Ceil(current)} / {Mathf.Ceil(max)}";
        }
    }

    public void UpdateNextWaveTimer(float time)
    {
        if (nextWaveTimerText != null) nextWaveTimerText.text = $"Next Wave: {time:0.0}s";
    }

    public void UpdateReloadProgress(float progress)
    {
        if (reloadSlider != null) reloadSlider.value = progress;
    }

    public void UpdateInteractText(string prompt)
    {
        if (interactText != null) interactText.text = prompt;
    }

    public void UpdateAmmo(int current, int max)
    {
        if (ammoText != null)
        {
            ammoText.text = $"{current} / {max}";
        }
    }

    public void UpdateWeaponDisplay(string weaponName, Sprite weaponIcon)
    {
        if (gunNameText != null)
        {
            gunNameText.text = weaponName;
        }

        if (currentGunIcon != null && weaponIcon != null)
        {
            currentGunIcon.sprite = weaponIcon;
        }
    }

    public void UpdateWaveDisplay(int currentWave, int totalWaves)
    {
        if (waveText != null)
        {
            waveText.text = $"Wave: {currentWave} / {totalWaves}";
        }
    }

}
