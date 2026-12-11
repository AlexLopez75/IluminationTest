using UnityEngine;

public class ColorChange : MonoBehaviour
{
    [SerializeField] private Material material;
    [SerializeField] private Color colorRed = Color.red;

    private void Start()
    {
        material.SetColor("_Color1", colorRed);
    }
}
