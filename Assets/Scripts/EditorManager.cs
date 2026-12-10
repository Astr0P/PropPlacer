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

    /// <summary>
    /// Object Creation
    /// </summary>
    [SerializeField] private GameObject selectedPrefab;
    private GameObject currentObject;

    /// <summary>
    /// Object Selection and Movement
    /// </summary>
    private PlacableObject selectedObject;
    private bool isMoving;

    /// <summary>
    /// Object Rotation
    /// </summary>
    [SerializeField] private float rotationSpeed = 0.5f;
    private Vector2 lastMousePosition;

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
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hitInfo, rayDistance, groundLayer))
        {
            position = hitInfo.point;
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
        Debug.Log("Object placement confirmed. Returning to Neutral state.");
    }

    // Get the PlacableObject under the mouse cursor
    private PlacableObject GetObjectUnderMouse()
    {
        if (mainCamera == null || Mouse.current == null)
        {
            return null;
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hitInfo, rayDistance))
        {
            return hitInfo.collider.GetComponentInParent<PlacableObject>();
        }

        return null;
    }

    // Handle the movement of the selected object based on mouse input
    private void Movement()
    {
        if (Mouse.current == null)
        {
            return;
        }

        //Select object under mouse
        if (!isMoving && Mouse.current.leftButton.wasPressedThisFrame)
        {
            selectedObject = GetObjectUnderMouse();
            if (selectedObject == null)
            {
                ChangeState(EditorState.Neutral);
                return;
            }
            isMoving = true;
        }

        //Move selected object with mouse
        if (isMoving && Mouse.current.leftButton.isPressed)
        {
            if (GetMouseWorldPosition(out Vector3 position))
            {
                selectedObject.transform.position = position;
            }
        }

        //Release object
        if (isMoving && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isMoving = false;
            selectedObject = null;
        }
    }

    // Rotate the selected object based on mouse movement  
    private void Rotation()
    {
        if (Mouse.current == null)
        {
            return;
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            PlacableObject clickedObject = GetObjectUnderMouse();

            if (clickedObject == null)
            {
                ChangeState(EditorState.Neutral);
                selectedObject = null;
                return;
            }

            selectedObject = clickedObject;
            lastMousePosition = mousePosition;
            return;
        }

        if (selectedObject != null)
        {
            float mouseDeltaX = mousePosition.x - lastMousePosition.x;

            selectedObject.transform.Rotate(0f, mouseDeltaX * rotationSpeed, 0f);
            lastMousePosition = mousePosition;
        }
    }

    // Update is called once per frame
    private void Update()
    {
        // Temporarily handle object creation and placement
        if (Keyboard.current != null)
        {
            if (Keyboard.current.cKey.wasPressedThisFrame)
            {
                ChangeState(EditorState.Creating);
                Debug.Log("Switched to Creating state");
            }
            if (Keyboard.current.mKey.wasPressedThisFrame)
            {
                ChangeState(EditorState.Moving);
                Debug.Log("Switched to Moving state");
            }
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                ChangeState(EditorState.Rotating);
                Debug.Log("Switched to Rotating state");
            }
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                ChangeState(EditorState.Neutral);
                Debug.Log("Switched to Neutral state");
            }
        }
        
        
        
        if (currentState == EditorState.Creating)
        {
            UpdatePlacementPosition();

            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                ConfirmPlacement();
            }
        }
        if (currentState == EditorState.Moving)
        {
            Movement();
        }
        if (currentState == EditorState.Rotating)
        {
            Rotation();
        }
    }
}
