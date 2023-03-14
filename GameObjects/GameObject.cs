using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace IncPuzzleBobble.GameObjects
{
    internal class GameObject
    {
        protected Texture2D _texture;

        public Vector2 _position;
        public Vector2 _scale;
        public Vector2 _velocity;
        public float _rotation;
        public Color _color;

        public string _name;

        public bool IsActive;

        public Rectangle Rectangle 
        {
            get 
            {
                return new Rectangle((int)_position.X, (int)_position.Y, _texture.Width, _texture.Height);
            }
        }

        public GameObject(Texture2D _texture) 
        {
            this._texture = _texture;
            _position = Vector2.Zero;
            _scale = Vector2.One;
            _rotation = 0f;
            IsActive = true;
        }

        public virtual void Update(GameTime gameTime, Bobble[,] gameObject) { }

        public virtual void Draw(SpriteBatch spriteBatch) { }
    }
}
