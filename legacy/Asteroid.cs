using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Storage;

namespace GameTest
{
    //This is the Asteroid Class, Yay!

    class Asteroid
    {
        int extra = 0;

        //Variables
        int type = 0;

        float xposition;
        float yposition;
        int diameter;
        float rotationSpeed = 0.0f;
        float angle = 0.0f;
        float density = 0.0f;

        

        //Speed Vector
        Vector2 Velocity = Vector2.Zero;
        float xspeed;
        float yspeed;

        float ASteroidHealthScaler = 2.0f;

        bool alive = true;
        bool truedead = false;
        bool canhit = true;
        bool justhit = false; //these two used for making it red for a while
        float justhittimer = 0;

        bool hitbyasteroid = false;
        bool hashitcentre = false;
        bool haveexploded = false;

        float health = 0;


        int frame = 0;
        float framecount = 0;

        Color col = Color.White;

        Rectangle AsteroidPosition;

        //This is the Black Hole Class

        public Asteroid(float XPOS, float YPOS, float XS, float YS, int Rdiameter, float RSpeed, int TYPE)
        {

            bool alive = true; //seeing if i can find the missing asteroids
            bool truedead = false;

            //Constructor
            //Set Variables
            xposition = (float)XPOS;
            yposition = (float)YPOS;

            type = TYPE; //Set Asteroid Type

            framecount = 1;
            
            //Components
            xspeed = XS;
            yspeed = YS;

            Velocity.X = xspeed;
            Velocity.Y = yspeed;

            health = (Rdiameter / 2) * ASteroidHealthScaler * (type); //ie twice as hard for type two, and three for three

            if (type == 1) density = 1.0f;
            if (type == 2) density = 2.0f;
            if (type == 3) density = 1.0f;

            rotationSpeed = RSpeed; //Set rotation Speed
            
            diameter = Rdiameter;

            //Position Rectangle
            AsteroidPosition.X = (int)xposition;
            AsteroidPosition.Y = (int)yposition;
            AsteroidPosition.Width = diameter;
            AsteroidPosition.Height = diameter;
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

        
        public int Diameter
        {
            get { return (int)diameter; }
            set { diameter = value; }
        }
       

        public float ASPositionRECX
        {
            get { return AsteroidPosition.X; }
            set { AsteroidPosition.X = (int)value; }
        }


        public float ASPositionRECY
        {
            get { return AsteroidPosition.Y; }
            set { AsteroidPosition.Y = (int)value; }
        }

        public float ASPositionWidth
        {
            get { return AsteroidPosition.Width; }
            set { AsteroidPosition.Width = (int)value; }
        }


        public float ASPositionHeight
        {
            get { return AsteroidPosition.Height; }
            set { AsteroidPosition.Height = (int)value; }
        }

        public float RotationSpeed
        {
            get { return rotationSpeed; }
            set { rotationSpeed = value; }
        }

        public float Density
        {
            get { return (float)density; }
            set { density = value; }
        }

        public float RotationAngle
        {
            get { return angle; }
            set { angle = value; }
        }

        public Color AsteroidColour
        {
            get { return col; }
            set { col = value; }
        }

        public float VelocityVectorX
        {
            get { return Velocity.X; }
            set { Velocity.X = value; }
        }

        public float VelocityVectorY
        {
            get { return Velocity.Y; }
            set { Velocity.Y = value; }
        }


        public float XSpeed
        {
            get { return xspeed; }
            set { xspeed = value; }
        }

        public float YSpeed
        {
            get { return yspeed; }
            set { yspeed = value; }
        }
        public bool Alive
        {
            get { return alive; }
            set { alive = value; }
        }
        public bool TrueDead
        {
            get { return truedead; }
            set { truedead = value; }
        }
        public bool CanHit
        {
            get { return canhit; }
            set { canhit = value; }
        }
        public bool JustHit
        {
            get { return justhit; }
            set { justhit = value; }
        }

        public bool HitByAsteroid
        {
            get { return hitbyasteroid; }
            set { hitbyasteroid = value; }
        }

        public bool HasHitCentre
        {
            get { return hashitcentre; }
            set { hashitcentre = value; }
        }

        public bool HaveExploded
        {
            get { return haveexploded; }
            set { haveexploded = value; }
        }
     


        public float JustHitTimer
        {
            get { return (float)justhittimer; }
            set { justhittimer = value; }
        }

        public float FrameCount
        {
            get { return (float)framecount; }
            set { framecount = value; }
        }

        public float Health 
        {
            get { return (float)health; }
            set { health = value; }
        }

        public int Frame
        {
            get { return (int)frame; }
            set { frame = value; }
        }
        public int HaveExtraFrame
        {
            get { return (int)extra; }
            set { extra = value; }
        }
        public int Type
        {
            get { return (int)type; }
            set { type = value; }
        }
    }
}
