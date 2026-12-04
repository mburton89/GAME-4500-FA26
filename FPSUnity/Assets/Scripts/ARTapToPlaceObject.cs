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

        arRaycastManager = GetComponent<ARRaycastManager>();

    }

    // Update is called once per frame
    void Update()
    {

        UpdatePlacementPose();
        UpdatePlaceIndicator();

    }

    void UpdatePlacementPose()
    {

        //Todo: Raycast to find floor

    }


    void UpdatePlaceIndicator()
    {



    }

    void PlaceObject()
    {



    }


}
