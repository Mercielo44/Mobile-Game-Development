using UnityEngine;

public enum GameStates
{
    MainMenu,
    Gameplay,
    UpgrageMenu,
    GameOverScreen
}

public class gameStateClass
{
    public static GameStates currGameState;
}
