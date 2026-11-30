using UnityEngine;

public class Start : MonoBehaviour
{
    public GameObject SkinsButton;
    public GameObject Game;
    public GameObject PlayButton;

    public void StartGame()
    {
        SkinsButton.SetActive(false);
        Game.SetActive(true);
        PlayButton.SetActive(false);
        MapGeneration.Started = true;
    }
}
