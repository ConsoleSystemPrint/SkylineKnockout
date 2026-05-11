using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class RestartButton : MonoBehaviour, IPointerClickHandler
{
    public GameManager gameManager;

    private void Awake()
    {
        Button button = GetComponent<Button>();
        button.onClick.RemoveListener(Restart);
        button.onClick.AddListener(Restart);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Restart();
    }

    public void Restart()
    {
        if (gameManager == null)
        {
            gameManager = FindAnyObjectByType<GameManager>();
        }

        if (gameManager != null)
        {
            gameManager.RestartMatch();
        }
    }
}
