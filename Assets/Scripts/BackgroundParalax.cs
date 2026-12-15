using UnityEngine;

public class BackgroundParalax : MonoBehaviour
{
    CameraScript Camera;
    [SerializeField] float DistanceFromCamera;
    float position;
    Vector3 extrapolation;
    float localCameraPos;

    private void Start()
    {
        Camera = FindFirstObjectByType<CameraScript>();
        localCameraPos = Camera.transform.position.y;
        extrapolation = transform.position;
        position = extrapolation.y;
    }

    private void Update()
    {
        extrapolation.y = position + (Camera.transform.position.y - localCameraPos) * (((-DistanceFromCamera-1)/Mathf.Pow(DistanceFromCamera+1,2))+1);
        transform.position = extrapolation;
    }
}
