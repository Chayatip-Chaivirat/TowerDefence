using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SharpDX.MediaFoundation;
using Spline;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;

namespace Tower_Defence
{
    public class Tower
    {
        private Vector2 towerPos;
        private Rectangle towerHitbox;
        public Rectangle towerTexRec;
        private Texture2D towerTexture;
        private int towerDamage;
        private int towerRange;
        public int towerLevel;
        private string towerType;
        public bool isSelected = false; // Flag to determine if the tower is currently selected by the player
        public int towerCost;
        public int upgradeCost;
        private Rectangle towerBoundary;

        Economy economy;

        public Tower(Vector2 pos, string type, Economy economy)
        {
            this.towerPos = pos;
            this.towerTexRec = new Rectangle(0, 0, 150, 150);
            this.towerType = type;
            this.towerLevel = 1; // Initialize the tower level to 1 when a new tower is created

            this.economy = economy;

            TowerType();
            DamageBasedOnLevel();

            this.towerBoundary = new Rectangle((int)towerPos.X,(int)towerPos.Y,150,150); // Set the boundary of the tower based on its position and texture size
        }

        public void DamageBasedOnLevel()
        {

            float scale = (towerType == "Wooden" ? 0.3f : 0.8f);

            this.towerBoundary = new Rectangle((int)towerPos.X,(int)towerPos.Y,(int)(towerTexRec.Width * scale),(int)(towerTexRec.Height * scale)); // Update the boundary of the tower based on its position and scaled texture size

            if (towerLevel == 1)
            {
                if (towerType == "Wooden")
                {
                    towerDamage = 10;
                    towerRange = 50;
                    upgradeCost = 20;
                    towerTexture = AssetManager.woodenTowerBaseLevel;
                    towerHitbox = new Rectangle((int)towerPos.X - towerRange, (int)towerPos.Y - towerRange, (int)towerRange * 2, (int)towerRange * 2); // Update the hitbox based on the tower's position and range
                    towerTexRec = new Rectangle(0, 0, 150, 150); // Set the texture rectangle for the wooden tower
                }
                else if (towerType == "Archer")
                {
                    towerDamage = 5;
                    towerRange = 100;
                    upgradeCost = 40;
                    towerTexture = AssetManager.archerTowerBaseLevel;
                    towerHitbox = new Rectangle((int)towerPos.X - towerRange, (int)towerPos.Y - towerRange, (int)towerRange * 2, (int)towerRange * 2); // Update the hitbox based on the tower's position and range
                    towerTexRec = new Rectangle(0, 0, 70, 130); // Set the texture rectangle for the archer tower
                }
            }
            else if (towerLevel == 2)
            {
                if (towerType == "Wooden")
                {
                    towerTexture = AssetManager.woodenTowerLevel1;
                    towerDamage = 30;
                    towerRange = 60;
                    upgradeCost = 30;
                    towerHitbox = new Rectangle((int)towerPos.X - towerRange, (int)towerPos.Y - towerRange, (int)towerRange * 2, (int)towerRange * 2); // Update the hitbox based on the tower's position and range
                    towerTexRec = new Rectangle(0, 0, 150, 150); // Set the texture rectangle for the wooden tower
                }
                else if (towerType == "Archer")
                {
                    towerTexture = AssetManager.archerTowerLevel1;
                    towerDamage = 25;
                    towerRange = 110;
                    upgradeCost = 50;
                    towerHitbox = new Rectangle((int)towerPos.X - towerRange, (int)towerPos.Y - towerRange, (int)towerRange * 2, (int)towerRange * 2); // Update the hitbox based on the tower's position and range
                    towerTexRec = new Rectangle(0, 0, 70, 130); // Set the texture rectangle for the archer tower
                }
            }
            else if (towerLevel == 3)
            {
                if (towerType == "Wooden")
                {
                    towerTexture = AssetManager.woodenTowerLevel2;
                    towerDamage = 40;
                    towerRange = 70;
                }
                else if (towerType == "Archer")
                {
                    towerTexture = AssetManager.archerTowerLevel2;
                    towerDamage = 35;
                    towerRange = 120;
                }
            }
        }

        public void SelectTower()
        {
            if (Mouse.GetState().LeftButton == ButtonState.Pressed && towerBoundary.Contains(Mouse.GetState().Position))
            {
                isSelected = true; // Set the tower as selected when the player clicks on it
            }
            else if (isSelected && Mouse.GetState().LeftButton == ButtonState.Pressed && !towerBoundary.Contains(Mouse.GetState().Position))
            {
                isSelected = false; // Deselect the tower when the player clicks outside of it
            }
        }

        public void UpgradeTower()
        {
            if (towerLevel < 3 && economy.gold >= upgradeCost)
            {
                towerLevel++;
                economy.gold -= upgradeCost;
                DamageBasedOnLevel();
            }
        }

        public void TowerType()
        {
            if (towerType == "Wooden")
            {
                towerCost = 10;
            }
            else if (towerType == "Archer")
            {
                towerCost = 30;
            }
        }

        public void Update(GameTime gameTime)
        {
            SelectTower();
        }

        public bool Intersects(Rectangle rectangle) // Check if the tower placement intersects with another rectangle (e.g., another tower or the path)
        {
            return towerBoundary.Intersects(rectangle);
        }

        public Rectangle GetBoundary()
        {
            return towerBoundary;
        }


        public void Draw(SpriteBatch spriteBatch)
        {
            Color color = isSelected ? Color.Green * 0.5f : Color.White; // Change the color of the tower when it is selected
            float scale = (towerType == "Wooden" ? 0.3f : 0.8f); // Set the scale based on the tower type

            spriteBatch.Draw(towerTexture, towerPos, towerTexRec, color, 0, Vector2.Zero, scale, SpriteEffects.None, 0);
        }
    }
}
