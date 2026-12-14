using Unity.VisualScripting;
using UnityEngine;

public class CustomizeMenuController : MonoBehaviour
{
    [Header("Menu References")]
    [SerializeField] private EditorManager editorManager;
    [SerializeField] private RectTransform materialMenu;

    [Header("Animation Settings")]
    [SerializeField] private float animationDuration = 0.4f;
    [SerializeField] private float openPositionX = 1760f;
    [SerializeField] private float closedPositionX = 1980f;

    private bool isOpen;

    public void ShowMaterialMenu()
    {
        if (isOpen)
        {
            return;
        }

        isOpen = true;

        LeanTween.cancel(materialMenu.gameObject);
        LeanTween.moveX(materialMenu, openPositionX, animationDuration).setEaseInOutCubic();
    }

    public void HideMaterialMenu()
    {
        if (!isOpen)
        {
            return;
        }

        isOpen = false;

        LeanTween.cancel(materialMenu.gameObject);
        LeanTween.moveX(materialMenu, closedPositionX, animationDuration).setEaseInOutCubic();
    }

    public void SelectMaterial(Material material)
    {
        if (material == null)
        {
            return;
        }

        editorManager.PaintObject(material);
    }

    private void Start()
    {
        isOpen = false;
        Vector2 position = materialMenu.anchoredPosition;
        position.x = closedPositionX;
        materialMenu.anchoredPosition = position;
    }
}
