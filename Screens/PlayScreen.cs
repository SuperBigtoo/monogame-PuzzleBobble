using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;
using IncPuzzleBobble.GameObjects;
using Microsoft.Xna.Framework.Media;

namespace IncPuzzleBobble.Screens
{
    internal class PlayScreen : ScreenPlate
    {
        private Texture2D _BG, _Black, _Ceilling, _bobbleTexture, _chocoBoomTexture, _incBoi, _incGunTexture
            , _incGunTexture_top, _gameOverTexture, _gameWinTexture;
        private SpriteFont _Font;
        private Vector2 _fontSize;
        private Bobble[,] _bobbles = new Bobble[9, 8];
        private Color _color;
        private IncGun _incGun;
        private SoundEffectInstance _popSFX, _chocoBoomSFX, _click, _shooting;
        private SoundEffectInstance[] _bobbleStickSFX = new SoundEffectInstance[4];
        private SoundEffectInstance[] _incSound = new SoundEffectInstance[6];
        private Song _BGM;
        private Random _random = new Random();

        private float _Timer = 0f;
        private float _timerOne = 0f;
        private float _timerTwo = 0f;
        private float _timerPerUpdate = 0.05f;
        private float _tickPerUpdate = 60f; //next time “Ceiling dropping”
        private int _rdSound;
        private int _wave = Singleton.Instance.Wave;
        private int _level = Singleton.Instance.Level;
        private bool _ceilingDrop = Singleton.Instance.CeilingDrop;
        private float _bestTime = Singleton.Instance.BestTime;

        private int _alpha = 255;
        private bool _fadeFinish = false;
        private bool _gameOver = false;
        private bool _gameWin = false;
        private bool _clear = false;

        public void Initial()
        {
            SetWave(_level);
            _color = new Color(255, 255, 255, _alpha);
            for (int i = 0; i < 2; i++) 
            {
                for (int j = 0; j < 8 - (i % 2); j++) 
                {
                    _bobbles[i, j] = new Bobble(_bobbleTexture)
                    {
                        _name = "Bobble",
                        _position = new Vector2((j * 80) + ((i % 2) == 0 ? 320 : 360), (i * 70) + 40),
                        _color = GetRandomColor(),
                        IsActive = false
                    };
                }
            }

            _click.Volume = Singleton.Instance.SFX_Volume;
            _shooting.Volume = Singleton.Instance.SFX_Volume;
            _incSound[1].Volume = Singleton.Instance.SFX_Volume;
            _popSFX.Volume = Singleton.Instance.SFX_Volume;
            _bobbleStickSFX[0].Volume = Singleton.Instance.SFX_Volume;
            _bobbleStickSFX[1].Volume = Singleton.Instance.SFX_Volume;
            _bobbleStickSFX[2].Volume = Singleton.Instance.SFX_Volume;
            _bobbleStickSFX[3].Volume = Singleton.Instance.SFX_Volume;
            _chocoBoomSFX.Volume = Singleton.Instance.SFX_Volume;

            _incGun = new IncGun(_incGunTexture, _incGunTexture_top, _bobbleTexture, _chocoBoomTexture, _incBoi)
            {
                _name = "Inc",
                _position = new Vector2(Singleton.Instance._GameScreen.X / 2 - _incGunTexture.Width / 2
                    , 700 - _incGunTexture.Height),
                _color = Color.White,
                _popSFX = _popSFX,
                _stickSFXList = _bobbleStickSFX,
                _shooting =  _shooting,
                _shootingChoco = _incSound[1],
                _chocoBoomSFX = _chocoBoomSFX,
                IsActive = true,
            };
        }

