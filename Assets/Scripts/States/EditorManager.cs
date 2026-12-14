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

    [SerializeField] private Material nuevoMaterial;

    public Material NuevoMaterial => nuevoMaterial;

    /// <summary>
    /// Object Rotation Speed
    /// </summary>
    [SerializeField] private float rotationSpeed = 0.5f;
    public float RotationSpeed => rotationSpeed;

    [SerializeField] private DeletionPanelController deletionPanelController;
    [SerializeField] private CustomizeMenuController customizeMenuController;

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
        SetNeutralState();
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
        ChangeState(new DeletingState(deletionPanelController));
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

    public void PaintObject(Material material)
    {
        if (material == null)
        {
            return;
        }

        nuevoMaterial = material;
        ChangeState(new CustomState());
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

    public void ConfirmCurrentDeletion()
    {
        if (currentState is DeletingState deletingState)
        {
            deletingState.ConfirmDeletion(this);
        }
    }

    public void CancelCurrentDeletion()
    {
        if (currentState is DeletingState deletingState)
        {
            deletingState.CancelDeletion();
        }
    }

    // Update is called once per frame
    private void Update()
    {
        currentState?.Execute(this);
    }
}
