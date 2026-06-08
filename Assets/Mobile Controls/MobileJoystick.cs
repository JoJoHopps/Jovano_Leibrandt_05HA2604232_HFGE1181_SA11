using UnityEngine;
using UnityEngine.EventSystems;

public class MobileJoystick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    public RectTransform joystickBackground;
    public RectTransform joystickHandle;
    public float handleRange = 50f;

    private Vector2 inputVector;
    private Canvas canvas;

    public Vector2 InputVector => inputVector;

    private void Start()
    {
        canvas = GetComponentInParent<Canvas>();

       
        Debug.Log("Mobile Joystick Started!");
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("Joystick is being dragged!"); 

        Vector2 position;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            joystickBackground,
            eventData.position,
            canvas.worldCamera,
            out position))
        {
            position = Vector2.ClampMagnitude(position, handleRange);
            joystickHandle.anchoredPosition = position;

            inputVector = position / handleRange;

            Debug.Log("Input Vector: " + inputVector);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("Joystick touched!");
        OnDrag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Debug.Log("Joystick released!");
        inputVector = Vector2.zero;
        joystickHandle.anchoredPosition = Vector2.zero;
    }
}