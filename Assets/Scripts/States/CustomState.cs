using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class CustomState : IEditorState
{
    
    private Material currentMaterial;
    private PlaceableObject selectedObject;

    private CustomizeMenuController customizeMenuController;
    public void Enter(EditorManager editorManager)
    {
        if (editorManager.NuevoMaterial == null)
        {
            editorManager.ChangeState(new NeutralState());
            return;
        }

        currentMaterial = Material.Instantiate(editorManager.NuevoMaterial);
    }

    public void Execute(EditorManager editorManager)
    {
        if (currentMaterial == null)
        {
            editorManager.ChangeState(new NeutralState());
            return;
        }
        
        if (Mouse.current == null)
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

            if (selectedObject != null)
            {
                selectedObject.GetComponentInChildren<MeshRenderer>().material = currentMaterial;
            }
        }
    }

    public void Exit(EditorManager editorManager)
    {
        currentMaterial = null;
    }
}
