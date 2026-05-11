using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public const string GameTitle = "Skyline Knockout";

    [Header("Fighters")]
    public HealthLivesController player;
    public HealthLivesController bot;
    public HealthLivesController[] enemies;
    public Transform playerSpawn;
    public Transform botSpawn;
    public Transform[] enemySpawns;

    [Header("HUD")]
    public Text playerLivesText;
    public Text botLivesText;
    public Text levelText;
    public HealthBarUI playerHealthBar;
    public HealthBarUI botHealthBar;
    public HealthBarUI[] enemyHealthBars;

    [Header("Menus")]
    public GameObject mainMenuPanel;
    public Text titleText;
    public Text subtitleText;
    public Button startButton;
    public GameObject endPanel;
    public Text endText;
    public Button restartButton;
    public Button mainMenuButton;
    public Button rewardedContinueButton;
    public WeaponSelector weaponSelector;
    public int campaignWinCoinReward = 100;

    private bool matchEnded;
    private bool campaignStarted;
    private bool continueUsed;
    private bool campaignRewardGranted;
    private int currentLevel = 1;
    private int remainingEnemies;
    private HealthLivesController trackedEnemy;
    private YandexGamesService yandexGames;


    private void Start()
    {
        yandexGames = YandexGamesService.Instance;
        if (yandexGames == null)
        {
            GameObject yandexObject = new GameObject("Yandex Games Service");
            yandexGames = yandexObject.AddComponent<YandexGamesService>();
        }

        NormalizeEnemyList();
        if (weaponSelector == null)
        {
            weaponSelector = GetComponent<WeaponSelector>();
        }

        SubscribeFighter(player);
        foreach (HealthLivesController enemy in enemies)
        {
            SubscribeFighter(enemy);
            if (enemy != null)
            {
                enemy.Team = Team.Bot;
                enemy.gameObject.SetActive(false);
            }
        }

        if (titleText != null)
        {
            titleText.text = GameTitle.ToUpperInvariant();
        }

        if (subtitleText != null)
        {
            subtitleText.text = "Выбейте противников с платформ и переживите 3 волны.";
        }

        if (startButton != null)
        {
            startButton.onClick.RemoveListener(StartCampaign);
            startButton.onClick.AddListener(StartCampaign);
        }

        if (restartButton != null)
        {
            restartButton.onClick.RemoveListener(RestartMatch);
            restartButton.onClick.AddListener(RestartMatch);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.RemoveListener(ShowMainMenu);
            mainMenuButton.onClick.AddListener(ShowMainMenu);
        }

        if (rewardedContinueButton != null)
        {
            rewardedContinueButton.onClick.RemoveListener(ContinueAfterRewardedAd);
            rewardedContinueButton.onClick.AddListener(ContinueAfterRewardedAd);
        }

        ShowMainMenu();
        RefreshHud();
    }

    private void OnDestroy()
    {
        UnsubscribeFighter(player);
        if (enemies == null)
        {
            return;
        }

        foreach (HealthLivesController enemy in enemies)
        {
            UnsubscribeFighter(enemy);
        }
    }

    public void StartCampaign()
    {
        campaignStarted = true;
        continueUsed = false;
        campaignRewardGranted = false;
        currentLevel = 1;
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
        }

        if (yandexGames != null)
        {
            yandexGames.HideBannerAd();
            yandexGames.ShowFullscreenAd();
        }

        StartLevel(currentLevel, true);
    }

    public void RestartMatch()
    {
        StartCampaign();
    }

    public void ShowMainMenu()
    {
        campaignStarted = false;
        matchEnded = true;
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }

        if (endPanel != null)
        {
            endPanel.SetActive(false);
        }

        SetRewardedContinueVisible(false);

        if (yandexGames != null)
        {
            yandexGames.ShowBannerAd();
        }

        if (player != null)
        {
            player.gameObject.SetActive(false);
        }

        foreach (HealthLivesController enemy in enemies)
        {
            if (enemy != null)
            {
                enemy.gameObject.SetActive(false);
            }
        }
    }

    public void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void StartLevel(int level, bool resetPlayerLives)
    {
        matchEnded = false;
        currentLevel = Mathf.Clamp(level, 1, 3);

        if (endPanel != null)
        {
            endPanel.SetActive(false);
        }

        SetRewardedContinueVisible(false);

        if (yandexGames != null)
        {
            yandexGames.HideBannerAd();
        }

        if (player != null)
        {
            player.gameObject.SetActive(true);
            player.Configure(this, playerSpawn != null ? playerSpawn.position : player.transform.position);
            player.ResetForLevel(playerSpawn != null ? playerSpawn.position : player.transform.position, resetPlayerLives);
        }

        remainingEnemies = 0;
        trackedEnemy = null;
        int activeEnemies = Mathf.Min(currentLevel, enemies.Length, 3);
        for (int i = 0; i < enemies.Length; i++)
        {
            HealthLivesController enemy = enemies[i];
            if (enemy == null)
            {
                continue;
            }

            bool active = i < activeEnemies;
            enemy.gameObject.SetActive(active);
            if (!active)
            {
                continue;
            }

            Transform spawn = GetEnemySpawn(i);
            enemy.Team = Team.Bot;
            enemy.Configure(this, spawn != null ? spawn.position : enemy.transform.position);
            enemy.ResetForLevel(spawn != null ? spawn.position : enemy.transform.position, true);
            BotController ai = enemy.GetComponent<BotController>();
            if (ai != null && player != null)
            {
                ai.target = player.transform;
            }

            remainingEnemies++;
            if (trackedEnemy == null)
            {
                trackedEnemy = enemy;
            }
        }

        RefreshHud();
    }

    private Transform GetEnemySpawn(int index)
    {
        if (enemySpawns != null && index >= 0 && index < enemySpawns.Length && enemySpawns[index] != null)
        {
            return enemySpawns[index];
        }

        return botSpawn;
    }

    private void SubscribeFighter(HealthLivesController fighter)
    {
        if (fighter == null)
        {
            return;
        }

        fighter.LivesChanged += HandleLivesChanged;
        fighter.HealthChanged += HandleHealthChanged;
        fighter.Eliminated += HandleEliminated;
    }

    private void UnsubscribeFighter(HealthLivesController fighter)
    {
        if (fighter == null)
        {
            return;
        }

        fighter.LivesChanged -= HandleLivesChanged;
        fighter.HealthChanged -= HandleHealthChanged;
        fighter.Eliminated -= HandleEliminated;
    }

    private void NormalizeEnemyList()
    {
        if (enemies != null && enemies.Length > 0)
        {
            return;
        }

        enemies = bot != null ? new[] { bot } : new HealthLivesController[0];
    }

    private void HandleLivesChanged(HealthLivesController who, int lives)
    {
        RefreshHud();
    }

    private void HandleHealthChanged(HealthLivesController who, int current, int max)
    {
        RefreshHud();
    }

    private void HandleEliminated(HealthLivesController who)
    {
        if (!campaignStarted || matchEnded)
        {
            return;
        }

        if (who == player)
        {
            EndCampaign(false);
            return;
        }

        remainingEnemies = Mathf.Max(0, remainingEnemies - 1);
        if (who == trackedEnemy)
        {
            trackedEnemy = FindFirstLivingEnemy();
        }

        RefreshHud();

        if (remainingEnemies <= 0)
        {
            if (currentLevel >= 3)
            {
                EndCampaign(true);
            }
            else
            {
                currentLevel++;
                if (yandexGames != null)
                {
                    yandexGames.ShowFullscreenAd();
                }

                StartLevel(currentLevel, false);
            }
        }
    }

    private HealthLivesController FindFirstLivingEnemy()
    {
        foreach (HealthLivesController enemy in enemies)
        {
            if (enemy != null && enemy.gameObject.activeInHierarchy && enemy.IsAlive)
            {
                return enemy;
            }
        }

        return null;
    }

    private void EndCampaign(bool playerWon)
    {
        matchEnded = true;
        if (playerWon && !campaignRewardGranted)
        {
            campaignRewardGranted = true;
            if (weaponSelector != null)
            {
                weaponSelector.AddCoins(campaignWinCoinReward);
            }
        }

        if (endPanel != null)
        {
            endPanel.SetActive(true);
        }

        if (endText != null)
        {
            endText.text = playerWon ? "ГОРОДСКИЕ КРЫШИ ЗАЧИЩЕНЫ" : "ВАС ВЫБИЛИ С АРЕНЫ";
        }

        SetRewardedContinueVisible(!playerWon && !continueUsed);

        if (yandexGames != null)
        {
            yandexGames.ShowBannerAd();
            yandexGames.ShowFullscreenAd();
        }
    }

    public void ContinueAfterRewardedAd()
    {
        if (!matchEnded || continueUsed || player == null)
        {
            return;
        }

        if (rewardedContinueButton != null)
        {
            rewardedContinueButton.interactable = false;
        }

        if (yandexGames != null)
        {
            yandexGames.ShowRewardedAd(ContinueAfterReward);
        }
        else
        {
            ContinueAfterReward();
        }
    }

    private void ContinueAfterReward()
    {
        continueUsed = true;
        matchEnded = false;
        SetRewardedContinueVisible(false);

        if (endPanel != null)
        {
            endPanel.SetActive(false);
        }

        if (yandexGames != null)
        {
            yandexGames.HideBannerAd();
        }

        Vector3 spawn = playerSpawn != null ? playerSpawn.position : player.transform.position;
        player.ContinueWithLives(spawn, 1);
        RefreshHud();
    }

    private void SetRewardedContinueVisible(bool visible)
    {
        if (rewardedContinueButton == null)
        {
            return;
        }

        rewardedContinueButton.gameObject.SetActive(visible);
        rewardedContinueButton.interactable = visible;
    }

    private void RefreshHud()
    {
        if (playerLivesText != null && player != null)
        {
            playerLivesText.text = "ИГРОК  HP " + player.CurrentHealth + "/" + player.MaxHealth + "  ЖИЗНИ " + player.CurrentLives;
        }

        if (botLivesText != null)
        {
            botLivesText.text = "УРОВЕНЬ " + currentLevel + "  ВРАГИ " + remainingEnemies;
        }

        if (levelText != null)
        {
            levelText.text = campaignStarted ? "УРОВЕНЬ " + currentLevel + " / 3" : GameTitle.ToUpperInvariant();
        }

        if (playerHealthBar != null)
        {
            playerHealthBar.SetTarget(player);
        }

        RefreshEnemyHealthBars();
    }

    private void RefreshEnemyHealthBars()
    {
        if (enemyHealthBars == null || enemyHealthBars.Length == 0)
        {
            if (botHealthBar != null)
            {
                botHealthBar.SetTarget(trackedEnemy);
            }

            return;
        }

        for (int i = 0; i < enemyHealthBars.Length; i++)
        {
            HealthBarUI bar = enemyHealthBars[i];
            if (bar == null)
            {
                continue;
            }

            HealthLivesController enemy = enemies != null && i < enemies.Length ? enemies[i] : null;
            bool shouldShow = campaignStarted && enemy != null && enemy.gameObject.activeSelf && enemy.IsAlive;
            bar.gameObject.SetActive(shouldShow);
            bar.displayName = "БОТ " + (i + 1);
            bar.SetTarget(shouldShow ? enemy : null);
        }

        if (botHealthBar != null)
        {
            bool alreadyUsed = false;
            foreach (HealthBarUI bar in enemyHealthBars)
            {
                if (bar == botHealthBar)
                {
                    alreadyUsed = true;
                    break;
                }
            }

            if (!alreadyUsed)
            {
                botHealthBar.gameObject.SetActive(false);
                botHealthBar.SetTarget(null);
            }
        }
    }
}
