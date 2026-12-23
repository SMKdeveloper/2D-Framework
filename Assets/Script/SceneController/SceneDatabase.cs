using UnityEngine;

public static class SceneDatabase
{
    public class Slots
    {
        public const string Menu =  "Menu";
        public const string Session = "Session";
        public const string SessionContent = "SessionContent";
    }

    public class Scenes
    {
        //menu
        public const string MainMenu = "MainMenu";
        //session content
        public const string Level = "Level1";
        public const string Arena = "Arena";
        public const string Shop = "Shop";
        public const string EndGame = "EndScene";
        
        public const string Game1 = "Framework1";
        public const string Game2 = "Framework2";
        
        public const string Tutorial = "Tutorial1";
        //session
        public const string DataSession = "SessionData";
        public const string DataFrame1 = "SessionDataFrame1";
        
    }
}
