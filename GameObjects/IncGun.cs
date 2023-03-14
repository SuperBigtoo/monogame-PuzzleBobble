using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;

namespace IncPuzzleBobble.GameObjects
{
    internal class IncGun : GameObject
    {
        private Texture2D _gunTop, _incBoi, _bobbleTexture, _chocoBoomTexture;
        private Random _random = new Random();
        private Bobble _holdingBobble;
        private int _chocoCount;
        private Color _colorInc;
        private float _angle;

        public SoundEffectInstance _popSFX, _shooting, _shootingChoco, _chocoBoomSFX;
        public SoundEffectInstance[] _stickSFXList;

        public IncGun(Texture2D incGunTexture, Texture2D GunTop, Texture2D bobble, Texture2D choco, Texture2D incBoi) : base(incGunTexture)
        {
            _bobbleTexture = bobble;
            _chocoBoomTexture = choco;
            _gunTop = GunTop;
            _incBoi = incBoi;
            _chocoCount = 1;
            _colorInc = GetRandomColor();
        }

        public override void Update(GameTime gameTime, Bobble[,] gameObject)
        {
            Singleton.Instance.mousePreviose = Singleton.Instance.mouseCurrent;
            Singleton.Instance.mouseCurrent = Mouse.GetState();

            if (Singleton.Instance.mouseCurrent.Y < 625)
            {
                _angle = (float)Math.Atan2((_position.Y + _texture.Height / 2) - Singleton.Instance.mouseCurrent.Y
                    , (_position.X + _texture.Width / 2) - Singleton.Instance.mouseCurrent.X);

                if (!Singleton.Instance.Shooting && Singleton.Instance.mouseCurrent.LeftButton == ButtonState.Pressed
                    && Singleton.Instance.mousePreviose.LeftButton == ButtonState.Released)
                {
                    //if ChocoBoom
                    if (Singleton.Instance.Score / (_chocoCount * 1200) >= 1)
                    {
                        _holdingBobble = new Bobble(_chocoBoomTexture)
                        {
                            _name = "ChocoBoom",
                            _position = new Vector2(Singleton.Instance._GameScreen.X / 2 - _bobbleTexture.Width / 2
                                , 700 - _bobbleTexture.Height),
                            _popSFX = _chocoBoomSFX,
                            _stickSFXList = _stickSFXList,
                            _color = _colorInc,
                            IsActive = true,
                            _angle = _angle + MathHelper.Pi,
                            _speed = 1000
                        };
                        _chocoCount++;
                    }
                    else
                    {
                        _holdingBobble = new Bobble(_bobbleTexture)
                        {
                            _name = "Bobble",
                            _position = new Vector2(Singleton.Instance._GameScreen.X / 2 - _bobbleTexture.Width / 2
                                , 700 - _bobbleTexture.Height),
                            _popSFX = _popSFX,
                            _stickSFXList = _stickSFXList,
                            _color = _colorInc,
                            IsActive = true,
                            _angle = _angle + MathHelper.Pi,
                            _speed = 1000
                        };
                        
                    }
                    if (_holdingBobble._name.Equals("ChocoBoom"))
                    {
                        _shootingChoco.Play();
                    }
                    else
                    {
                        _shooting.Play();
                    }
                    _colorInc = GetRandomColor();
                    Singleton.Instance.Shooting = true;
                }
            }
            if (Singleton.Instance.Shooting)
            {
                _holdingBobble.Update(gameTime, gameObject);
                if (Singleton.Instance.Score / (_chocoCount * 1200) >= 1) _colorInc = Color.White;
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, _position + new Vector2(50, 50), null, Color.White, _angle + MathHelper.ToRadians(-90f)
                , new Vector2(50, 50), 1.5f, SpriteEffects.None, 0f);

            if (!Singleton.Instance.Shooting)
            {
                if (Singleton.Instance.Score / (_chocoCount * 1200) >= 1)
                {
                    spriteBatch.Draw(_chocoBoomTexture, new Vector2(Singleton.Instance._GameScreen.X / 2 - _bobbleTexture.Width / 2
                        , 700 - _bobbleTexture.Height), _colorInc);
                }
                else
                {
                    spriteBatch.Draw(_bobbleTexture, new Vector2(Singleton.Instance._GameScreen.X / 2 - _bobbleTexture.Width / 2
                        , 700 - _bobbleTexture.Height), _colorInc);
                }
            }
            else
            {
                _holdingBobble.Draw(spriteBatch);
            }

            spriteBatch.Draw(_gunTop, _position + new Vector2(50, 50), null, Color.White, _angle + MathHelper.ToRadians(-90f)
                , new Vector2(50, 50), 1.5f, SpriteEffects.None, 0f);
            spriteBatch.Draw(_incBoi, _position - new Vector2(80, 40), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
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
    }
}
