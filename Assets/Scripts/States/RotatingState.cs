using UnityEngine;
using UnityEngine.InputSystem;

public class RotatingState : IEditorState
{
    
    /// <summary>
    /// Object Rotation
    /// </summary>
    private PlaceableObject selectedObject;
    private Vector2 lastMousePosition;

    public void Enter(EditorManager editorManager)
    {
        
    }

    public void Execute(EditorManager editorManager)
    {
        // Check if the mouse is available
        if (Mouse.current == null)
        {
            return;
        }

        // Get the current mouse position
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        // Check if the left mouse button was pressed
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            selectedObject = editorManager.GetObjectUnderMouse();

            // If no object is selected, return to NeutralState
            if (selectedObject == null)
            {
                editorManager.ChangeState(new NeutralState());
                return;
            }

            // Store the last mouse position for rotation calculations
            lastMousePosition = mousePosition;
            return;
        }

        // Rotate the selected object based on mouse movement
        if (selectedObject != null)
        {
            float mouseDeltaX = mousePosition.x - lastMousePosition.x;
            selectedObject.transform.Rotate(0f, mouseDeltaX * editorManager.RotationSpeed, 0f);

            lastMousePosition = mousePosition;
        }
    }

    public void Exit(EditorManager editorManager)
    {
        // Clear the selected object when exiting
        selectedObject = null;
    }
}