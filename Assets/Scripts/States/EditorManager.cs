using UnityEngine;
using UnityEngine.InputSystem;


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

    public GameObject SelectedPrefab => selectedPrefab;

    /// <summary>
    /// Object Rotation Speed
    /// </summary>
    [SerializeField] private float rotationSpeed = 0.5f;
    public float RotationSpeed => rotationSpeed;

    private IEditorState currentState;

    private void Awake()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        currentState = new NeutralState();
        currentState.Enter(this);
    }

    // Change the current state of the editor
    
    private void Start()
    {
        CreateObject(selectedPrefab);
    }

    public void ChangeState(IEditorState newState)
    {
        if (newState == null)
        {
            return;
        }

        currentState?.Exit(this);

        currentState = newState;
        currentState.Enter(this);
    }

    public void SetNeutralState()
    {
        ChangeState(new NeutralState());
    }

    public void SetMovingState()
    {
        ChangeState(new MovingState());
    }

    public void SetRotatingState()
    {
        ChangeState(new RotatingState());
    }

    public void SetDeletingState()
    {
        ChangeState(new DeletingState());
    }

    // Get mouse position in world space based on the current state
    public bool GetMouseWorldPosition(out Vector3 position)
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
        ChangeState(new CreatingState());
    }

    // Get the PlaceableObject under the mouse cursor
    public PlaceableObject GetObjectUnderMouse()
    {
        if (mainCamera == null || Mouse.current == null)
        {
            return null;
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hitInfo, rayDistance))
        {
            return hitInfo.collider.GetComponentInParent<PlaceableObject>();
        }

        return null;
    }

    // Update is called once per frame
    private void Update()
    {
        // Temporarily handle object creation and placement
        if (Keyboard.current != null)
        {
            if (Keyboard.current.cKey.wasPressedThisFrame)
            {
                CreateObject(selectedPrefab);
                Debug.Log("Switched to Creating state");
            }
            if (Keyboard.current.mKey.wasPressedThisFrame)
            {
                ChangeState(new MovingState());
                Debug.Log("Switched to Moving state");
            }
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                ChangeState(new RotatingState());
                Debug.Log("Switched to Rotating state");
            }
            if (Keyboard.current.dKey.wasPressedThisFrame)
            {
                ChangeState(new DeletingState());
                Debug.Log("Switched to Deleting state");
            }
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                ChangeState(new NeutralState());
                Debug.Log("Switched to Neutral state");
            }
        }
        
        currentState?.Execute(this);

    }
}
