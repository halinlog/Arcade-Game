using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance = null;

    public PoolManager poolManager;

    [SerializeField] Renderer bgRenderer;
    const float bgSpeed = 0.5f;

    [SerializeField] AudioClip bgmList;
    AudioSource audioSource;
    public float bgmVolume = 1;
    public float effectVolume = 1;

    [SerializeField] SpacePlayer player;
    int totlaLives = 3;
    int currentLives;

    int currentScore = 0;

    private void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.resource = bgmList;
        audioSource.loop = true;
        audioSource.Play();

        ResetLives();
    }

    // Update is called once per frame
    void Update()
    {
        BGScrolling();
        VolumeSetting();
    }

    private void BGScrolling()
    {
        float move = Time.deltaTime * bgSpeed;

        bgRenderer.material.mainTextureOffset += Vector2.down * move;
    }

    private void VolumeSetting()
    {
        audioSource.volume = bgmVolume;
    }

    private void ResetLives()
    {
        currentLives = totlaLives;
    }

    public void PlayerDestruction()
    {
        currentLives--;

        if (currentLives < 0)
        {
            Debug.Log("Game Over");
        }
        else
        {
            StartCoroutine(WaitResummon(0.5f));
        }
    }

    IEnumerator WaitResummon(float wait)
    {
        yield return new WaitForSeconds(wait);

        player.gameObject.SetActive(true);
        player.Respawn();
    }

    public void AddScore(int value)
    {
        currentScore += value;
        Debug.Log(currentScore);
    }
}
