using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARTapToPlaceObject : MonoBehaviour
{
    public GameObject placementIndicator;

    public ARRaycastManager arRaycastManager;

    Pose placememntPose;
    bool PlacementPoseIsValid;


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
        //TODO: Raycast to find floor
    }

    void UpdatePlacementIndicator()
    {
        //TODO: make indicator follow pose if its valid
    }

    void PlaceObject()
    {
        //place object at raycast pose if valid
    }
}
