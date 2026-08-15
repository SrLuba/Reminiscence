using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Reminiscence.Content.Helper;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using System.Collections.Generic;
using System.Collections;
using System;

namespace Reminiscence.Content.Bosses.Pre_Hardmode
{

    public class KingSlime_DefaultMove : BossMove {
        NPC npc;
        Player currentTarget;
        KingSlimeCustom parent;

        private int jumpCount;
        private int specialJumpState;
        private int specialJumpTimer;

        public KingSlime_DefaultMove(KingSlimeCustom parent, NPC npc, Player currentTarget) { 
            this.npc = npc;
            this.currentTarget = currentTarget;
            this.parent = parent;
        }

        public void Start() { }

        public void JumpState_First() {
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
        public void JumpState_Second() {
            npc.velocity.Y = -25f;

            if (npc.Bottom.Y < Main.screenPosition.Y - 100f)
            {
                specialJumpState = 2;
                specialJumpTimer = 0;
                npc.velocity = Vector2.Zero;
            }
        }
        public void JumpState_Third() {
            npc.velocity = Vector2.Zero;

            npc.Center = new Vector2(currentTarget.Center.X, Main.screenPosition.Y - 500f);
            specialJumpTimer++;

            if (specialJumpTimer >= 180) 
            {
                npc.Center = new Vector2(currentTarget.Center.X, currentTarget.Center.Y - 700f);
                npc.velocity.Y = 30f;
                npc.noTileCollide = false;

                specialJumpState = 3;
                specialJumpTimer = 0;
            }
        }

        public void JumpState_Fourth() {
            if (npc.velocity.Y == 0f || npc.oldVelocity.Y == 0f)
            {
                specialJumpState = 0;
                specialJumpTimer = 0;
            }
            else {
                npc.velocity.X = 0f;
            }
        }
        public void Update(Player target) {
            this.currentTarget = target;
            switch (specialJumpState) {
                case 0:
                    JumpState_First(); break;
                case 1:
                    JumpState_Second(); break;
                case 2: 
                    JumpState_Third(); break;
                case 3: 
                    JumpState_Fourth(); break;
            }

            bool jumping = npc.velocity.Y > 1f || npc.velocity.Y < -1f;
            parent.followPlayer = jumping && specialJumpState!=3;

            parent.SetTextureIndex(jumping ? "jump" : "idle", 0);
        }
        public void End() { }
    }
    public class KingSlimeCustom : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        BossMove? defaultMove;

        public required Dictionary<string, List<Texture2D>> textureTable;

        public bool followPlayer = true;
        public float speed = 2f;

        string currentTexture = "idle";
        int spriteIndex = 0;

        public void SetTextureIndex(string textureId, int spriteIndex) { 
            this.currentTexture = textureId;
            this.spriteIndex = spriteIndex;
        }
        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            if (npc.type != NPCID.KingSlime) return;
            defaultMove
                = new KingSlime_DefaultMove(this, npc, Main.player[0]);

            textureTable = new Dictionary<string, List<Texture2D>>();

            List<Texture2D> idleAnimation = new List<Texture2D>();
            idleAnimation.Add((Texture2D)ModContent.Request<Texture2D>("Reminiscence/Content/Bosses/Pre-Hardmode/Sprites/kingslime_0"));

            List<Texture2D> jumpAnimation = new List<Texture2D>();
            jumpAnimation.Add((Texture2D)ModContent.Request<Texture2D>("Reminiscence/Content/Bosses/Pre-Hardmode/Sprites/kingslime_1"));

            textureTable.Add("idle", idleAnimation);
            textureTable.Add("jump", jumpAnimation);
        }
        public override void PostAI(NPC npc)
        {
            if (npc.type != NPCID.KingSlime)
                return;

            // 1. Validar objetivo para evitar crashes si el jugador muere o no existe
            if (npc.target < 0 || 
                npc.target == IDHelper.PlayerNPCID || 
                Main.player[npc.target].dead || 
                !Main.player[npc.target].active)
            {
                npc.TargetClosest(true);
            }

            if (followPlayer) npc.velocity.X = (Main.player[npc.target].Center.X - npc.Center.X > 0f ? 1f : -1f) * speed;
            defaultMove?.Update(Main.player[npc.target]);
        }

        public override bool PreAI(NPC npc)
        {
            if (npc.type == NPCID.KingSlime)
                return false;

            return true;
        }
        public override bool PreDraw(
            NPC npc,
            SpriteBatch spriteBatch,
            Vector2 screenPos,
            Color drawColor)
        {
            if (npc.type != NPCID.KingSlime)
                return true;

            

            Texture2D activeTexture = this.textureTable[this.currentTexture][this.spriteIndex];
            Rectangle sourceRectangle = new Rectangle(0,0,activeTexture.Width,activeTexture.Height);
            Vector2 origin = new Vector2(activeTexture.Width / 2f, (activeTexture.Height / 2f) - 10f);

            SpriteEffects effects = SpriteEffects.None;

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