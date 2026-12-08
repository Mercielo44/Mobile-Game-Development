using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager gameManager;
    public GameObject[] segments;
    public GameObject finishLine;
    public GameObject playerCamera;
    public GameObject upgradeMenuCamera;
    public int segmentTimeLength;
    float segmentlengthPos;
    int segementNum;
    public long checkPointCount;
    public long score;
    public long distance;
    public float startDistance;
    public int playerSpeed;
    public bool hitCheckPoint;
    public Canvas gameplayUI;
    public Canvas pauseMenu;
    public Canvas upgradeMenu;

    int zPos = 900;

    void Awake()
    {
        if (gameManager)
        {
            Destroy(gameObject);
            return;
        }
        gameManager = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerSpeed = 100;
        InitialObstacleSpawning();
        pauseMenu.enabled = false;
        GameManager.gameManager.upgradeMenu.enabled = false;
        startDistance = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        
    }

    IEnumerator SegmentGen()
    {
        while (GameManager.gameManager.hitCheckPoint == false)
        {
            if (HovercarController.instance.transform.position.z + zPos < segmentlengthPos)
            {
                spawnObstacle(HovercarController.instance.transform.position.z + zPos);
            }

            yield return new WaitForSeconds(3);
        }
    }

    void spawnObstacle(float zOffest) {
        segementNum = Random.Range(0, segments.Length);
        Instantiate(segments[segementNum], new Vector3(segments[segementNum].transform.position.x, segments[segementNum].transform.position.y, zOffest), Quaternion.identity);
    }

    public void switchCameras(GameObject camera1, GameObject camera2)
    {
        camera1.SetActive(false);
        camera2.SetActive(true);
    }

    public void GoBackToGameplay()
    {
        if (GameManager.gameManager.upgradeMenuCamera)
        {
            hitCheckPoint = false;
            InitialObstacleSpawning();
            GameManager.gameManager.switchCameras(GameManager.gameManager.upgradeMenuCamera, GameManager.gameManager.playerCamera);
            HovercarController.instance.transform.position = new Vector3(0, 4, 0);
            HovercarController.instance.speedScale = 1;
            HovercarController.instance.speed = GameManager.gameManager.playerSpeed;
            HovercarController.instance.rb.linearVelocity = new Vector3(0, 0, HovercarController.instance.speed);
            upgradeMenu.enabled = false;
            gameplayUI.enabled = true;
        }
    }

    public void InitialObstacleSpawning()
    {
        segmentlengthPos = playerSpeed * segmentTimeLength;
        for (int i = 0; i < 3; i++)
        {
            spawnObstacle(200 + (250 * i));
        }
        StartCoroutine(SegmentGen());

        finishLine.transform.position = new Vector3(0, 0, playerSpeed * segmentTimeLength/*(Random.Range(110, 170))*/);
        print(finishLine.transform.position);
    }
}