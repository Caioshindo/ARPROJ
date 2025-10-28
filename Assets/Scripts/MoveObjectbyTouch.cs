using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class MoveObjectByTouch : MonoBehaviour
{
    private ARRaycastManager raycastManager;
    private Camera arCamera;
    private bool isDragging = false;

    static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Start()
    {
        raycastManager = FindAnyObjectByType<ARRaycastManager>();
        arCamera = Camera.main;
    }

    void Update()
    {
#if UNITY_EDITOR   // Mouse drag for editor use
        HandleMouseDrag();
#else              // Touch drag for mobile
        HandleTouchDrag();
#endif
    }

    void HandleMouseDrag()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = arCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit) && hit.transform == transform)
            {
                isDragging = true;
            }
        }

        if (Input.GetMouseButton(0) && isDragging)
        {
            if (raycastManager.Raycast(Input.mousePosition, hits, TrackableType.PlaneWithinPolygon))
            {
                transform.position = hits[0].pose.position;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
    }

    void HandleTouchDrag()
    {
        if (Input.touchCount == 0) return;
        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            Ray ray = arCamera.ScreenPointToRay(touch.position);
            if (Physics.Raycast(ray, out RaycastHit hit) && hit.transform == transform)
            {
                isDragging = true;
            }
        }

        if (touch.phase == TouchPhase.Moved && isDragging)
        {
            if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
            {
                transform.position = hits[0].pose.position;
            }
        }

        if (touch.phase == TouchPhase.Ended)
        {
            isDragging = false;
        }
    }
}