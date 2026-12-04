using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARTapToPlaceOpbject : MonoBehaviour
{
    public GameObject placementIndicator;
    public ARRaycastManager arRaycastManager;

    Pose placementPose;
    bool placemetnPoseIsValid;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        arRaycastManager = FindAnyObjectByType<ARRaycastManager>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdatePlacementPose();
        UpdatePlacementIndicator();

        //TODO if user taps screen, place an object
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
        //TODO: Place object at raycast pose if valid
    }
}
