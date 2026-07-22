using Unity.Cinemachine;
using UnityEngine;

public class CinemachineCameraZoom2D : MonoBehaviour
{

    private const float NORMAL_ORTHOGRAPHIC_SIZE = 10f;


    public static CinemachineCameraZoom2D Instance { get; private set; }

    [SerializeField] private CinemachineCamera cinemachineCamera; 

    private float targetOrthographicSize = 10f;



    private void Update()
    {
        float zoomSpeed = 2f;
        cinemachineCamera.Lens.OrthographicSize =
            Mathf.Lerp(cinemachineCamera.Lens.OrthographicSize,targetOrthographicSize, Time.deltaTime * zoomSpeed);
    }

    private void Awake()
    {
        Instance = this;
    }


    public void SetTargetOrthographicSize(float targetOrthographicSize)
    {
        this.targetOrthographicSize = targetOrthographicSize;
    } 

    public void SetNormalOrthographicSize()
    {
        SetTargetOrthographicSize(NORMAL_ORTHOGRAPHIC_SIZE);
    }


}
