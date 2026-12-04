using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARTapToPlaceObject : MonoBehaviour
{
    public GameObject placementIndicator;

    public ARRaycastManager aRRaycastManager;

    Pose placementPose;
    bool placementPoseIsValid;
    void Start()
    {
        aRRaycastManager = FindObjectOfType<ARRaycastManager>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdatePlacementPose();
        UpdatePlacementIndicator();

        //If user taps screen, place dirt
    }

    void UpdatePlacementPose()
    {
        //Raycast to find floor
    }

    void UpdatePlacementIndicator()
    {
        //Make indicator follow post if valid
    }

    void PlaceObject()
    {
        //Place object at raycast pose if valid
    }

}
