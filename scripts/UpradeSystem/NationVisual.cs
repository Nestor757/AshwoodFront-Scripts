using UnityEngine;
using UnityEngine.UI;

public class NationVisual : MonoBehaviour
{
    [SerializeField] private Image nationFlagImage;
    [SerializeField] private Transform tankGrid;

    public Transform GetTankGrid()
    {
        return tankGrid;
    }

    public void Setup(Sprite newNationFlag)
    {
        nationFlagImage.sprite = newNationFlag;
    }
}
