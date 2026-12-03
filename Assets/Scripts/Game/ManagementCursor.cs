using UnityEngine;
using UnityEngine.InputSystem;

public class ManagementCursor : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference selectAction;
    [SerializeField] private InputActionReference cancelAction;
    [SerializeField] private InputActionReference toggleTimeAction;

    [Header("Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float minX = -20f;
    [SerializeField] private float maxX = 20f;
    [SerializeField] private float minZ = -20f;
    [SerializeField] private float maxZ = 20f;

    [Header("Game")]
    [SerializeField] private GameManager gameManager;

    private Vector3 startPosition;


    [Header("Building Selection")]
    [SerializeField] private BuildingData woodcutterData;
    [SerializeField] private BuildingData quarryData;
    [SerializeField] private BuildingData smelterData;

    private BuildingData selectedBuilding;
    private SimulationManager simulationManager;


    private void Awake()
    {
        if (gameManager == null)
        {
            gameManager = FindAnyObjectByType<GameManager>();
        }
    }

    private void Start()
    {
        startPosition = transform.position;
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        selectAction.action.Enable();
        cancelAction.action.Enable();
        toggleTimeAction.action.Enable();

        selectAction.action.performed += OnSelect;
        cancelAction.action.performed += OnCancel;
        toggleTimeAction.action.performed += OnToggleTime;
    }

    private void OnDisable()
    {
        selectAction.action.performed -= OnSelect;
        cancelAction.action.performed -= OnCancel;
        toggleTimeAction.action.performed -= OnToggleTime;

        moveAction.action.Disable();
        selectAction.action.Disable();
        cancelAction.action.Disable();
        toggleTimeAction.action.Disable();
    }

    private void Update()
    {
        HandleMove();
        HandleRawInput();
        HandleBuildingSelection();
    }

    private void HandleMove()
    {
        Vector2 input = moveAction.action.ReadValue<Vector2>();

        Vector3 movement = new Vector3(input.x, 0f, input.y);

        Vector3 newPosition =
            transform.position + movement * moveSpeed * Time.deltaTime;

        newPosition.x = Mathf.Clamp(
            newPosition.x,
            startPosition.x + minX,
            startPosition.x + maxX
        );

        newPosition.z = Mathf.Clamp(
            newPosition.z,
            startPosition.z + minZ,
            startPosition.z + maxZ
        );

        transform.position = newPosition;
    }

    private void HandleRawInput()
    {
        if (Keyboard.current != null &&
            Keyboard.current.homeKey.wasPressedThisFrame)
        {
            transform.position = Vector3.zero;
            transform.localScale = Vector3.one;

            Debug.Log("Raw Input: Cursor reset");
        }
    }


    private void HandleBuildingSelection()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null)
        {
            if (keyboard.digit1Key.wasPressedThisFrame)
            {
                SelectBuilding(woodcutterData);
                Debug.Log("Selected Woodcutter");
            }

            if (keyboard.digit2Key.wasPressedThisFrame)
            {
                SelectBuilding(quarryData);
                Debug.Log("Selected Quarry");
            }

            if (keyboard.digit3Key.wasPressedThisFrame)
            {
                SelectBuilding(smelterData);
                Debug.Log("Selected Smelter");
            }
        }

        bool escapePressed =
            keyboard != null && keyboard.escapeKey.wasPressedThisFrame;

        Mouse mouse = Mouse.current;
        bool rightClickPressed =
            mouse != null && mouse.rightButton.wasPressedThisFrame;

        if ((escapePressed || rightClickPressed) &&
            gameManager != null &&
            gameManager.CurrentState == GameState.Gameplay)
        {
            CancelBuildingMode();
        }
    }


    private void OnSelect(InputAction.CallbackContext context)
    {
        if (gameManager == null ||
            gameManager.CurrentState != GameState.Gameplay)
            return;

        if (simulationManager == null)
            simulationManager = GetComponentInParent<SimulationManager>();

        if (simulationManager == null)
        {
            Debug.LogError("SimulationManager not found!");
            return;
        }

        Vector2Int gridPosition = new Vector2Int(
            Mathf.RoundToInt(transform.position.x),
            Mathf.RoundToInt(transform.position.z)
        );

       
        if (selectedBuilding != null)
        {
            simulationManager.TryPlaceBuilding(selectedBuilding, gridPosition);
            return;
        }

    
        ProductionBuilding building =
            simulationManager.GetProductionBuildingAt(gridPosition);

        if (building == null)
        {
            GameEventSystem.PlayerMessage("No building here.");
            return;
        }

        GameEventSystem.ProductionBuildingSelected(building);

        if (building.IsUnderConstruction)
        {
            GameEventSystem.PlayerMessage("This building is still under construction.");
            return;
        }

        if (building.UpgradeLevel >= building.Data.MaxUpgradeLevel)
        {
            GameEventSystem.PlayerMessage("This building is fully upgraded.");
            return;
        }

        int cost = building.GetNextUpgradeCost();

        if (building.TryUpgrade(simulationManager.Resources))
        {
            GameEventSystem.ProductionBuildingSelected(building);
            GameEventSystem.PlayerMessage(
                $"{building.Data.Type} upgraded to level {building.UpgradeLevel}."
            );
        }
        else
        {
            GameEventSystem.PlayerMessage($"You need {cost} Metal to upgrade.");
        }
    }


    private void OnCancel(InputAction.CallbackContext context)
    {
        if (gameManager == null)
            return;

        if (gameManager.CurrentState == GameState.Gameplay)
        {
            CancelBuildingMode();
            return;
        }

        if (gameManager.CurrentState == GameState.Paused)
            gameManager.ChangeState(GameState.MainMenu);
    }

    private void CancelBuildingMode()
    {
        if (selectedBuilding == null)
            return;

        SelectBuilding(null);

        GameEventSystem.PlayerMessage(
            "Building mode cancelled. Select a built building to upgrade it."
        );

        Debug.Log("Building mode cancelled");
    }

    private void OnToggleTime(InputAction.CallbackContext context)
    {
        Debug.Log("Action: Time Paused/Resumed");

        if (gameManager == null)
        {
            Debug.LogError("GameManager is not assigned in ManagementCursor!");
            return;
        }

        if (gameManager.CurrentState == GameState.Gameplay)
        {
            gameManager.ChangeState(GameState.Paused);
        }
        else if (gameManager.CurrentState == GameState.Paused)
        {
            gameManager.ChangeState(GameState.Gameplay);
        }
    }

    private void SelectBuilding(BuildingData data)
    {
        selectedBuilding = data;
        GameEventSystem.ProductionBuildingSelected(null);

        if (selectedBuilding == null)
        {
            GameEventSystem.BuildingDataSelected(null);
            return;
        }

        GameEventSystem.BuildingSelected(selectedBuilding.Type);
        GameEventSystem.BuildingDataSelected(selectedBuilding);
    }
}