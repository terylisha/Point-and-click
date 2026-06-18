using UnityEngine;
using TMPro;

public class Interact : MonoBehaviour
{
    [Header("System State")]
    public bool isPoweredOn = true;
    public bool cableConnected = true;
    public bool antene2Attached = true;

    [Header("Screen & Eye Objects")]
    public GameObject screenOnObject;
    public GameObject screenOffObject;
    public GameObject eyeObject;

    [Header("Cable Objects")]
    public GameObject cablewholeObject;
    public GameObject cablesnapObject;

    [Header("Antenna 2 (Falls Off)")]
    public GameObject antene2Object;
    public TextMeshProUGUI grumpyTextUI;

    [Header("Audio Source")]
    public AudioSource mouthAudioSource; // We will use this one speaker for EVERYTHING

    [Header("Sound Effects (Drag AudioClips Here)")]
    public AudioClip screamSound;
    public AudioClip clickSound;     // For normal buttons
    public AudioClip snapSound;      // For the cable breaking
    public AudioClip plugSound;      // For the cable connecting
    public AudioClip fallSound;      // For the antenna dropping
    public AudioClip successSound;   // For fixing the antenna
    public AudioClip errorSound;     // For clicking dead buttons with no power!
    public AudioClip dialTickSound;  // ADD THIS: The click for the dial!

    private float lastTickAngle = 0f;

    [Header("Knob 1 (Color Drag)")]
    public Transform button1Transform;

    // --- HELPER FUNCTION: PLAYS SOUNDS SAFELY ---
    private void PlaySound(AudioClip clip)
    {
        if (mouthAudioSource != null && clip != null)
        {
            mouthAudioSource.PlayOneShot(clip);
        }
    }

    // --- POWER BUTTON ---
    public void OnClickButton2()
    {
        if (cableConnected == false)
        {
            PlaySound(errorSound); // Dead click!
            return;
        }

        PlaySound(clickSound); // Normal click!
        isPoweredOn = !isPoweredOn;

        if (isPoweredOn)
        {
            if (screenOnObject != null) screenOnObject.SetActive(true);
            if (screenOffObject != null) screenOffObject.SetActive(false);
            if (eyeObject != null) eyeObject.SetActive(true);
        }
        else
        {
            if (screenOnObject != null) screenOnObject.SetActive(false);
            if (screenOffObject != null) screenOffObject.SetActive(true);
            if (eyeObject != null) eyeObject.SetActive(false);
        }
    }

    // --- POWER CORD ---
    public void OnClickCable()
    {
        if (cableConnected)
        {
            PlaySound(snapSound); // SNAP!
            if (cablewholeObject != null) cablewholeObject.SetActive(false);
            if (cablesnapObject != null) cablesnapObject.SetActive(true);

            isPoweredOn = false;
            cableConnected = false;

            if (screenOnObject != null) screenOnObject.SetActive(false);
            if (screenOffObject != null) screenOffObject.SetActive(true);
            if (eyeObject != null) eyeObject.SetActive(false);
        }
        else
        {
            PlaySound(plugSound); // PLUG IN!
            if (cablewholeObject != null) cablewholeObject.SetActive(true);
            if (cablesnapObject != null) cablesnapObject.SetActive(false);

            isPoweredOn = true;
            cableConnected = true;

            if (screenOnObject != null) screenOnObject.SetActive(true);
            if (screenOffObject != null) screenOffObject.SetActive(false);
            if (eyeObject != null) eyeObject.SetActive(true);
        }
    }

    // --- COLOR KNOB ---
    public void OnDragButton1()
    {
        if (isPoweredOn == false) return;

        if (button1Transform != null)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = mousePos - button1Transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            button1Transform.rotation = Quaternion.Euler(0, 0, angle);

            float huePercent = button1Transform.localEulerAngles.z / 360f;
            Color newColor = Color.HSVToRGB(huePercent, 1f, 1f);

            if (screenOnObject != null)
            {
                SpriteRenderer screenSR = screenOnObject.GetComponent<SpriteRenderer>();
                if (screenSR != null) screenSR.color = newColor;
            }

            if (eyeObject != null)
            {
                SpriteRenderer eyeSR = eyeObject.GetComponent<SpriteRenderer>();
                if (eyeSR != null) eyeSR.color = newColor;
            }
            // --- THE NEW SOUND LOGIC ---
            // If the angle changed by more than 15 degrees, play a tick!
            if (Mathf.Abs(angle - lastTickAngle) >= 15f)
            {
                PlaySound(dialTickSound);
                lastTickAngle = angle; // Save the new angle for the next tick
            }
        }
    }

    // --- ANTENNA 1 ---
    public void OnClickAntene1()
    {
        if (isPoweredOn)
        {
            PlaySound(screamSound);
        }
        else
        {
            PlaySound(errorSound); // Dead click!
        }
    }

    // --- ANTENNA 2 (Falls Off) ---
    public void OnClickAntene2()
    {
        if (isPoweredOn && antene2Attached)
        {
            PlaySound(fallSound); // THUD!
            antene2Attached = false;

            if (antene2Object != null)
            {
                Rigidbody2D rb2d = antene2Object.GetComponent<Rigidbody2D>();
                if (rb2d == null) rb2d = antene2Object.AddComponent<Rigidbody2D>();
                rb2d.simulated = true;

                Buttons clickScript = antene2Object.GetComponent<Buttons>();
                if (clickScript != null) clickScript.isFreeDrag = true;
            }

            if (grumpyTextUI != null) grumpyTextUI.text = "Oops.";
        }
        else if (!isPoweredOn && antene2Attached)
        {
            PlaySound(errorSound); // Dead click!
        }
    }

    // --- REATTACH ANTENNA 2 ---
    public void OnReleaseAntene2(GameObject antennaObj)
    {
        Buttons bm = antennaObj.GetComponent<Buttons>();
        if (bm == null) return;

        float distance = Vector2.Distance(antennaObj.transform.position, bm.startPosition);

        if (distance < 1.5f)
        {
            PlaySound(successSound); // TA-DA!
            antennaObj.transform.position = bm.startPosition;
            antennaObj.transform.rotation = Quaternion.identity;

            Rigidbody2D rb = antennaObj.GetComponent<Rigidbody2D>();
            if (rb != null) Destroy(rb);

            bm.isFreeDrag = false;
            antene2Attached = true;

            if (grumpyTextUI != null) grumpyTextUI.text = "Finally.";
        }
        else
        {
            PlaySound(fallSound); // THUD again!
            Rigidbody2D rb = antennaObj.GetComponent<Rigidbody2D>();
            if (rb != null) rb.simulated = true;
        }
    }

    // --- PULL CORD ---
    public void OnClickPullCord()
    {
        if (isPoweredOn)
        {
            PlaySound(screamSound);
        }
    }

    // --- CHAOS BUTTON ---
    public void OnClickPressButton()
    {
        if (isPoweredOn)
        {
            PlaySound(clickSound); // CLICK!

            if (antene2Attached)
            {
                OnClickAntene2();
            }

            if (cableConnected)
            {
                OnClickCable();
            }
        }
        else
        {
            PlaySound(errorSound); // Dead click!
        }
    }
}