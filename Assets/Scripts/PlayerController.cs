using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using System;

public class PlayerController : MonoBehaviour
{
    private int cookiesCollected = 0;
    private const int TOTAL_COOKIES = 20;

    private const float MAX_TIME = 7f;
    private float remainingTime = 7f;
    private float elapsedTime = 0f;

    private Label timeRemainingText;
    private Button restartButton;

    private bool won = false;
    private bool lost = false;

    private float speed = 3.5f;
    private bool facingRight = true;

    private AudioSource audioSource;
    private GameObject backgroundMusic;
    private bool lostMusicPlayed = false;

    public InputAction MoveAction;
    public GameObject winTextObject;
    public GameObject gameOverTextObject;
    public UIDocument uiDocument;
    public AudioClip collectCookieSoundClip;
    public AudioClip winMusic;
    public AudioClip loseMusic;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        backgroundMusic = GameObject.Find("BackgroundMusic");

        MoveAction.Enable();
        winTextObject.SetActive(false);
        gameOverTextObject.SetActive(false);
        timeRemainingText = uiDocument.rootVisualElement.Q<Label>("TimeRemainingLabel");
        timeRemainingText.text = "Time Remaining: " + MAX_TIME + " seconds";

        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
        restartButton.style.display = DisplayStyle.None;
        restartButton.clicked += ReloadScene;
    }

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime;
        Vector2 move = MoveAction.ReadValue<Vector2>();
        Debug.Log(move);
        Vector2 position = (Vector2)transform.position + move * speed * Time.deltaTime;
        transform.position = position;

        Vector3 toggleFacingScale = new Vector3(-1, 1, 1);
        if (move.x < 0 && facingRight)
        {
            // Make character face left
            facingRight = false;
            transform.localScale = Vector3.Scale(toggleFacingScale, transform.localScale);
        }
        else if (move.x > 0 && !facingRight)
        {
            facingRight = true;
            transform.localScale = Vector3.Scale(toggleFacingScale, transform.localScale);
        }

        if (remainingTime <= 0 && !won)
        {
            backgroundMusic.SetActive(false);
            if (!lostMusicPlayed)
            {
                PlaySound(loseMusic);
                lostMusicPlayed = true;
            }
            gameOverTextObject.SetActive(true);
            lost = true;
        }

        if (!won && !lost)
        {
            remainingTime = Math.Max(0, MAX_TIME - elapsedTime);
            timeRemainingText.text = "Time Remaining: " + remainingTime + " seconds";
        }
        else if (lost)
        {
            timeRemainingText.text = "Time Remaining: " + 0 + " seconds";
            restartButton.style.display = DisplayStyle.Flex;
        }
        else if (won)
        {
            timeRemainingText.text = "Time Remaining: " + remainingTime + " seconds";
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("PickUp"))
        {
            PlaySound(collectCookieSoundClip);
            collision.gameObject.SetActive(false);
            cookiesCollected++;

            if (!lost && cookiesCollected >= TOTAL_COOKIES)
            {
                winTextObject.SetActive(true);
                won = true;
                backgroundMusic.SetActive(false);
                PlaySound(winMusic);
            }
        }
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void PlaySound(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }
}
