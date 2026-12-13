public interface IEditorState
{
    void Enter(EditorManager editorManager);
    void Execute(EditorManager editorManager);
    void Exit(EditorManager editorManager);
}
