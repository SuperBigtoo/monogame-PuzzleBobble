using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace IncPuzzleBobble.GameObjects
{
    internal class Bobble : GameObject
    {
        public float _speed;
        public float _angle;
        private int _rdIndex;
        private bool _chocoOnTop = false;
        private bool _chocoBoomShoot = false;

        private Random _random = new Random();

        public SoundEffectInstance _popSFX;
        public SoundEffectInstance[] _stickSFXList;

        public Bobble(Texture2D _texture) : base(_texture) { }

        public override void Update(GameTime gameTime, Bobble[,] gameObject)
        {
            if (IsActive)
            {
                _velocity.X = (float)Math.Cos(_angle) * _speed;
                _velocity.Y = (float)Math.Sin(_angle) * _speed;
                _position += _velocity * gameTime.ElapsedGameTime.Ticks / TimeSpan.TicksPerSecond;
                DetectCollision(gameObject);

                if (_position.Y <= 40)
                {
                    IsActive = false;
                    if (_position.X > 880)
                    {
                        if (_name.Equals("ChocoBoom"))
                        {
                            _chocoOnTop = true;
                            _chocoBoomShoot = true;
                            gameObject[0, 7] = this;
                            CheckRemoveChoco(gameObject, new Vector2(7, 0), _chocoOnTop);
                        }
                        else
                        {
                            gameObject[0, 7] = this;
                            _position = new Vector2((7 * 80) + 320, (0 * 70) + 40);
                        }
                    }
                    else if (_position.X > 800)
                    {
                        if (_name.Equals("ChocoBoom"))
                        {
                            _chocoOnTop = true;
                            _chocoBoomShoot = true;
                            gameObject[0, 6] = this;
                            CheckRemoveChoco(gameObject, new Vector2(6, 0), _chocoOnTop);
                        }
                        else
                        {
                            gameObject[0, 6] = this;
                            _position = new Vector2((6 * 80) + 320, (0 * 70) + 40);
                        }
                    }
                    else if (_position.X > 720)
                    {
                        if (_name.Equals("ChocoBoom"))
                        {
                            _chocoOnTop = true;
                            _chocoBoomShoot = true;
                            gameObject[0, 5] = this;
                            CheckRemoveChoco(gameObject, new Vector2(5, 0), _chocoOnTop);
                        }
                        else
                        {
                            gameObject[0, 5] = this;
                            _position = new Vector2((5 * 80) + 320, (0 * 70) + 40);
                        }
                    }
                    else if (_position.X > 640)
                    {
                        if (_name.Equals("ChocoBoom"))
                        {
                            _chocoOnTop = true;
                            _chocoBoomShoot = true;
                            gameObject[0, 4] = this;
                            CheckRemoveChoco(gameObject, new Vector2(4, 0), _chocoOnTop);
                        }
                        else
                        {
                            gameObject[0, 4] = this;
                            _position = new Vector2((4 * 80) + 320, (0 * 70) + 40);
                        }
                    }
                    else if (_position.X > 560)
                    {
                        if (_name.Equals("ChocoBoom"))
                        {
                            _chocoOnTop = true;
                            _chocoBoomShoot = true;
                            gameObject[0, 3] = this;
                            CheckRemoveChoco(gameObject, new Vector2(3, 0), _chocoOnTop);
                        }
                        else
                        {
                            gameObject[0, 3] = this;
                            _position = new Vector2((3 * 80) + 320, (0 * 70) + 40);
                        }
                    }
                    else if (_position.X > 480)
                    {
                        if (_name.Equals("ChocoBoom"))
                        {
                            _chocoOnTop = true;
                            _chocoBoomShoot = true;
                            gameObject[0, 2] = this;
                            CheckRemoveChoco(gameObject, new Vector2(2, 0), _chocoOnTop);
                        }
                        else
                        {
                            gameObject[0, 2] = this;
                            _position = new Vector2((2 * 80) + 320, (0 * 70) + 40);
                        }
                    }
                    else if (_position.X > 400)
                    {
                        if (_name.Equals("ChocoBoom"))
                        {
                            _chocoOnTop = true;
                            _chocoBoomShoot = true;
                            gameObject[0, 1] = this;
                            CheckRemoveChoco(gameObject, new Vector2(1, 0), _chocoOnTop);
                        }
                        else
                        {
                            gameObject[0, 1] = this;
                            _position = new Vector2((1 * 80) + 320, (0 * 70) + 40);
                        }
                    }
                    else if (_position.X > 320)
                    {
                        if (_name.Equals("ChocoBoom"))
                        {
                            _chocoOnTop = true;
                            _chocoBoomShoot = true;
                            gameObject[0, 0] = this;
                            CheckRemoveChoco(gameObject, new Vector2(0, 0), _chocoOnTop);
                        }
                        else
                        {
                            gameObject[0, 0] = this;
                            _position = new Vector2((0 * 80) + 320, (0 * 70) + 40);
                        }
                    }
                    Singleton.Instance.Shooting = false;

                    if (_name.Equals("ChocoBoom"))
                    {
                        _popSFX.Volume = Singleton.Instance.SFX_Volume;
                        _popSFX.Play();
                    }
                    else
                    {
                        _rdIndex = _random.Next(0, 3);
                        _stickSFXList[_rdIndex].Volume = Singleton.Instance.SFX_Volume;
                        _stickSFXList[_rdIndex].Play();
                    }
                }            

                if (_position.X <= 325)
                {
                    _angle = -_angle;
                    _angle += MathHelper.ToRadians(180);
                }

                if (_position.X + _texture.Width >= 960)
                {
                    _angle = -_angle;
                    _angle += MathHelper.ToRadians(180);
                }
            }
        }

        private void DetectCollision(Bobble[,] gameObject) 
        {
            for (int i = 0; i < 9; i++) 
            {
                for (int j = 0; j < 8; j++) 
                {
                    if (gameObject[i, j] != null && !gameObject[i, j].IsActive)
                    {
                        if (CheckCollision(gameObject[i, j]) <= 70)
                        {
                            if (_position.X >= gameObject[i, j]._position.X)
                            {
                                if (i % 2 == 0)
                                {
                                    if (j == 7)
                                    {
                                        gameObject[i + 1, j - 1] = this;
                                        gameObject[i + 1, j - 1]._position = new Vector2(((j - 1) * 80) +
                                            (((i + 1) % 2) == 0 ? 320 : 360), ((i + 1) * 70) + 40);

                                        if (gameObject[i + 1, j - 1]._name.Equals("ChocoBoom"))
                                        {
                                            _chocoBoomShoot = true;
                                            CheckRemoveChoco(gameObject, new Vector2(j - 1, i + 1), _chocoOnTop);
                                        }
                                        else
                                        {
                                            CheckRemoveBobble(gameObject, _color, new Vector2(j - 1, i + 1));
                                        }
                                    }
                                    else
                                    {
                                        gameObject[i + 1, j] = this;
                                        gameObject[i + 1, j]._position = new Vector2((j * 80) +
                                            (((i + 1) % 2) == 0 ? 320 : 360), ((i + 1) * 70) + 40);

                                        if (gameObject[i + 1, j]._name.Equals("ChocoBoom"))
                                        {
                                            _chocoBoomShoot = true;
                                            CheckRemoveChoco(gameObject, new Vector2(j, i + 1), _chocoOnTop);
                                        }
                                        else
                                        {
                                            CheckRemoveBobble(gameObject, _color, new Vector2(j, i + 1));
                                        }
                                        
                                    }
                                }
                                else
                                {
                                    gameObject[i + 1, j + 1] = this;
                                    gameObject[i + 1, j + 1]._position = new Vector2(((j + 1) * 80) +
                                        (((i + 1) % 2) == 0 ? 320 : 360), ((i + 1) * 70) + 40);

                                    if (gameObject[i + 1, j + 1]._name.Equals("ChocoBoom"))
                                    {
                                        _chocoBoomShoot = true;
                                        CheckRemoveChoco(gameObject, new Vector2(j + 1, i + 1), _chocoOnTop);
                                    }
                                    else
                                    {
                                        CheckRemoveBobble(gameObject, _color, new Vector2(j + 1, i + 1));
                                    }
                                }
                            }
                            else
                            {
                                if (i % 2 == 0)
                                {
                                    gameObject[i + 1, j - 1] = this;
                                    gameObject[i + 1, j - 1]._position = new Vector2(((j - 1) * 80) +
                                        (((i + 1) % 2) == 0 ? 320 : 360), ((i + 1) * 70) + 40);

                                    if (gameObject[i + 1, j - 1]._name.Equals("ChocoBoom"))
                                    {
                                        _chocoBoomShoot = true;
                                        CheckRemoveChoco(gameObject, new Vector2(j - 1, i + 1), _chocoOnTop);
                                    }
                                    else
                                    {
                                        CheckRemoveBobble(gameObject, _color, new Vector2(j - 1, i + 1));
                                    }
                                }
                                else
                                {
                                    gameObject[i + 1, j] = this;
                                    gameObject[i + 1, j]._position = new Vector2((j * 80) +
                                        (((i + 1) % 2) == 0 ? 320 : 360), ((i + 1) * 70) + 40);

                                    if (gameObject[i + 1, j]._name.Equals("ChocoBoom"))
                                    {
                                        _chocoBoomShoot = true;
                                        CheckRemoveChoco(gameObject, new Vector2(j, i + 1), _chocoOnTop);
                                    }
                                    else
                                    {
                                        CheckRemoveBobble(gameObject, _color, new Vector2(j, i + 1));
                                    }
                                }
                            }
                            IsActive = false;
                            countScore(gameObject);
                            return;
                        }
                    }
                }
            }
        }

        public void countScore(Bobble[,] gameObject)
        {
            if (Singleton.Instance.removeBobble.Count >= 3 || _chocoBoomShoot)
            {
                Singleton.Instance.Score += Singleton.Instance.removeBobble.Count * 100;
                _popSFX.Volume = Singleton.Instance.SFX_Volume;
                _popSFX.Play();
                _chocoBoomShoot = false;
            }
            else if (Singleton.Instance.removeBobble.Count > 0)
            {
                _rdIndex = _random.Next(0, 3);
                _stickSFXList[_rdIndex].Volume = Singleton.Instance.SFX_Volume;
                _stickSFXList[_rdIndex].Play();
                foreach (Vector2 v in Singleton.Instance.removeBobble)
                {
                    gameObject[(int)v.Y, (int)v.X] = new Bobble(_texture)
                    {
                        _name = "Bobble",
                        _position = new Vector2((v.X * 80) + ((v.Y % 2) == 0 ? 320 : 360), (v.Y * 70) + 40),
                        _color = _color,
                        IsActive = false
                    };
                }
            }
            Singleton.Instance.removeBobble.Clear();
            Singleton.Instance.Shooting = false;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, _position, _color);
            base.Draw(spriteBatch);
        }

        public int CheckCollision(Bobble gameObject) 
        {
            return (int)Math.Sqrt(Math.Pow(_position.X - gameObject._position.X, 2) +
                Math.Pow(_position.Y - gameObject._position.Y, 2));
        }

        public void CheckRemoveBobble(Bobble[,] gameObject, Color colorTarget, Vector2 at) 
        {
            if ((at.X >= 0 && at.Y >= 0) && (at.X <= 7 && at.Y <= 8) && (gameObject[(int)at.Y, (int)at.X] != null
                && gameObject[(int)at.Y, (int)at.X]._color == colorTarget))
            {
                Singleton.Instance.removeBobble.Add(at);
                gameObject[(int)at.Y, (int)at.X] = null;
            }
            else
            {
                return;
            }

            CheckRemoveBobble(gameObject, colorTarget, new Vector2(at.X + 1, at.Y)); //check right
            CheckRemoveBobble(gameObject, colorTarget, new Vector2(at.X - 1, at.Y)); //check left

            if (at.Y % 2 == 0)
            {
                CheckRemoveBobble(gameObject, colorTarget, new Vector2(at.X, at.Y - 1)); // check top right
                CheckRemoveBobble(gameObject, colorTarget, new Vector2(at.X - 1, at.Y - 1)); //check top left
                CheckRemoveBobble(gameObject, colorTarget, new Vector2(at.X, at.Y + 1)); //check bottom right
                CheckRemoveBobble(gameObject, colorTarget, new Vector2(at.X - 1, at.Y + 1)); //check bottom left
            }
            else
            {
                CheckRemoveBobble(gameObject, colorTarget, new Vector2(at.X + 1, at.Y - 1)); // check top right
                CheckRemoveBobble(gameObject, colorTarget, new Vector2(at.X, at.Y - 1)); //check top left
                CheckRemoveBobble(gameObject, colorTarget, new Vector2(at.X + 1, at.Y + 1)); //check bottom right
                CheckRemoveBobble(gameObject, colorTarget, new Vector2(at.X, at.Y + 1)); //check bottom left
            }
        }

        public void CheckRemoveChoco(Bobble[,] gameObject, Vector2 at, bool chocoOnTop)
        {
            Vector2[] BoomArea = 
            {
                new Vector2(at.X, at.Y),            //0 - 2
                new Vector2(at.X + 1, at.Y),
                new Vector2(at.X - 1, at.Y),
                new Vector2(at.X, at.Y - 1),        //3 - 6
                new Vector2(at.X - 1, at.Y - 1),
                new Vector2(at.X, at.Y + 1),
                new Vector2(at.X - 1, at.Y + 1),
                new Vector2(at.X + 1, at.Y - 1),    //7 - 10
                new Vector2(at.X, at.Y - 1),
                new Vector2(at.X + 1, at.Y + 1),
                new Vector2(at.X, at.Y + 1)
            };

            if ((at.X >= 0 && at.Y >= 0) && (at.X <= 7 && at.Y <= 8) && (gameObject[(int)at.Y, (int)at.X] != null))
            {
                Singleton.Instance.removeBobble.Add(BoomArea[0]);
                gameObject[(int)BoomArea[0].Y, (int)BoomArea[0].X] = null;

                if (chocoOnTop)
                {
                    if (at.X == 0)
                    {
                        if (!CheckNullBobble(gameObject, BoomArea[1])) 
                        {
                            Singleton.Instance.removeBobble.Add(BoomArea[1]);
                            gameObject[(int)BoomArea[1].Y, (int)BoomArea[1].X] = null;
                        }                 
                    }
                    else if (at.X == 7)
                    {
                        if (!CheckNullBobble(gameObject, BoomArea[2]))
                        {
                            Singleton.Instance.removeBobble.Add(BoomArea[2]);
                            gameObject[(int)BoomArea[2].Y, (int)BoomArea[2].X] = null;
                        }
                    }
                    else
                    {
                        for (int i = 1; i <= 2; i++)
                        {
                            if (!CheckNullBobble(gameObject, BoomArea[i]))
                            {
                                Singleton.Instance.removeBobble.Add(BoomArea[i]);
                                gameObject[(int)BoomArea[i].Y, (int)BoomArea[i].X] = null;
                            }
                        }
                    }
                }
                else
                {
                    if (at.X == 0)
                    {
                        if (!CheckNullBobble(gameObject, BoomArea[1]))
                        {
                            Singleton.Instance.removeBobble.Add(BoomArea[1]);
                            gameObject[(int)BoomArea[1].Y, (int)BoomArea[1].X] = null;
                        }
                    }
                    else if (at.X == 7)
                    {
                        if (!CheckNullBobble(gameObject, BoomArea[2]))
                        {
                            Singleton.Instance.removeBobble.Add(BoomArea[2]);
                            gameObject[(int)BoomArea[2].Y, (int)BoomArea[2].X] = null;
                        }
                    }
                    else
                    {
                        for (int i = 1; i <= 2; i++)
                        {
                            if (!CheckNullBobble(gameObject, BoomArea[i]))
                            {
                                Singleton.Instance.removeBobble.Add(BoomArea[i]);
                                gameObject[(int)BoomArea[i].Y, (int)BoomArea[i].X] = null;
                            }
                        }
                    }

                    if (Singleton.Instance.CeilingDrop)
                    {
                        if (at.Y % 2 == 0)
                        {
                            if (gameObject[(int)at.Y - 1, (int)at.X] == null || gameObject[(int)at.Y - 1, (int)at.X]._color != Color.Gray)
                            {
                                for (int i = 3; i < 7; i++)
                                {
                                    if (!CheckNullBobble(gameObject, BoomArea[i]))
                                    {
                                        Singleton.Instance.removeBobble.Add(BoomArea[i]);
                                        gameObject[(int)BoomArea[i].Y, (int)BoomArea[i].X] = null;
                                    }
                                }
                            }
                            else
                            {
                                for (int i = 5; i < 7; i++)
                                {
                                    if (!CheckNullBobble(gameObject, BoomArea[i]))
                                    {
                                        Singleton.Instance.removeBobble.Add(BoomArea[i]);
                                        gameObject[(int)BoomArea[i].Y, (int)BoomArea[i].X] = null;
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (gameObject[(int)at.Y - 1, (int)at.X] == null || gameObject[(int)at.Y - 1, (int)at.X]._color != Color.Gray)
                            {
                                for (int i = 7; i < 11; i++)
                                {
                                    if (!CheckNullBobble(gameObject, BoomArea[i]))
                                    {
                                        Singleton.Instance.removeBobble.Add(BoomArea[i]);
                                        gameObject[(int)BoomArea[i].Y, (int)BoomArea[i].X] = null;
                                    }
                                }
                            }
                            else// if (gameObject[(int)at.Y - 1, (int)at.X]._color == Color.Gray)
                            {
                                for (int i = 9; i < 11; i++)
                                {
                                    if (!CheckNullBobble(gameObject, BoomArea[i]))
                                    {
                                        Singleton.Instance.removeBobble.Add(BoomArea[i]);
                                        gameObject[(int)BoomArea[i].Y, (int)BoomArea[i].X] = null;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        if (at.Y % 2 == 0)
                        {
                            for (int i = 3; i < 7; i++)
                            {
                                if (!CheckNullBobble(gameObject, BoomArea[i]))
                                {
                                    Singleton.Instance.removeBobble.Add(BoomArea[i]);
                                    gameObject[(int)BoomArea[i].Y, (int)BoomArea[i].X] = null;
                                }
                            }
                        }
                        else
                        {
                            for (int i = 7; i < 11; i++)
                            {
                                if (!CheckNullBobble(gameObject, BoomArea[i]))
                                {
                                    Singleton.Instance.removeBobble.Add(BoomArea[i]);
                                    gameObject[(int)BoomArea[i].Y, (int)BoomArea[i].X] = null;
                                }
                            }
                        }
                    }
                }
            }       
        }

        public bool CheckNullBobble(Bobble[,] gameObject, Vector2 vec)
        {
            if (gameObject[(int)vec.Y, (int)vec.X] == null)
            {
                return true;
            }
            return false;
        }
    }
}
