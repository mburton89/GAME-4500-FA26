using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class TapToPlaceObject : MonoBehaviour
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
        //TODO: Raycast to find floor
    }

    void UpdatePlacementIndicator()
    {
        //TODO: Make indicator follow pose if its valid
    }

    void placeObject()
    {
        //TODO: Place obhject at raycast pose if valid
    }
}
