using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// Stage 2 starter: show marker-found guidance and attach the house content to
/// the tracked printed image. Configure the Reference Image Library in Unity.
/// </summary>
public sealed class MarkerTrackingController : MonoBehaviour
{
    [Header("Scene references")]
    [SerializeField] private ARTrackedImageManager imageManager;
    [SerializeField] private GameObject markerContentPrefab;
    [SerializeField] private Text statusLabel;
    [SerializeField] private GameObject markerFoundBadge;

    [Header("Visitor-facing messages")]
    [SerializeField] private string searchingMessage = "Please point your camera towards the MIC GreenBiz marker.";
    [SerializeField] private string foundMessage = "MIC GreenBiz marker found. Choose a feature to explore.";

    private readonly Dictionary<TrackableId, GameObject> contentByMarker = new();

    private void OnEnable()
    {
        if (imageManager != null)
            imageManager.trackedImagesChanged += OnTrackedImagesChanged;

        SetSearchingState();
    }

    private void OnDisable()
    {
        if (imageManager != null)
            imageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs changes)
    {
        foreach (ARTrackedImage image in changes.added)
            UpdateTrackedImage(image);

        foreach (ARTrackedImage image in changes.updated)
            UpdateTrackedImage(image);

        foreach (ARTrackedImage image in changes.removed)
        {
            if (contentByMarker.TryGetValue(image.trackableId, out GameObject content))
                content.SetActive(false);
            SetSearchingState();
        }
    }

    private void UpdateTrackedImage(ARTrackedImage image)
    {
        if (!contentByMarker.TryGetValue(image.trackableId, out GameObject content))
        {
            if (markerContentPrefab == null)
            {
                Debug.LogError("Assign a marker content prefab in the Inspector.");
                return;
            }

            content = Instantiate(markerContentPrefab, image.transform);
            content.transform.localPosition = Vector3.zero;
            content.transform.localRotation = Quaternion.identity;
            contentByMarker.Add(image.trackableId, content);
        }

        bool isTracking = image.trackingState == TrackingState.Tracking;
        content.SetActive(isTracking);
        if (isTracking)
            SetFoundState();
        else
            SetSearchingState();
    }

    private void SetFoundState()
    {
        if (statusLabel != null) statusLabel.text = foundMessage;
        if (markerFoundBadge != null) markerFoundBadge.SetActive(true);
    }

    private void SetSearchingState()
    {
        if (statusLabel != null) statusLabel.text = searchingMessage;
        if (markerFoundBadge != null) markerFoundBadge.SetActive(false);
    }
}
