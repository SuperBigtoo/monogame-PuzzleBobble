using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace IncPuzzleBobble
{
    class Singleton
    {
        public Vector2 _GameScreen = new Vector2(1280, 720);

        public float SFX_Volume = 1f;
        public int BGM_Volume = 100;
        public int BGM_2_Volume = 50;
        public int Score = 0;
        public int Wave;
        public int Level = 1;
        public bool CeilingDrop = false;
        public bool Shooting = false;
        public int BestScore = 0;
        public float BestTime = 0;

        public List<Vector2> removeBobble = new List<Vector2>();

        public MouseState mousePreviose, mouseCurrent;

        private static Singleton instance;

        private Singleton() { }

        public static Singleton Instance
        {
            get 
            {
                if (instance == null)
                {
                    instance = new Singleton();
                }
                return instance; 
            } 
        }

    }
}
