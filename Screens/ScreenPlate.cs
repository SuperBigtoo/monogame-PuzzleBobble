using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace IncPuzzleBobble.Screens
{
    internal class ScreenPlate
    {
        protected ContentManager Content;

        public virtual void LoadContent() 
        {
            Content = new ContentManager(Screen.Instance.Content.ServiceProvider, "Content");
        }

        public virtual void UnloadContent() 
        {
            Content.Unload();
        }

        public virtual void Update(GameTime gameTime) { }

        public virtual void Draw(SpriteBatch spriteBatch) { }
    }
}
