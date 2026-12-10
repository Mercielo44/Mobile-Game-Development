using System.Collections;
using UnityEngine;

public class FinishLineCollision : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            print("Finish");
            StartCoroutine(delay(1.5f));
        }
    }


    IEnumerator delay(float delayInSeconds)
    {
        gameStateClass.currGameState = GameStates.UpgrageMenu;
        GameManager.gameManager.startDistance = GameManager.gameManager.distance;
        yield return new WaitForSeconds(delayInSeconds);
        GameManager.gameManager.switchCameras(GameManager.gameManager.playerCamera, GameManager.gameManager.upgradeMenuCamera);
        HovercarController.instance.speed = 0;
        HovercarController.instance.speedScale = 0;
        HovercarController.instance.rb.linearVelocity = new Vector3(0, 0, 0);
        GameManager.gameManager.gameplayUI.enabled = false;
        GameManager.gameManager.upgradeMenu.enabled = true;
    }
}
