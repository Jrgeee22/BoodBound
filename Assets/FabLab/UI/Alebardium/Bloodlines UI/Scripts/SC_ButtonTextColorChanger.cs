
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

namespace BloodlinesUI
{
    [RequireComponent(typeof(Button))]
    public class SC_ButtonTextColorChanger : MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerDownHandler,
        IPointerUpHandler
    {
        [Header("References")]
        public TextMeshProUGUI buttonText;

        [Header("Colors")]
        public Color defaultColor = Color.white;
        public Color highlightedColor = Color.gray;
        public Color pressedColor = Color.red;
        public Color disabledColor = Color.gray;

        private bool isPressed;
        private bool isHighlighted;
        private bool isDisabled;

        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();

            if (buttonText == null)
            {
                buttonText =
                    GetComponentInChildren<TextMeshProUGUI>(true);
            }
        }

        private void OnEnable()
        {
            ResetState();
        }

        private void OnDisable()
        {
            ResetState();
        }

        private void Update()
        {
            if (button == null) return;

            bool newDisabledState = !button.IsInteractable();

            if (newDisabledState != isDisabled)
            {
                isDisabled = newDisabledState;

                isPressed = false;
                isHighlighted = false;

                UpdateTextColor();
            }
        }

        private void ResetState()
        {
            isPressed = false;
            isHighlighted = false;

            isDisabled =
                button == null || !button.IsInteractable();

            UpdateTextColor();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (button == null || !button.IsInteractable())
                return;

            isHighlighted = true;

            UpdateTextColor();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isHighlighted = false;
            isPressed = false;

            UpdateTextColor();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (button == null || !button.IsInteractable())
                return;

            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            isPressed = true;

            UpdateTextColor();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            isPressed = false;

            UpdateTextColor();
        }

        private void UpdateTextColor()
        {
            if (buttonText == null || button == null)
                return;

            if (!button.IsInteractable())
            {
                buttonText.color = disabledColor;
            }
            else if (isPressed)
            {
                buttonText.color = pressedColor;
            }
            else if (isHighlighted)
            {
                buttonText.color = highlightedColor;
            }
            else
            {
                buttonText.color = defaultColor;
            }
        }

        public void EnableButton()
        {
            if (button == null) return;

            button.interactable = true;

            ResetState();
        }

        public void DisableButton()
        {
            if (button == null) return;

            button.interactable = false;

            ResetState();
        }
    }
}
