using UnityEngine;
using UnityEngine.InputSystem;

public class CreatingState : IEditorState
{
    
    // Reference to the current object being placed in the scene
    private GameObject currentObject;
    
    public void Enter(EditorManager editorManager)
    {
        // Check if a prefab is selected before entering the CreatingState
        if (editorManager.SelectedPrefab == null)
        {
            Debug.LogWarning("No prefab selected for placement.");
            editorManager.ChangeState(new NeutralState());
            return;
        }

        // Instantiate the selected prefab and set it as the current object
        currentObject = Object.Instantiate(editorManager.SelectedPrefab);
    }

    public void Execute(EditorManager editorManager)
    {
        // If the current object is null, return to NeutralState
        if (currentObject == null)
        {
            editorManager.ChangeState(new NeutralState());
            return;
        }
        
        // Update the position of the current object to follow the mouse cursor
        if (editorManager.GetMouseWorldPosition(out Vector3 position))
        {
            currentObject.transform.position = position;
        }
        
        // If the left mouse button is clicked, confirm the placement of the current object
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            currentObject = null;
            editorManager.ChangeState(new NeutralState());
        }
    }

    public void Exit(EditorManager editorManager)
    {
        // Clean up the current object when exiting the CreatingState
        currentObject = null;
    }
}