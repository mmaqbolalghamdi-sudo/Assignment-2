using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ARUI : MonoBehaviour
{
    public List<string> infoText = new List<string>();
    public List<AudioClip> infoAudio = new List<AudioClip>();
    public List<Texture2D> imageList = new List<Texture2D>();

    public Canvas canvas;
    public TMP_Text infoBox;
    public RawImage rawImage;
    public Camera arCamera;

    public float scaleMultiplier = 1.2f;

    private AudioSource audioSource;
    private int infoPointer = -1;

    private Transform selectedPlanet = null;
    private Vector3 selectedPlanetOriginalScale;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (canvas != null)
            canvas.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // Ignore UI clicks completely so Next/X buttons do their own jobs
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            Camera cam = arCamera != null ? arCamera : Camera.main;
            if (cam == null) return;

            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 50f))
            {
                Transform target = GetPlanetTransform(hit.transform);

                if (target != null)
                {
                    if (target.CompareTag("earth"))
                    {
                        SelectPlanet(target, 0);
                    }
                    else if (target.CompareTag("mars"))
                    {
                        SelectPlanet(target, 3);
                    }
                }
                else
                {
                    // clicked something else in world: only shrink selected planet
                    DeselectPlanet();
                }
            }
            else
            {
                // clicked empty space: only shrink selected planet
                DeselectPlanet();
            }
        }
    }

    Transform GetPlanetTransform(Transform hitTransform)
    {
        if (hitTransform.CompareTag("earth") || hitTransform.CompareTag("mars"))
            return hitTransform;

        if (hitTransform.root.CompareTag("earth") || hitTransform.root.CompareTag("mars"))
            return hitTransform.root;

        return null;
    }

    void SelectPlanet(Transform target, int pointer)
    {
        if (selectedPlanet != target)
        {
            DeselectPlanet();

            selectedPlanet = target;
            selectedPlanetOriginalScale = target.localScale;
            target.localScale = selectedPlanetOriginalScale * scaleMultiplier;
        }

        infoPointer = pointer;
        ShowCanvas();
        DisplayAndPlayInfo();
    }

    void DeselectPlanet()
    {
        if (selectedPlanet != null)
        {
            selectedPlanet.localScale = selectedPlanetOriginalScale;
            selectedPlanet = null;
        }
    }

    void DisplayAndPlayInfo()
    {
        if (infoPointer < 0 || infoPointer >= infoText.Count) return;

        if (infoBox != null)
            infoBox.text = infoText[infoPointer];

        if (audioSource != null && infoPointer < infoAudio.Count && infoAudio[infoPointer] != null)
        {
            if (audioSource.isPlaying)
                audioSource.Stop();

            audioSource.PlayOneShot(infoAudio[infoPointer], 1f);
        }

        if (rawImage != null && infoPointer < imageList.Count)
            rawImage.texture = imageList[infoPointer];
    }

    public void nextInfo()
    {
        if (infoPointer < infoText.Count - 1)
        {
            infoPointer++;
            DisplayAndPlayInfo();
        }
    }

    public void lastInfo()
    {
        if (infoPointer > 0)
        {
            infoPointer--;
            DisplayAndPlayInfo();
        }
    }

    public void ShowCanvas()
    {
        if (canvas != null)
            canvas.gameObject.SetActive(true);
    }

    public void hideCanvas()
    {
        if (canvas != null)
            canvas.gameObject.SetActive(false);
    }
}