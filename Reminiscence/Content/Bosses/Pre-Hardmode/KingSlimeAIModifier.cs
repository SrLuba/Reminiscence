using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Reminiscence.Content.Bosses.Pre_Hardmode
{
    public class KingSlimeCustom : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        private int jumpCount;
        private int specialJumpState;
        private int specialJumpTimer;

        private int frameIndex;
        private int frameTimer;

        // Cache de texturas para optimizar el renderizado a 60 FPS
        private Asset<Texture2D> customTexture;
        private Asset<Texture2D> jumpTexture;

        public override void PostAI(NPC npc)
        {
            if (npc.type != NPCID.KingSlime)
                return;

            // 1. Validar objetivo para evitar crashes si el jugador muere o no existe
            if (npc.target < 0 || npc.target == 255 || Main.player[npc.target].dead || !Main.player[npc.target].active)
            {
                npc.TargetClosest(true);
            }

            Player player = Main.player[npc.target];

            // --- ESTADO 0: Detección de saltos normales ---
            if (specialJumpState == 0)
            {
                if (npc.velocity.Y < 0f && npc.oldVelocity.Y >= 0f)
                {
                    jumpCount++;

                    if (jumpCount >= 3)
                    {
                        jumpCount = 0;
                        specialJumpState = 1;
                        specialJumpTimer = 0;
                        npc.noTileCollide = true;
                        npc.velocity.Y = -25f;
                    }
                }
            }
            // --- ESTADO 1: Impulso inicial hacia arriba ---
            else if (specialJumpState == 1)
            {
                npc.velocity.Y = -25f;

                if (npc.Bottom.Y < Main.screenPosition.Y - 100f)
                {
                    specialJumpState = 2;
                    specialJumpTimer = 0;
                    npc.velocity = Vector2.Zero;
                }
            }
            // --- ESTADO 2: Cuelgue en el aire siguiendo al jugador ---
            else if (specialJumpState == 2)
            {
                npc.velocity = Vector2.Zero;

                // Seguir la posición X del jugador mientras está arriba de la pantalla
                npc.Center = new Vector2(player.Center.X, Main.screenPosition.Y - 500f);
                specialJumpTimer++;

                if (specialJumpTimer >= 180) // 3 segundos (180 ticks)
                {
                    npc.Center = new Vector2(player.Center.X, player.Center.Y - 700f);
                    npc.velocity.Y = 15f;
                    npc.noTileCollide = false;

                    specialJumpState = 3;
                    specialJumpTimer = 0;
                }
            }
            // --- ESTADO 3: Caída libre sobre el jugador ---
            else if (specialJumpState == 3)
            {
                // Detecta cuando colisiona con el suelo
                if (npc.velocity.Y == 0f || npc.oldVelocity.Y == 0f)
                {
                    specialJumpState = 0;
                    specialJumpTimer = 0;
                    frameIndex = 0;
                    frameTimer = 0;
                }
            }

            // Actualizar la animación
            UpdateFrames();
        }

        private void UpdateFrames()
        {
            frameTimer++;

            // Define la cantidad de frames según la animación activa
            // CAMBIAR '6' por la cantidad real de frames de tu sprite KingSlime normal
            int maxFrames = (specialJumpState != 0) ? 3 : 6;

            if (frameTimer >= 6)
            {
                frameTimer = 0;
                frameIndex++;

                if (frameIndex >= maxFrames)
                    frameIndex = 0;
            }
        }

        public override bool PreDraw(
            NPC npc,
            SpriteBatch spriteBatch,
            Vector2 screenPos,
            Color drawColor)
        {
            if (npc.type != NPCID.KingSlime)
                return true;

            // Cargar y cachear texturas bajo demanda
            customTexture ??= ModContent.Request<Texture2D>(
                "Reminiscence/Content/Bosses/Pre-Hardmode/Sprites/KingSlime"
            );

            jumpTexture ??= ModContent.Request<Texture2D>(
                "Reminiscence/Content/Bosses/Pre-Hardmode/Sprites/KingSlimeJump"
            );

            bool isJumping = specialJumpState != 0;
            Texture2D activeTexture = isJumping ? jumpTexture.Value : customTexture.Value;

            // Cantidad total de frames del archivo activo
            int totalFrames = isJumping ? 3 : 6; // Cambiar '6' si tu hoja de sprites normal tiene más o menos frames

            // Calcular la altura dinámica de cada frame
            int frameHeight = activeTexture.Height / totalFrames;

            Rectangle sourceRectangle = new Rectangle(
                0,
                frameIndex * frameHeight,
                activeTexture.Width,
                frameHeight
            );

            Vector2 origin = new Vector2(activeTexture.Width / 2f, frameHeight / 2f);

            // Orientación correcta de Sprite en Terraria
            SpriteEffects effects = npc.spriteDirection == 1
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;

            spriteBatch.Draw(
                activeTexture,
                npc.Center - screenPos,
                sourceRectangle,
                drawColor,
                npc.rotation,
                origin,
                npc.scale,
                effects,
                0f
            );

            return false;
        }
    }
}