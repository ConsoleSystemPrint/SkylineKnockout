using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class WeaponPreset
{
    public string displayName = "Пистолет";
    public int price;
    public float fireRate = 6f;
    public float projectileSpeed = 13f;
    public float knockback = 8f;
    public int damage = 18;
}

public class WeaponSelector : MonoBehaviour
{
    public WeaponController targetWeapon;
    public Text selectedWeaponText;
    public Text currencyText;
    public Text statusText;
    public Button[] weaponButtons;
    public WeaponPreset[] presets;
    public int selectedIndex;

    private const string CoinsKey = "SkylineKnockout.Coins";
    private const string SelectedWeaponKey = "SkylineKnockout.SelectedWeapon";
    private const string WeaponUnlockedPrefix = "SkylineKnockout.WeaponUnlocked.";

    public int Coins => PlayerPrefs.GetInt(CoinsKey, 0);

    private void Awake()
    {
        EnsureDefaultPresets();
        EnsurePistolUnlocked();
        selectedIndex = Mathf.Clamp(PlayerPrefs.GetInt(SelectedWeaponKey, selectedIndex), 0, presets.Length - 1);
        if (!IsUnlocked(selectedIndex))
        {
            selectedIndex = 0;
        }

        SelectWeapon(selectedIndex);
        RefreshShopUI();
    }

    public void SelectWeapon(int index)
    {
        EnsureDefaultPresets();
        if (targetWeapon == null || presets == null || presets.Length == 0)
        {
            return;
        }

        int requestedIndex = Mathf.Clamp(index, 0, presets.Length - 1);
        if (!IsUnlocked(requestedIndex))
        {
            TryBuyWeapon(requestedIndex);
            RefreshShopUI();
            return;
        }

        selectedIndex = requestedIndex;
        WeaponPreset preset = presets[selectedIndex];
        targetWeapon.fireRate = preset.fireRate;
        targetWeapon.projectileSpeed = preset.projectileSpeed;
        targetWeapon.knockback = preset.knockback;
        targetWeapon.damage = preset.damage;
        PlayerPrefs.SetInt(SelectedWeaponKey, selectedIndex);
        PlayerPrefs.Save();

        if (selectedWeaponText != null)
        {
            selectedWeaponText.text = "ОРУЖИЕ: " + preset.displayName.ToUpperInvariant();
        }

        if (statusText != null)
        {
            statusText.text = "Выбрано: " + preset.displayName;
        }

        RefreshShopUI();
    }

    public void SelectPistol()
    {
        SelectWeapon(0);
    }

    public void SelectShotgun()
    {
        SelectWeapon(1);
    }

    public void SelectBlaster()
    {
        SelectWeapon(2);
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        PlayerPrefs.SetInt(CoinsKey, Coins + amount);
        PlayerPrefs.Save();
        RefreshShopUI();
    }

    public bool IsUnlocked(int index)
    {
        EnsureDefaultPresets();
        if (index <= 0)
        {
            return true;
        }

        return PlayerPrefs.GetInt(WeaponUnlockedPrefix + index, 0) == 1;
    }

    public void TryBuyWeapon(int index)
    {
        EnsureDefaultPresets();
        index = Mathf.Clamp(index, 0, presets.Length - 1);
        if (IsUnlocked(index))
        {
            SelectWeapon(index);
            return;
        }

        WeaponPreset preset = presets[index];
        if (Coins < preset.price)
        {
            if (statusText != null)
            {
                statusText.text = "Нужно ещё " + (preset.price - Coins) + " монет";
            }

            RefreshShopUI();
            return;
        }

        PlayerPrefs.SetInt(CoinsKey, Coins - preset.price);
        PlayerPrefs.SetInt(WeaponUnlockedPrefix + index, 1);
        PlayerPrefs.Save();
        SelectWeapon(index);
    }

    public void ResetShopProgress()
    {
        PlayerPrefs.DeleteKey(CoinsKey);
        PlayerPrefs.DeleteKey(SelectedWeaponKey);
        for (int i = 0; i < 8; i++)
        {
            PlayerPrefs.DeleteKey(WeaponUnlockedPrefix + i);
        }

        EnsurePistolUnlocked();
        selectedIndex = 0;
        SelectWeapon(0);
        RefreshShopUI();
    }

    private void EnsureDefaultPresets()
    {
        if (presets != null && presets.Length > 0)
        {
            return;
        }

        presets = new[]
        {
            new WeaponPreset
            {
                displayName = "Пистолет",
                price = 0,
                fireRate = 6.2f,
                projectileSpeed = 15f,
                knockback = 8.5f,
                damage = 18
            },
            new WeaponPreset
            {
                displayName = "Дробовик",
                price = 100,
                fireRate = 2.2f,
                projectileSpeed = 11f,
                knockback = 12f,
                damage = 32
            },
            new WeaponPreset
            {
                displayName = "Бластер",
                price = 300,
                fireRate = 9f,
                projectileSpeed = 18f,
                knockback = 6f,
                damage = 12
            }
        };
    }

    private void EnsurePistolUnlocked()
    {
        PlayerPrefs.SetInt(WeaponUnlockedPrefix + 0, 1);
    }

    private void RefreshShopUI()
    {
        EnsureDefaultPresets();
        if (currencyText != null)
        {
            currencyText.text = "МОНЕТЫ: " + Coins;
        }

        if (weaponButtons == null)
        {
            return;
        }

        for (int i = 0; i < weaponButtons.Length && i < presets.Length; i++)
        {
            Button button = weaponButtons[i];
            if (button == null)
            {
                continue;
            }

            Text text = button.GetComponentInChildren<Text>(true);
            bool unlocked = IsUnlocked(i);
            string state = i == selectedIndex ? "ВЫБРАНО" : unlocked ? "ВЫБРАТЬ" : presets[i].price + " МОНЕТ";
            if (text != null)
            {
                text.text = presets[i].displayName.ToUpperInvariant() + "\n" + state;
            }

            button.interactable = true;
        }
    }
}
