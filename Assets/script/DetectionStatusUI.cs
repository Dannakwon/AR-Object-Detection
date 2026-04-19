using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;
using System.Collections;

public class DetectionStatusUI : MonoBehaviour
{
    public ARTrackedObjectManager trackedObjectManager;
    public TMP_Text statusText;

    public string startMessage = "Point the camera at the object.";
    public string detectingMessage = "Detecting object...";
    public string notFoundMessage = "No object detected. Try another angle.";
    public string detectedMessage = "Object detected.";

    public float notFoundDelay = 3f;

    private bool hasDetectedObject = false;
    private Coroutine notFoundCoroutine;

    private void Start()
    {
        if (statusText != null)
            statusText.text = startMessage;

        notFoundCoroutine = StartCoroutine(ShowNotFoundAfterDelay());
    }

    private void OnEnable()
    {
        if (trackedObjectManager != null)
            trackedObjectManager.trackablesChanged.AddListener(OnChanged);
    }

    private void OnDisable()
    {
        if (trackedObjectManager != null)
            trackedObjectManager.trackablesChanged.RemoveListener(OnChanged);
    }
    private void OnChanged(ARTrackablesChangedEventArgs<ARTrackedObject> args)
    {
        foreach (var obj in args.added)
        {
            hasDetectedObject = true;
            StopRoutine();
            if (statusText != null)
                statusText.text = detectedMessage;
        }

        foreach (var obj in args.updated)
        {
            if (obj.trackingState == TrackingState.Tracking)
            {
                hasDetectedObject = true;
                StopRoutine();
                if (statusText != null)
                    statusText.text = detectedMessage;
            }
            else
            {
                if (statusText != null)
                    statusText.text = detectingMessage;
            }
        }

        foreach (var obj in args.removed)
        {
            hasDetectedObject = false;
            if (statusText != null)
                statusText.text = detectingMessage;

            RestartRoutine();
        }
    }

    private IEnumerator ShowNotFoundAfterDelay()
    {
        yield return new WaitForSeconds(notFoundDelay);

        if (!hasDetectedObject && statusText != null)
            statusText.text = notFoundMessage;
    }

    private void RestartRoutine()
    {
        StopRoutine();
        notFoundCoroutine = StartCoroutine(ShowNotFoundAfterDelay());
    }

    private void StopRoutine()
    {
        if (notFoundCoroutine != null)
        {
            StopCoroutine(notFoundCoroutine);
            notFoundCoroutine = null;
        }
    }
}