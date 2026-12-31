using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(StageManager))]
public class PauseInput : MonoBehaviour
{
    [SerializeField] private InputActionReference pauseAction;

    private StageManager stage;

    void Awake()
    {
        stage = GetComponent<StageManager>();
    }

    void OnEnable()
    {
        pauseAction.action.performed += HandlePausePerformed; 
        pauseAction.action.Enable();
    }

    void OnDisable()
    {
        pauseAction.action.performed -= HandlePausePerformed; 
    }

    private void HandlePausePerformed(InputAction.CallbackContext context)
    {
        stage.TogglePause();
    }
}