        public override void LoadContent()
        {
            base.LoadContent();
            _BG = Content.Load<Texture2D>("PlayScreen/PlayBG");
            _Black = Content.Load<Texture2D>("PlayScreen/Black");
            _Ceilling = Content.Load<Texture2D>("PlayScreen/Ceiling");
            _bobbleTexture = Content.Load<Texture2D>("PlayScreen/Egg_bubble");
            _chocoBoomTexture = Content.Load<Texture2D>("PlayScreen/chocoBoom");
            _incBoi = Content.Load<Texture2D>("PlayScreen/IncBoi");
            _incGunTexture = Content.Load<Texture2D>("PlayScreen/IncGun");
            _incGunTexture_top = Content.Load<Texture2D>("PlayScreen/IncGun_top");
            _gameOverTexture = Content.Load<Texture2D>("PlayScreen/GameOver");
            _gameWinTexture = Content.Load<Texture2D>("PlayScreen/GameWin");

            _Font = Content.Load<SpriteFont>("Font/GameFont");

            _click = Content.Load<SoundEffect>("Audios/minecraft_click").CreateInstance();
            _shooting = Content.Load<SoundEffect>("Audios/bow_shoot").CreateInstance();
            _popSFX = Content.Load<SoundEffect>("Audios/pop-cat-original").CreateInstance();
            _bobbleStickSFX[0] = Content.Load<SoundEffect>("Audios/StoneBreakingPlacing_1").CreateInstance();
            _bobbleStickSFX[1] = Content.Load<SoundEffect>("Audios/StoneBreakingPlacing_2").CreateInstance();
            _bobbleStickSFX[2] = Content.Load<SoundEffect>("Audios/StoneBreakingPlacing_3").CreateInstance();
            _bobbleStickSFX[3] = Content.Load<SoundEffect>("Audios/StoneBreakingPlacing_4").CreateInstance();
            _chocoBoomSFX = Content.Load<SoundEffect>("Audios/Minecraft_GlassBreak").CreateInstance();
            _incSound[0] = Content.Load<SoundEffect>("Audios/IncSound/die").CreateInstance();          
            _incSound[1] = Content.Load<SoundEffect>("Audios/IncSound/ChocoShoot").CreateInstance();
            _incSound[2] = Content.Load<SoundEffect>("Audios/IncSound/A_plus_Plss").CreateInstance();
            _incSound[3] = Content.Load<SoundEffect>("Audios/IncSound/GoodJobBoi").CreateInstance();
            _incSound[4] = Content.Load<SoundEffect>("Audios/IncSound/WannaTravel").CreateInstance();
            _incSound[5] = Content.Load<SoundEffect>("Audios/IncSound/WinForSure").CreateInstance();

            _BGM = Content.Load<Song>("Audios/samsung_ringtone");
            MediaPlayer.IsRepeating = true;
            MediaPlayer.Volume = Singleton.Instance.BGM_2_Volume;
            MediaPlayer.Play(_BGM);

            Initial();
        }

        public override void UnloadContent()
        {
            base.UnloadContent();
        }

