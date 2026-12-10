using UnityEngine;
using UnityEngine.InputSystem;

public enum EditorState
{
    Neutral,
    Creating,
    Moving,
    Rotating,
    Deleting
}

public class EditorManager : MonoBehaviour
{
    /// Configuration
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float rayDistance = 1000f;

    // Object Creation
    [SerializeField] private GameObject selectedPrefab;
    private GameObject currentObject;

    private EditorState currentState = EditorState.Neutral;

    private void Awake()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    // Change the current state of the editor
    
    private void Start()
    {
        CreateObject(selectedPrefab);
    }

    public void ChangeState(EditorState newState)
    {
        currentState = newState;
    }

    // Get mouse position in world space based on the current state
    private bool GetMouseWorldPosition(out Vector3 position)
    {
        position = Vector3.zero;

        if (mainCamera == null || Mouse.current == null)
        {
            return false;
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Debug.Log($"Mouse Position: {mousePosition}");
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hitInfo, rayDistance, groundLayer))
        {
            position = hitInfo.point;
            Debug.Log($"RaycastHit Position: {position}");
            return true;
        }

        Debug.LogWarning("Raycast did not hit any collider.");
        return false;
    }

    // Create a new object from the selected prefab
    public void CreateObject(GameObject prefab)
    {
        if (prefab == null)
        {
            Debug.LogWarning("Prefab is null. Cannot create object.");
            return;
        }

        selectedPrefab = prefab;
        currentObject = Instantiate(selectedPrefab);
        ChangeState(EditorState.Creating);
    }

    // Update the position of the current object based on mouse position
    private void UpdatePlacementPosition()
    {
        if (currentObject == null)
        {
            return;
        }

        if (GetMouseWorldPosition(out Vector3 position))
        {
            currentObject.transform.position = position;
        }
    }

    // Confirm the placement of the current object and reset the state
    private void ConfirmPlacement()
    {
        if (currentObject == null)
        {
            return;
        }

        currentObject = null;
        selectedPrefab = null;
        ChangeState(EditorState.Neutral);
    }

    // Update is called once per frame
    private void Update()
    {
        if (currentState == EditorState.Creating)
        {
            UpdatePlacementPosition();

            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                ConfirmPlacement();
            }
        }
    }
}
