using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARTapToPlaceObject : MonoBehaviour
{
    public GameObject placementIndicator;

    public ARRaycastManager arRaycastManager;

    Pose placementPose;
    bool placementPoseIsValid;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        arRaycastManager = FindObjectOfType<ARRaycastManager>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdatePlacementPose();
        UpdatePlacementIndicator();
    }

    void UpdatePlacementPose()
    {

    }

    void UpdatePlacementIndicator()
    {

    }

    void PlaceObject()
    {

    }
}
