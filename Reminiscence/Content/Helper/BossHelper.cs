using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Reminiscence.Content.Helper
{
    public interface BossMove { // Basic BossMove Interface
        public void Start();
        public void Update(Player target);
        public void End();
    }
}
