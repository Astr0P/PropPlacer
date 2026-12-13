using UnityEngine;

public class DeletionPanelController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform deletionPanel;

    [Header("Animation Settings")]
    [SerializeField] private float animationDuration = 0.4f;
    [SerializeField] private float hiddenScale = 0.8f;

    private bool isVisible;

    private void Start()
    {
        isVisible = false;
        deletionPanel.localScale = Vector3.one * hiddenScale;
        deletionPanel.gameObject.SetActive(false);
    }

    public void ShowPanel()
    {
        if (isVisible)
        {
            return;
        }

        isVisible = true;
        deletionPanel.gameObject.SetActive(true);
        deletionPanel.localScale = Vector3.one * hiddenScale;

        LeanTween.scale(deletionPanel, Vector3.one, animationDuration).setEaseInOutCubic();
    }

    public void HidePanel()
    {
        if (!isVisible)
        {
            return;
        }

        isVisible = false;

        LeanTween.scale(deletionPanel, Vector3.one * hiddenScale, animationDuration).setEaseInOutCubic().setOnComplete(() => deletionPanel.gameObject.SetActive(false));
    }
}
