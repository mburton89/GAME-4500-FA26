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
        //NOTE FOR MATT: Turn off Multithreaded rendering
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
        //TODO: Make indicator follow pose if its valid
    }

    void PlaceObject()
    { 
        //TODO: Place object at raycast pose if valid
    }

}
