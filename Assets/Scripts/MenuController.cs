using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [Header("Menu References")]
    [SerializeField] private RectTransform menuContent;
    [SerializeField] private Button toggleMenuButton;

    [Header("Animation Settings")]
    [SerializeField] private float animationDuration = 0.4f;
    [SerializeField] private float openPositionY = 0f;
    [SerializeField] private float closedPositionY = -100f;

    private bool isOpen;

    [SerializeField] private TMPro.TextMeshProUGUI toggleButtonText;

    private void Start()
    {
        isOpen = false;
        toggleButtonText.text = "▲";

        Vector2 position = menuContent.anchoredPosition;
        position.y = closedPositionY;
        menuContent.anchoredPosition = position;
    }

    // Toggle the menu open or closed
    public void ToggleMenu()
    {
        isOpen = !isOpen;

        float targetPositionY = isOpen ? openPositionY : closedPositionY;
        LeanTween.moveY(menuContent, targetPositionY, animationDuration).setEaseInOutCubic();

        toggleButtonText.text = isOpen ? "▼" : "▲";
    }
}
