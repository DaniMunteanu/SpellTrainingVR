using UnityEngine;
using UnityEngine.InputSystem;

public class PatternInput : MonoBehaviour
{
    [Header("References")]
    public Transform controller;
    public InputActionReference triggerAction;

    [Header("Settings")]
    public float rayDistance = 5f;
    public LayerMask dotLayer;

    private PatternDot currentDot;
    private PatternDot previousDot;

    private void OnEnable()
    {
        if (triggerAction != null)
            triggerAction.action.Enable();
    }

    private void OnDisable()
    {
        if (triggerAction != null)
            triggerAction.action.Disable();
    }

    private void Update()
    {
        DetectDot();

        if (triggerAction != null &&
            triggerAction.action.WasPressedThisFrame())
        {
            SelectDot();
        }
    }

    private void DetectDot()
    {
        previousDot = currentDot;
        currentDot = null;

        Ray ray = new Ray(
            controller.position,
            controller.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            rayDistance,
            dotLayer))
        {
            currentDot = hit.collider.GetComponent<PatternDot>();
        }

        if (previousDot != currentDot)
        {
            if (previousDot != null)
                previousDot.SetHover(false);

            if (currentDot != null)
                currentDot.SetHover(true);
        }
    }

    private void SelectDot()
    {
        if (currentDot == null)
            return;

        currentDot.Select();

        Debug.Log("Selected dot: " + currentDot.dotIndex);
    }
}
