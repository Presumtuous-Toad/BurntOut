using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHighlight : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler
{
     private TextMeshProUGUI buttonText;
    [SerializeField] private int choiceIndex;
    [SerializeField] private Color defaultColor = Color.black;
    [SerializeField] private Color highlightedColor = Color.white;
    private Selectable selectedUI;

    private void Awake()
    {
        if(buttonText == null)
        {
            buttonText = GetComponentInChildren<TextMeshProUGUI>();
        }

        selectedUI = this.gameObject.GetComponent<Selectable>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        buttonText.color = highlightedColor;
        DialogueManager.Instance.ReselectChoiceIndex(choiceIndex);
        selectedUI.Select();
    }

    public void OnSelect(BaseEventData eventData)
    {
        buttonText.color = highlightedColor;
        DialogueManager.Instance.ReselectChoiceIndex(choiceIndex);
    }

    public void OnDeselect(BaseEventData eventData)
    {
        buttonText.color = defaultColor;
    }
}
