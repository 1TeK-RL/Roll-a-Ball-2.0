using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private GameObject winTextObject;

    [SerializeField] private TextMeshProUGUI timerText;
    private float timer;
    private bool isPlaying;

    [SerializeField] private GameObject replayPanel;

    private int count;
    public bool showLogs = false;

    // Awake
    private void Awake()
    {
        count = 0;
        winTextObject.SetActive(false);
        replayPanel.SetActive(false);

        if (!showLogs)
            Debug.unityLogger.logEnabled = false;
    }

    // Start
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        timer = 0f;
        isPlaying = true;
    }

    // Update
    private void Update()
    {
        if (!isPlaying) return;

        timer += Time.deltaTime;
        timerText.text = timer.ToString("F2") + "s";
    }

    // FixedUpdate
    void FixedUpdate()
    {
        SetCountText();
    }

    public void StopTimer() => isPlaying = false;

    // SetCountText
    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();
        if (count >= 4)
        {
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
            EndGame("You Win!");
        }
    }

    // OnTriggerEnter
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);

            count = count + 1;
            SetCountText();
        }
    }

    // OnCollisionEnter
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
            EndGame("You Lose!");
        }
    }

    // EndGame
    private void EndGame(string message)
    {
        StopTimer();
        winTextObject.SetActive(true);
        winTextObject.GetComponent<TextMeshProUGUI>().text = message;

        replayPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

}
