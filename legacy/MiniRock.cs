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
    //This is the Mini Rock Class, Yay! Small non Interacting rocks that have
    //Increased Gravity and pile into the Black HOles

    class MiniRock
    {
        //Variables
        float xposition;
        float yposition;
     
        //Speed Vector
        float xspeed;
        float yspeed;

        bool alive = true;

        Color col = Color.White;

        
        //This is the Black Hole Class

        public MiniRock(float XPOS, float YPOS, float XS, float YS)
        {
            //Constructor
            //Set Variables
            xposition = (float)XPOS;
            yposition = (float)YPOS;


            //Components
            xspeed = XS;
            yspeed = YS;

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


       public Color MiniRockColour
        {
            get { return col; }
            set { col = value; }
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

    }
}
