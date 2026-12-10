using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject playerRef;
    public static GameManager gameManager;
    public GameObject[] segments;
    public GameObject finishLine;
    public GameObject playerCamera;
    public GameObject upgradeMenuCamera;
    public GameObject mainMenuCamera;
    public GameObject gamerOverCamera;
    public int segmentTimeLength;
    float segmentlengthPos;
    int segementNum;
    public bool gryoSteeringEnabled;
    public long checkPointCount;
    public long score;
    public long distance;
    public float startDistance;
    public int playerSpeed;
    int defaultPlayerSpeed;
    public int playerHealth;
    int defaultPlayerHealth;
    public bool hitCheckPoint;
    public Canvas mainMenu;
    public Canvas gameplayUI;
    public Canvas pauseMenu;
    public Canvas upgradeMenu;
    public Canvas gameOverMenu;
    public Canvas OptionsMenu;
    Canvas currentMenu;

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
        pauseMenu.enabled = false;
        upgradeMenu.enabled = false;
        gameOverMenu.enabled = false;
        mainMenu.enabled = false;
        gameplayUI.enabled = false;
        mainMenu.enabled = true;
        OptionsMenu.enabled = false;
        //currentMenu = gameplayUI;
        currentMenu = mainMenu;
        defaultPlayerSpeed = playerSpeed;
        defaultPlayerHealth = playerHealth;
        playerCamera.SetActive(false);
        upgradeMenuCamera.SetActive(false);
        mainMenuCamera.SetActive(true);
        gamerOverCamera.SetActive(false);
        gryoSteeringEnabled = true;

        startDistance = 0;
        gameStateClass.currGameState = GameStates.MainMenu;
        //gameStateClass.currGameState = GameStates.Gameplay;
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
            gameStateClass.currGameState = GameStates.Gameplay;
            InitialObstacleSpawning();
            GameManager.gameManager.switchCameras(GameManager.gameManager.upgradeMenuCamera, GameManager.gameManager.playerCamera);
            HovercarController.instance.transform.position = new Vector3(0, 4, 0);
            HovercarController.instance.speedScale = 1;
            HovercarController.instance.speed = GameManager.gameManager.playerSpeed;
            HovercarController.instance.rb.linearVelocity = new Vector3(0, 0, HovercarController.instance.speed);
            SwitchMenus(gameplayUI);
        }
    }

    public void InitialObstacleSpawning()
    {
        /*segmentTimeLength = (Random.Range(110, 170))*/
        segmentlengthPos = playerSpeed * segmentTimeLength;
        for (int i = 0; i < 3; i++)
        {
            spawnObstacle(200 + (250 * i));
        }
        StartCoroutine(SegmentGen());

        finishLine.transform.position = new Vector3(0, 0, playerSpeed * segmentTimeLength/*(Random.Range(110, 170))*/);
        print(finishLine.transform.position);
    }

    public void SetsteeringControls(int value)
    {
        if (value == 0)
        {
            gryoSteeringEnabled = true;
        }
        else if (value == 1)
        {
            gryoSteeringEnabled = false;
        }
        print(gryoSteeringEnabled);
    }

    public void SwitchMenus(Canvas newCanvas)
    {
        currentMenu.enabled = false;
        currentMenu = newCanvas;
        currentMenu.enabled = true;
    }

    public void ResetVariables()
    {
        playerSpeed = defaultPlayerSpeed;
        playerHealth = defaultPlayerHealth;
        score = 0;
        distance = 0;
        startDistance = 0;
        checkPointCount = 0;
    }

    public void IncreaseSpeed()
    {
        playerSpeed += 10;
    }

    public void IncreaseHealth()
    {
        playerSpeed += 10;
    }

    public void startGameplay()
    {
        DespawnLeftOverObstacles();
        ResetVariables();
        gameStateClass.currGameState = GameStates.Gameplay;
        if (!HovercarController.instance)
        {
            Instantiate(playerRef, new Vector3(0, 4, 0), Quaternion.identity);
            playerCamera = HovercarController.instance.hoverCamera.gameObject;
        }
        else { HovercarController.instance.transform.position = new Vector3(0, 4, 0); 
            HovercarController.instance.transform.rotation = new Quaternion(0, 0, 0, 0);
            HovercarController.instance.rb.linearVelocity = new Vector3(0, 0, playerSpeed);
            playerCamera = HovercarController.instance.hoverCamera.gameObject;
        }
        InitialObstacleSpawning();
        SwitchMenus(gameplayUI);
        switchCameras(mainMenuCamera, playerCamera);
        if (HovercarController.instance.isPaused)
        {
            HovercarController.instance.pauseButton();
        }

    }

    public void HeadToMainMenu()
    {
        if (HovercarController.instance.isPaused || gameStateClass.currGameState == GameStates.UpgrageMenu)
        {
            HovercarController.instance.pauseButton();
            Destroy(HovercarController.instance.transform.parent.gameObject);
        }
        DespawnLeftOverObstacles();
        gameStateClass.currGameState = GameStates.MainMenu;
        SwitchMenus(mainMenu);
        switchCameras(gamerOverCamera, mainMenuCamera);
    }

    public void DespawnLeftOverObstacles()
    {
        List<GameObject> gos = new List<GameObject>();
        foreach (GameObject go in GameObject.FindGameObjectsWithTag("Obstacle"))
        {
            gos.Add(go);
        }
        foreach (GameObject go in GameObject.FindGameObjectsWithTag("ObstacleFloor"))
        {
            gos.Add(go);
        }
        foreach (GameObject go in gos)
        {
            Destroy(go);
        }
        gos.Clear();
    }
}

