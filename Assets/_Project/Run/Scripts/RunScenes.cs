using UnityEngine;
using UnityEngine.SceneManagement;

namespace AnadaEterna.Run
{
    public static class RunScenes
    {
        public const string MenuScene = "Menu";
        public const string MapScene = "Map";
        public const string CombatScene = "Combat";
        public static void LoadMenu()
        {
            SceneManager.LoadScene(MenuScene);
        }
        public static void LoadMap()
        {
            SceneManager.LoadScene(MapScene);
        }
        public static void LoadCombat()
        {
            SceneManager.LoadScene(CombatScene);
        }
    }
}
