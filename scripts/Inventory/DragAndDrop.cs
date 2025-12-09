using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class DragAndDrop : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{

    [SerializeField] private CanvasGroup ñanvasGroup;

    private Canvas canvas;

    private RectTransform rectTransform;
   
    

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GameManager.Instance.InventoryCanvas;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        ñanvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    
   

    public void OnEndDrag(PointerEventData eventData)
    {
        ñanvasGroup.blocksRaycasts = true;
    }
}