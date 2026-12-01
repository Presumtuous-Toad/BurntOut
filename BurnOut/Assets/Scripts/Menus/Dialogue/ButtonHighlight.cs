using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHighlight : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
     private TextMeshProUGUI buttonText;
    [SerializeField] private Color defaultColor = Color.black;
    [SerializeField] private Color highlightedColor = Color.white;

    private void Awake()
    {
        if(buttonText == null)
        {
            buttonText = GetComponentInChildren<TextMeshProUGUI>();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        buttonText.color = highlightedColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        buttonText.color = defaultColor;
    }

    public void OnSelect(BaseEventData eventData)
    {
        buttonText.color = highlightedColor;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        buttonText.color = defaultColor;
    }
}
