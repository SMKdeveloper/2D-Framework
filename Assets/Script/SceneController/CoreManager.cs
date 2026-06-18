using UnityEngine;

public class CoreManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Core Setup for the game
        //Load Evertything like AudioMangers, Save System
        SceneController.Instance
            .NewTransition()
            .Load(SceneDatabase.Slots.SessionContent, SceneDatabase.Scenes.Level)
            .Load(SceneDatabase.Slots.Session, SceneDatabase.Scenes.DataSession)
            .WithOverlay()
            .Perform();
    }
}
