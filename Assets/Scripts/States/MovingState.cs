using UnityEngine;
using UnityEngine.InputSystem;

public class MovingState : IEditorState
{
    
    /// <summary>
    /// Object Selection and Movement
    /// </summary>
    private PlaceableObject selectedObject;
    private bool isMoving;

    public void Enter(EditorManager editorManager)
    {
        
    }

    public void Execute(EditorManager editorManager)
    {
        // Ensure that the mouse is available before proceeding
        if (Mouse.current == null)
        {
            return;
        }

        // Check for mouse input to start moving an object
        if (!isMoving && Mouse.current.leftButton.wasPressedThisFrame)
        {
            selectedObject = editorManager.GetObjectUnderMouse();

            // If no object is selected, return to NeutralState
            if (selectedObject == null)
            {
                editorManager.ChangeState(new NeutralState());
                return;
            }

            isMoving = true;
        }

        // Move the selected object with the mouse while the left button is pressed
        if (isMoving && Mouse.current.leftButton.isPressed)
        {
            // Update the position of the selected object to follow the mouse cursor
            if (editorManager.GetMouseWorldPosition(out Vector3 position))
            {
                selectedObject.transform.position = position;
            }
        }

        // Release the selected object when the left button is released
        if (isMoving && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isMoving = false;
            selectedObject = null;
        }
    }

    

    public void Exit(EditorManager editorManager)
    {
        // Reset the moving state when exiting
        isMoving = false;
        selectedObject = null;
    }
}