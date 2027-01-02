using UnityEngine;

public class BowColourApplier : MonoBehaviour
{
    [Header("Only these parts will change colour")]
    public Renderer[] colourableParts;

    public void ApplyColour(Color colour)
    {
        foreach (Renderer part in colourableParts)
        {
            if (part == null)
                continue;

            foreach (Material material in part.materials)
            {
                material.color = colour;
            }
        }
    }
}
