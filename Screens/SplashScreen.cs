using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace IncPuzzleBobble.Screens
{
    internal class SplashScreen : ScreenPlate
    {
        private Vector2 _fontSize;
        private Color _color;

        private Texture2D _logo;
        private SpriteFont _font;

        private bool _show;
        private int _alpha;
        private int _alphaTime;
        private int _index;
        private float _timer;
        private float _timePerUpdate;

        public SplashScreen()
        {
            _show = true;
            _timePerUpdate = 0.055f;
            _index = 0;
            _alpha = 0;
            _alphaTime = 0;
            _color = new Color(255, 255, 255, _alpha);
        }

        public override void LoadContent()
        {
            base.LoadContent();
            _font = Content.Load<SpriteFont>("Font/GameFont");
            _logo = Content.Load<Texture2D>("WakeUp");
        }

        public override void UnloadContent()
        {
            base.UnloadContent();
        }

        public override void Update(GameTime gameTime)
        {
            _timer += (float)gameTime.ElapsedGameTime.Ticks / TimeSpan.TicksPerSecond;

            if (_index == 3) _timePerUpdate -= 0.01f;
            if (_timer >= _timePerUpdate)
            {
                if (_show)
                {                    
                    _alphaTime += 5;
                    if (_alpha < 250) _alpha += 5;
                    if (_alphaTime >= 300)
                    {
                        _show = false;
                        if (_index == 3) Screen.Instance.LoadScreen(Screen.GameScreens.StartScreen);
                    }
                }
                else
                {
                    _alphaTime -= 5;
                    if (_alpha > 0) _alpha -= 5;
                    if (_alphaTime <= 0)
                    {
                        _show = true;
                        _index++;
                        if (_index == 1)
                        {
                            _color = Color.CornflowerBlue;
                        }
                    }
                }               
                _timer -= _timePerUpdate;
                _color.A = (byte)_alpha;
            }
            base.Update(gameTime);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            switch (_index)
            {
                case 0:
                    spriteBatch.Draw(_logo, new Vector2((Singleton.Instance._GameScreen.X - _logo.Width) / 1.175f
                        , (Singleton.Instance._GameScreen.Y - _logo.Height) / 0.5f), null, _color, 0f, Vector2.Zero, 0.5f, SpriteEffects.None, 0f);
                    break;

                case 1:
                    _fontSize = _font.MeasureString("All Thank to Github User");
                    spriteBatch.DrawString(_font, "All Thank to Github User", new Vector2((Singleton.Instance._GameScreen.X  - _fontSize.X) / 2.5f
                        , 290), _color, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                    _fontSize = _font.MeasureString("PePoDev");
                    spriteBatch.DrawString(_font, "PePoDev", new Vector2((Singleton.Instance._GameScreen.X - _fontSize.X) / 2.13f
                        , 350), new Color(255, 102, 178, _alpha), 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                    break;

                case 2:
                    _fontSize = _font.MeasureString("Special Thank to");
                    spriteBatch.DrawString(_font, "Special Thank to", new Vector2((Singleton.Instance._GameScreen.X - _fontSize.X) / 2.28f
                        , 290), _color, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                    _fontSize = _font.MeasureString("Phoomipat Chotsiri");
                    spriteBatch.DrawString(_font, "Phoomipat Chotsiri", new Vector2((Singleton.Instance._GameScreen.X - _fontSize.X) / 2.31f
                        , 350), _color, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                    break;
            }
        }
    }
}
