using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using IncPuzzleBobble.Screens;

namespace IncPuzzleBobble
{
    internal class Screen
    {
        public ContentManager Content
        {
            private set; get;
        }

        public enum GameScreens
        {
            StartScreen,
            PlayScreen
        }
        private ScreenPlate _currentScreen;

        public Screen()
        {
            _currentScreen = new SplashScreen();           
        }

        public void LoadScreen(GameScreens _gameScreen)
        {
            switch (_gameScreen)
            {
                case GameScreens.StartScreen:
                    _currentScreen = new StartScreen();
                    break;

                case GameScreens.PlayScreen:
                    _currentScreen = new PlayScreen();
                    break;
            }
            _currentScreen.LoadContent();
        }

        public void LoadContent(ContentManager content)
        {
            Content = new ContentManager(content.ServiceProvider, "Content");
            _currentScreen.LoadContent();
        }

        public void UnloadContent()
        {
            _currentScreen.UnloadContent();
        }

        public void Update(GameTime gameTime) 
        {
            _currentScreen.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch) 
        {
            _currentScreen.Draw(spriteBatch);
        }

        private static Screen instance;
        public static Screen Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Screen();
                }
                return instance;
            }
        }
    }
}
