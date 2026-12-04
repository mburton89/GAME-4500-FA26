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
    
        //if user taps screen place an object
    }

    void UpdatePlacementPose()
    {
        //raycasting to find floor
    }

    void UpdatePlacementIndicator()
    {
        //make indicator follow pose if its valid
    }

    void PlaceObject()
    {
        //place object at raycast pose if valid
    }

}
