using System;
using System.Collections.Generic;
using System.Text;

namespace GameTest
{
    class Bullet
    {
        float xspeed;
        float yspeed;

        float xposition;
        float yposition;

        float lastxposition;
        float lastyposition;

        float rotation;

        int frame = 1;
        int tailframe = 1;

        bool alive = true;

        float bulletdelay = 0.0f;

        public Bullet(float X, float Y, float XS, float YS, float ROT)
        {
            xspeed = XS;
            yspeed = YS;

            rotation = ROT;

            yposition = Y;
            xposition = X;

            lastxposition = X;
            lastyposition = Y;
        }

        //Properties
        public float YSpeed
        {
            get { return yspeed; }
            set { yspeed = value; }
        }

        public float XSpeed
        {
            get { return xspeed; }
            set { xspeed = value; }
        }

        public float XPosition
        {
            get { return xposition; }
            set { xposition = value; }
        }

        public float YPosition
        {
            get { return yposition; }
            set { yposition = value; }
        }

        public float LastXPosition
        {
            get { return lastxposition; }
            set { lastxposition = value; }
        }

        public float LastYPosition
        {
            get { return lastyposition; }
            set { lastyposition = value; }
        }

        public float BulletDelay
        {
            get { return bulletdelay; }
            set { bulletdelay = value; }
        }

        public int Frame
        {
            get { return frame; }
            set { frame = value; }
        }

        public int TailFrame
        {
            get { return tailframe; }
            set { tailframe = value; }
        }

        public float Rotation
        {
            get { return rotation; }
            set { rotation = value; }
        }
        public bool Alive
        {
            get { return alive; }
            set { alive = value; }
        }
    }
}
