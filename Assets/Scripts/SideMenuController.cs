using Unity.VisualScripting;
using UnityEngine;

public class SideMenuController : MonoBehaviour
{
    [Header("Menu References")]
    [SerializeField] private EditorManager editorManager;
    [SerializeField] private RectTransform sideMenu;

    [Header("Animation Settings")]
    [SerializeField] private float animationDuration = 0.4f;
    [SerializeField] private float openPositionX = 0f;
    [SerializeField] private float closedPositionX = -220f;

    private bool isOpen;

    // Show the side menu
    public void ShowMenu()
    {
        if (isOpen)
        {
            return;
        }
        
        isOpen = true;

        LeanTween.cancel(sideMenu.gameObject);
        LeanTween.moveX(sideMenu, openPositionX, animationDuration).setEaseInOutCubic();
    }

    // Hide the side menu
    public void HideMenu()
    {
        if (!isOpen)
        {
            return;
        }
        
        isOpen = false;

        LeanTween.cancel(sideMenu.gameObject);
        LeanTween.moveX(sideMenu, closedPositionX, animationDuration).setEaseInOutCubic();
    }



    // Select a prefab to place
    public void SelectPrefab(GameObject prefab)
    {
        if (prefab == null)
        {
            return;
        }

        editorManager.CreateObject(prefab);
        HideMenu();        
    }

    private void Start()
    {
        isOpen = false;
        Vector2  position = sideMenu.anchoredPosition;
        position.x = closedPositionX;
        sideMenu.anchoredPosition = position;
    }
}