        public override void Update(GameTime gameTime)
        {
            if (!_gameOver && !_gameWin)
            {
                for (int i = 0; i < 9; i++)
                {
                    for (int j = 0; j < 8; j++)
                    {
                        if (_bobbles[i, j] != null) _bobbles[i, j].Update(gameTime, _bobbles);
                    }
                }
                _incGun.Update(gameTime, _bobbles);
                _Timer += (float)gameTime.ElapsedGameTime.Ticks / TimeSpan.TicksPerSecond;

                for (int i = 0; i < 8; i++)
                {
                    if (_bobbles[8, i] != null)
                    {
                        _gameOver = true;
                    }
                }

                //check flyin
                for (int i = 1; i < 9; i++)
                {
                    for (int j = 1; j < 7 - (i % 2); j++)
                    {
                        if (i % 2 != 0)
                        {
                            if (_bobbles[i - 1, j] == null && _bobbles[i - 1, j + 1] == null)
                            {
                                _bobbles[i, j] = null;
                            }
                            if (_bobbles[i, 1] == null && _bobbles[i - 1, 0] == null && _bobbles[i - 1, 1] == null)
                            {
                                _bobbles[i, 0] = null;
                            }
                            if (_bobbles[i, 5] == null && _bobbles[i - 1, 7] == null && _bobbles[i - 1, 6] == null)
                            {
                                _bobbles[i, 6] = null;
                            }
                        }
                        else
                        {
                            if (_bobbles[i - 1, j - 1] == null && _bobbles[i - 1, j] == null)
                            {
                                _bobbles[i, j] = null;
                            }
                            if (_bobbles[i - 1, 0] == null && _bobbles[i, 1] == null)
                            {
                                _bobbles[i, 0] = null;
                            }
                            if (_bobbles[i - 1, 6] == null && _bobbles[i, 6] == null)
                            {
                                _bobbles[i, 7] = null;
                            }
                        }
                    }
                }
                _timerTwo += (float)gameTime.ElapsedGameTime.Ticks / TimeSpan.TicksPerSecond;

                if (_timerTwo >= _tickPerUpdate)
                {
                    //check game over before scroll
                    for (int i = 6; i < 9; i++)
                    {
                        for (int j = 0; j < 8 - (i % 2); j++)
                        {
                            if (_bobbles[i, j] != null)
                            {
                                _gameOver = true;
                            }
                        }
                    }

                    //scroll position
                    for (int i = 5; i >= 0; i--)
                    {
                        for (int j = 0; j < 8 - (i % 2); j++)
                        {
                            _bobbles[i + 2, j] = _bobbles[i, j];
                        }
                    }

                    //draw new scroll position
                    for (int i = 0; i < 9; i++)
                    {
                        for (int j = 0; j < 8 - (i % 2); j++)
                        {
                            if (_bobbles[i, j] != null)
                            {
                                _bobbles[i, j]._position = new Vector2((j * 80) + ((i % 2) == 0 ? 320 : 360)
                                    , (i * 70) + 40);
                            }
                        }
                    }

                    //random ball after scroll
                    if (_wave > 0)
                    {
                        for (int i = 0; i < 2; i++)
                        {
                            for (int j = 0; j < 8 - (i % 2); j++)
                            {
                                _bobbles[i, j] = new Bobble(_bobbleTexture)
                                {
                                    _name = "Bobble",
                                    _position = new Vector2((j * 80) + ((i % 2) == 0 ? 320 : 360), (i * 70) + 40),
                                    _color = GetRandomColor(),
                                    IsActive = false
                                };
                            }
                        }
                        _wave--;
                        Singleton.Instance.Wave = _wave;
                    }
                    else //ceiling drop
                    {
                        for (int i = 0; i < 2; i++)
                        {
                            for (int j = 0; j < 8 - (i % 2); j++)
                            {
                                _bobbles[i, j] = new Bobble(_Ceilling)
                                {
                                    _name = "Ceiling",
                                    _position = new Vector2((j * 80) + ((i % 2) == 0 ? 320 : 360), (i * 70) + 40),
                                    _color = Color.Gray,
                                    IsActive = false
                                };
                            }
                        }
                        _ceilingDrop = true;
                        Singleton.Instance.CeilingDrop = _ceilingDrop;
                    }
                    _timerTwo -= _tickPerUpdate;
                }
                _gameWin = CheckWin(_bobbles);
                _bestTime = _Timer;
            }
            else if (!_gameOver && _gameWin && _level < 5)
            {
                if (!_clear)
                {
                    _rdSound = _random.Next(2, 5);
                    _incSound[_rdSound].Volume = Singleton.Instance.SFX_Volume;
                    _incSound[_rdSound].Play();
                    Singleton.Instance.BestScore += Singleton.Instance.Score;
                    Singleton.Instance.BestTime += _bestTime;
                    _clear = true;
                }
                Singleton.Instance.mousePreviose = Singleton.Instance.mouseCurrent;
                Singleton.Instance.mouseCurrent = Mouse.GetState();

                if (Singleton.Instance.mouseCurrent.LeftButton == ButtonState.Pressed
                    && Singleton.Instance.mousePreviose.LeftButton == ButtonState.Released)
                {
                    _click.Play();
                    Singleton.Instance.Score = 0;
                    Singleton.Instance.Wave = 0;
                    Singleton.Instance.CeilingDrop = false;
                    Singleton.Instance.Level++;
                    Screen.Instance.LoadScreen(Screen.GameScreens.PlayScreen);
                }
            }
            else if (_gameOver && !_gameWin || _gameWin && _level == 5)
            {
                if (!_clear)
                {
                    if (_gameWin)
                    {
                        _rdSound = _random.Next(2, 5);
                        _incSound[_rdSound].Volume = Singleton.Instance.SFX_Volume;
                        _incSound[_rdSound].Play();
                    }
                    else
                    {
                        _incSound[0].Volume = Singleton.Instance.SFX_Volume;
                        _incSound[0].Play();
                    }
                    Singleton.Instance.BestScore += Singleton.Instance.Score;
                    Singleton.Instance.BestTime += _bestTime;
                    _clear = true;
                }
                Singleton.Instance.mousePreviose = Singleton.Instance.mouseCurrent;
                Singleton.Instance.mouseCurrent = Mouse.GetState();

                if (Singleton.Instance.mouseCurrent.LeftButton == ButtonState.Pressed
                    && Singleton.Instance.mousePreviose.LeftButton == ButtonState.Released)
                {
                    _click.Play();
                    Singleton.Instance.BestScore = 0;
                    Singleton.Instance.BestTime = 0;
                    Singleton.Instance.Score = 0;
                    Singleton.Instance.Wave = 0;
                    Singleton.Instance.CeilingDrop = false;
                    Singleton.Instance.Level = 1;
                    Screen.Instance.LoadScreen(Screen.GameScreens.StartScreen);
                }
            }

            //fade out
            if (!_fadeFinish)
            {
                _timerOne += (float)gameTime.ElapsedGameTime.Ticks / TimeSpan.TicksPerSecond;
                if (_timerOne >= _timerPerUpdate)
                {
                    _alpha -= 5;
                    _timerOne -= _timerPerUpdate;
                    if (_alpha <= 5)
                    {
                        _fadeFinish = true;
                    }
                    _color.A = (byte)_alpha;
                }
            }
            base.Update(gameTime);
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_BG, Vector2.Zero, Color.White);

            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (_bobbles[i, j] != null)
                    {
                        _bobbles[i, j].Draw(spriteBatch);
                    }
                }
            }
            _incGun.Draw(spriteBatch);

            spriteBatch.DrawString(_Font, "Score : " + Singleton.Instance.Score, new Vector2(1080, 350), _color);
            spriteBatch.DrawString(_Font, "Time : " + _Timer.ToString("F"), new Vector2(1080, 370), _color);

            spriteBatch.DrawString(_Font, "Level : " + _level, new Vector2(70, 340), _color);
            spriteBatch.DrawString(_Font, "Wave Remain : " + _wave, new Vector2(70, 360), _color); 
            spriteBatch.DrawString(_Font, "Next Time : " + (_tickPerUpdate - _timerTwo).ToString("F"), new Vector2(70, 380), _color);

            if (_gameOver)
            {
                spriteBatch.Draw(_Black, Vector2.Zero, new Color(255, 255, 255, 210));
                spriteBatch.Draw(_gameOverTexture, new Vector2((Singleton.Instance._GameScreen.X - _gameOverTexture.Width) / 1.775f
                    , (Singleton.Instance._GameScreen.Y - _gameOverTexture.Height) / 2.75f), null, _color, 0f, Vector2.Zero, 0.5f, SpriteEffects.None, 0f);
                _fontSize = _Font.MeasureString("Game Over");
                spriteBatch.DrawString(_Font, "Game Over", new Vector2(Singleton.Instance._GameScreen.X / 2 - _fontSize.X / 2, 320), _color);
                _fontSize = _Font.MeasureString("Best Score" + Singleton.Instance.BestScore);
                spriteBatch.DrawString(_Font, "Best Score : " + Singleton.Instance.BestScore, new Vector2(Singleton.Instance._GameScreen.X / 2 - _fontSize.X / 2, 350), _color);
                _fontSize = _Font.MeasureString("Best Time" + Singleton.Instance.BestTime.ToString("F"));
                spriteBatch.DrawString(_Font, "Best Time: " + Singleton.Instance.BestTime.ToString("F"), new Vector2(Singleton.Instance._GameScreen.X / 2 - _fontSize.X / 2, 380), _color);
            }

            if (!_gameOver && _gameWin && _level < 5)
            {
                spriteBatch.Draw(_Black, Vector2.Zero, new Color(255, 255, 255, 210));
                spriteBatch.Draw(_gameWinTexture, new Vector2((Singleton.Instance._GameScreen.X - _gameWinTexture.Width) / 1.775f
                    , (Singleton.Instance._GameScreen.Y - _gameWinTexture.Height) / 2.75f), null, _color, 0f, Vector2.Zero, 0.5f, SpriteEffects.None, 0f);
                _fontSize = _Font.MeasureString("Game Over");
                _fontSize = _Font.MeasureString("Level Clear");
                spriteBatch.DrawString(_Font, "Level Clear", new Vector2(Singleton.Instance._GameScreen.X / 2 - _fontSize.X / 2, 320), _color);
                _fontSize = _Font.MeasureString("Best Score" + Singleton.Instance.BestScore);
                spriteBatch.DrawString(_Font, "Best Score : " + Singleton.Instance.BestScore, new Vector2(Singleton.Instance._GameScreen.X / 2 - _fontSize.X / 2, 350), _color);
                _fontSize = _Font.MeasureString("Best Time" + Singleton.Instance.BestTime.ToString("F"));
                spriteBatch.DrawString(_Font, "Best Time: " + Singleton.Instance.BestTime.ToString("F"), new Vector2(Singleton.Instance._GameScreen.X / 2 - _fontSize.X / 2, 380), _color);
            }
            else if (_gameWin && _level == 5)
            {
                spriteBatch.Draw(_Black, Vector2.Zero, new Color(255, 255, 255, 210));
                spriteBatch.Draw(_gameWinTexture, new Vector2((Singleton.Instance._GameScreen.X - _gameWinTexture.Width) / 1.775f
                    , (Singleton.Instance._GameScreen.Y - _gameWinTexture.Height) / 2.75f), null, _color, 0f, Vector2.Zero, 0.5f, SpriteEffects.None, 0f);
                _fontSize = _Font.MeasureString("Game Win");
                spriteBatch.DrawString(_Font, "Game Win", new Vector2(Singleton.Instance._GameScreen.X / 2 - _fontSize.X / 2, 320), _color);
                _fontSize = _Font.MeasureString("Best Score" + Singleton.Instance.BestScore);
                spriteBatch.DrawString(_Font, "Best Score : " + Singleton.Instance.BestScore, new Vector2(Singleton.Instance._GameScreen.X / 2 - _fontSize.X / 2, 350), _color);
                _fontSize = _Font.MeasureString("Best Time" + Singleton.Instance.BestTime.ToString("F"));
                spriteBatch.DrawString(_Font, "Best Time: " + Singleton.Instance.BestTime.ToString("F"), new Vector2(Singleton.Instance._GameScreen.X / 2 - _fontSize.X / 2, 380), _color);
            }

            if (!_fadeFinish)
            {
                spriteBatch.Draw(_Black, Vector2.Zero, _color);
            }
        }

        public bool CheckWin(Bobble[,] bobble) 
        {
            for (int i = 0; i < 9; i++) 
            {
                for (int j = 0; j < 8 - (i % 2); j++) 
                {
                    if (bobble[i, j] != null && bobble[i, j]._color != Color.Gray)
                    {
                        return false;
                    }
                }
            }
            if (_wave != 0)
            {
                _tickPerUpdate = _timerTwo;
                return false;
            }

            return true;
        }

        public Color GetRandomColor()
        {
            Color color = Color.Black;
            switch (_random.Next(0, 6))
            {
                case 0:
                    color = Color.Orange;
                    break;
                case 1:
                    color = Color.Blue;
                    break;
                case 2:
                    color = Color.Yellow;
                    break;
                case 3:
                    color = Color.Red;
                    break;
                case 4:
                    color = Color.Green;
                    break;
                case 5:
                    color = Color.Purple;
                    break;
            }
            return color;
        }

        public void SetWave(int level)
        {
            switch (level)
            {
                case 1:
                    _wave = 1;
                    break;
                case 2:
                    _wave = 2;
                    break;
                case 3:
                    _wave = 3;
                    break;
                case 4:
                    _wave = 4;
                    break;
                case 5:
                    _wave = 5;
                    break;
            }
            Singleton.Instance.Wave = _wave;
        }
    }
}
