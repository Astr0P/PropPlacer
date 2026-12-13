using UnityEngine;
using UnityEngine.InputSystem;

public class DeletingState : IEditorState
{
    
    private PlaceableObject selectedObject;
    private bool isAwaitingConfirmation;

    public void Enter(EditorManager editorManager)
    {
        isAwaitingConfirmation = false;
    }

    public void Execute(EditorManager editorManager)
    {
        if (Mouse.current == null)
        {
            return;
        }

        if (isAwaitingConfirmation)
        {
            return;
        }
        
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            selectedObject = editorManager.GetObjectUnderMouse();

            if (selectedObject == null)
            {
                editorManager.ChangeState(new NeutralState());
                return;
            }
            isAwaitingConfirmation = true;

            Debug.Log($"Are you sure you want to delete {selectedObject.name}? Press 'Y' to confirm or 'N' to cancel.");
        }
    }

    public void ConfirmDeletion(EditorManager editorManager)
    {
        if (!isAwaitingConfirmation || selectedObject == null)
        {
            return;
        }

        Object.Destroy(selectedObject.gameObject);
        editorManager.ChangeState(new NeutralState());
    }

    public void CancelDeletion()
    {
        selectedObject = null;
        isAwaitingConfirmation = false;
    }

    public void Exit(EditorManager editorManager)
    {
        selectedObject = null;
        isAwaitingConfirmation = false;
    }
}