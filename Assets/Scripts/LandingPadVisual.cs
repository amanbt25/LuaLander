using TMPro;
using UnityEngine;

public class LandingPadVisual : MonoBehaviour
{
    [SerializeField] private TextMeshPro scoreMultiplierTextMesh;

    private LandingPad landingPad;

    private void Awake()
    {
            landingPad = GetComponent<LandingPad>();
    }

    private void Start()
    {
         if (landingPad != null && scoreMultiplierTextMesh != null)
        {
            scoreMultiplierTextMesh.text = "x" + landingPad.GetScoreMultiplier();
        }
    }
}
