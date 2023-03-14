using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace IncPuzzleBobble.Screens
{
    internal class StartScreen : ScreenPlate
    {
        private Texture2D _BG, _logo, _start;
        private Song _BGM;
        private SoundEffectInstance _click;

        private bool _show, _fadeFinish;
        private int _alpha, _fadeLogo;
        private float _timer;
        private float _timePerUpdate;

        private Color _color;

        public StartScreen()
        {
            _show = true;
            _fadeFinish = false;
            _timePerUpdate = 0.027f;
            _alpha = 0;
            _fadeLogo = 0;
            _color = new Color(100, 149, 237, _alpha);
        }

        public override void LoadContent()
        {
            base.LoadContent();
            _BG = Content.Load<Texture2D>("SplashScreen/SplashBG");
            _logo = Content.Load<Texture2D>("SplashScreen/IEB_Logo");
            _start = Content.Load<Texture2D>("SplashScreen/start");
            _click = Content.Load<SoundEffect>("Audios/minecraft_click").CreateInstance();
            _click.Volume = Singleton.Instance.SFX_Volume;

            _BGM = Content.Load<Song>("Audios/Soviet March");
            MediaPlayer.IsRepeating = true;
            MediaPlayer.Volume = Singleton.Instance.BGM_Volume;
            MediaPlayer.Play(_BGM);
        }

        public override void UnloadContent()
        {
            base.UnloadContent();
        }

        public override void Update(GameTime gameTime)
        {
            _timer += (float)gameTime.ElapsedGameTime.Ticks / TimeSpan.TicksPerSecond;

            Singleton.Instance.mousePreviose = Singleton.Instance.mouseCurrent;
            Singleton.Instance.mouseCurrent = Mouse.GetState();

            if (_timer >= _timePerUpdate)
            {
                if (_show)
                {
                    _alpha += 5;
                    if (_alpha >= 255)
                    {
                        _show = false;                     
                    }
                }
                else
                {
                    _alpha -= 5;
                    if (_alpha <= 0)
                    {
                        _show = true;                       
                    }
                }              
                _timer -= _timePerUpdate;
                _color.A = (byte)_alpha;
            }

            if (!_fadeFinish)
            {
                _fadeLogo += 2;
                if (_fadeLogo >= 250) _fadeFinish = true;
            }

            //transition to PlayScreen
            if (_fadeFinish)
            {

                if (Singleton.Instance.mouseCurrent.LeftButton == ButtonState.Pressed
                    && Singleton.Instance.mousePreviose.LeftButton == ButtonState.Released)
                {
                    _click.Play();
                    Screen.Instance.LoadScreen(Screen.GameScreens.PlayScreen);
                }
            }
            base.Update(gameTime);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_BG, Vector2.Zero, Color.White);
            spriteBatch.Draw(_logo, new Vector2((Singleton.Instance._GameScreen.X - _logo.Width) / 2.6f, 100), null
                , new Color(255, 255, 255, _fadeLogo), 0f, Vector2.Zero, 1.5f, SpriteEffects.None, 0f);
            spriteBatch.Draw(_start, new Vector2((Singleton.Instance._GameScreen.X - _start.Width) / 2, 450), null
                , Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            spriteBatch.Draw(_start, new Vector2((Singleton.Instance._GameScreen.X - _start.Width) / 2, 450), null
                , _color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }
    }
}
