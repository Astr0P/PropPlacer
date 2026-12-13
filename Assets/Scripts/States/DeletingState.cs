using UnityEngine;
using UnityEngine.InputSystem;

public class DeletingState : IEditorState
{
    
    private PlaceableObject selectedObject;
    private bool isAwaitingConfirmation;

    private DeletionPanelController deletionPanelController;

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
            deletionPanelController.ShowPanel();
        }
    }

    public DeletingState(DeletionPanelController deletionPanelController)
    {
        this.deletionPanelController = deletionPanelController;
    }

    public void ConfirmDeletion(EditorManager editorManager)
    {
        if (!isAwaitingConfirmation || selectedObject == null)
        {
            return;
        }

        Object.Destroy(selectedObject.gameObject);
        deletionPanelController.HidePanel();

        editorManager.ChangeState(new NeutralState());
    }

    public void CancelDeletion()
    {
        selectedObject = null;
        isAwaitingConfirmation = false;

        deletionPanelController.HidePanel();
    }

    public void Exit(EditorManager editorManager)
    {
        selectedObject = null;
        isAwaitingConfirmation = false;
    }
}