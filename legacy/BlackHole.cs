using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Storage;
using System;

namespace GameTest
{
    public class BlackHole
    {
        //Variables
        float xposition;
        float yposition;
        float mass;
        int diameter;
        int frame = 0;
        int framecount = 0;
        float rotationSpeed = 0.0f;
        float angle = 0.0f;
        Color col = Color.White;

        bool alive = true;

        float BlackHoleMassDensity = 0.003f;

        Rectangle BlackHolePosition;

        

        
        //This is the Black Hole Class

        public BlackHole(float XPOS, float YPOS, int RDiameter, float RSpeed)
        {
            //Constructor
            //Set Variables
            xposition = (float)XPOS;
            yposition = (float)YPOS;


            rotationSpeed = RSpeed; //Set rotation Speed
            
            
            diameter = RDiameter;

            mass = (float)(BlackHoleMassDensity * (4.0 / 3.0) * System.Math.PI * (RDiameter / 2) * (RDiameter / 2) * (RDiameter / 2));

            //Position Rectangle
            BlackHolePosition.X = (int)xposition;
            BlackHolePosition.Y = (int)yposition;
            BlackHolePosition.Width = Diameter;
            BlackHolePosition.Height = Diameter;

            //Doesnt seem to cause a random Starting Frame!!??
            Random RND = new Random();
            frame = Convert.ToInt32(11 * RND.NextDouble());
        }
        
        public void CalculateNewDiameterAndRectangle()
        {
            (int)diameter = (int)(2.0 * System.Math.Pow((((double)mass * 3.0) / (4.0 * Math.PI * BlackHoleMassDensity)), (1.0 / 3.0)));
            BlackHolePosition.Height = Diameter;
            BlackHolePosition.Width = Diameter;

        }
        //Properties========================================================================================================

        public float XPosition
        {
            get { return (float)xposition; }
            set { xposition = value; }
        }

        public float YPosition
        {
            get { return (float)yposition; }
            set { yposition = value; }
        }

        public float Mass
        {
            get { return (float)mass; }
            set { mass = value; }
        }

        public int Diameter
        {
            get { return (int)diameter; }
            set { diameter = value; }
        }
        public int FrameCount
        {
            get { return (int)framecount; }
            set { framecount = value; }
        }

        public int Frame
        {
            get { return (int)frame; }
            set { frame = value; }
        }
        public Rectangle BHPositionRect
        {
            get { return BlackHolePosition;}
            set { BlackHolePosition = value; }
        }

        public float RotationSpeed
        {
            get { return rotationSpeed; }
            set { rotationSpeed = value; }
        }

        public float RotationAngle
        {
            get { return angle; }
            set { angle = value; }
        }

        public Color HoleColour
        {
            get { return col; }
            set { col = value; }
        }
        public bool Alive
        {
            get { return alive; }
            set { alive = value; }
        }
    }
}
