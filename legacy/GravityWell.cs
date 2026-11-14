#region Using Statements
using System;
using System.Collections;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Storage;

#endregion

namespace GravityWell
{
    /// <summary>
    /// This is the main type for your game
    /// </summary>
    public class GravityWell : Microsoft.Xna.Framework.Game
    {
              
        //Game Constructor sets up the Graphics etc
        public GravityWell()
        {
            graphics = new GraphicsDeviceManager(this); //Pretty Much does it all 

            //Set the Resolution

    


    #if XBOX360
            
            //HD Baby
            graphics.PreferredBackBufferWidth = 1920;
            graphics.PreferredBackBufferHeight = 1080;
            graphics.IsFullScreen = true;


    #else
                      //PC and Low Res
 
            //graphics.PreferredBackBufferWidth = 1440;
            //graphics.PreferredBackBufferHeight = 900;
            //graphics.PreferredBackBufferWidth = 1280;
            graphics.PreferredBackBufferHeight = 768;
            graphics.PreferredBackBufferWidth = 1024;
            //graphics.PreferredBackBufferHeight = 480;
            //graphics.PreferredBackBufferWidth = 800;
            //graphics.PreferredBackBufferHeight = 600;
            //HD Baby
            //graphics.PreferredBackBufferWidth = 1920;
            //graphics.PreferredBackBufferHeight = 1080;

            graphics.IsFullScreen = false ;
            //graphics.IsFullScreen = true;
   
#endif


            //Multisampling
            graphics.PreferMultiSampling = false;
            
          

            //Stores all the stuff for the game
            content = new ContentManager(Services);
        }

        
  


        //VARIABLES and OBJECTS
        GraphicsDeviceManager graphics;
        ContentManager content;

        //Audio Time for me
        AudioEngine AEngine;
        SoundBank SBank;
        WaveBank WBank;


        //Cue

        Cue BackgroundMusic;
        Cue IntroMusic;
        //Effects Variables
        public Effect eftRadialBlur = null;

        //Make a KeyBoard State
        public KeyboardState KeyboardS;
        public KeyboardState oldstate;
        //XBOX Keyboard States
        public GamePadState XBOX1State;
        public GamePadState XBOX1StateOld;

        //Game Variables
        
        
        //ArrayLists
        ArrayList AsteroidList = new ArrayList();
        ArrayList ObjectToDestroyCollection = new ArrayList();
        ArrayList BlackHoleList = new ArrayList();
        ArrayList MiniRockList = new ArrayList();
        ArrayList BulletList = new ArrayList();

        //Font Object

        public SpriteFont PericlesFont; //Font Object
        public SpriteFont PericlesFontSmall; //Font Object Small
        public Vector2 txtNumberAsteroids; //Vector that holds number of Asteroids position


        
        //Player Variables - Note I am not using a class for the player object as only one for now
        //later for multiplayer could add as a class so can add many players

        public bool Menu = true;

        //The test boredem varaible
        public long NumberOfAsteroidsDestroyed = 0;
        
        float MinimumBHDiameter = 40.0f;
        float MaximumBHDiameter = 200.0f;
        float MiniBHSpinSpeed = 1.0f;
        float MaxBHSpinSPeed = 10.0f;
        
        //TempStuff
        float AssTimer = 0;
        float AssFrame = 1;
        float AssSpeed = 8.0f;
        float rotationspeed = 0.1f;
        float bumangle = 0;

        //Boolean Control Values        
        public bool DoRelativityStretch = false;
        public bool ControlAssist = true;
        public bool DisplayBackground = false;

        public float DistanceInBlackHoleFactor = .6f; //How far bullets may stray into black hole

        public float BoundarySphereFactor = 0.85f;
        public float BHBoundaryShereFactor = 0.4f; //For black hole collisions how far asteroid may stray in 
        public float BHBoundaryShereFactorCentre = 0.13f; //For black hole collisions near centre to stop uber speed

        //Stuff to make the going into an asteroid code work!
        public float GravStrengthMaxInAsteroid = 1000.0f;
        public float AsteroidBlackHoleFallSizeScaler = 1.05f; //The rate at which the size of the astoird is reduced when going into the black hole
        public float AsteroidBalckHoleFallSpeedScaler = 1.45f; //The scaler that divides the asteroids speed to stop it shooting out

        //Stuff to control speed blackhole grows
        public float BlackHoleMassAdditionScaleFactor = 0.0005f; //Will be important in the game!!

        public float TurnBrakeForce = 1.1f;

        public float xspeed = 0;
        public float yspeed = 0;

        public float AsteroidExplosionScaler = 0.7f;
        public float TimeOfRedAsteroid = 0.07f;
        public float BulletStrength = 60.0f;

        public float ExpRockSpeedFactor = 4.7f;
        public float NumExpRocks = 0.6f;
        
        public float MiniRockMaxSpeed = 800.0f;

        //For Debug
        public int NumberAsteroidsOffScreen = 0;

        public int NumberOfAsteroids = 20; //Set the Number of Game Asteroids
        public float AsteroidMaxStartSpeed = 450.0f;
        public float AsteroidMaxStartRotationSpeed = 0.2f; //(from - half to + etc)
        public int AsteroidMaxdiameter = 80;
        public int AsteroidMindiameter = 30;
        public float TimeInSecondsBetweenBulletFrames = 0.01f; //Instant at the moment
        
        public float MaxAsteroidSpeedBeforeRemoval = 1500.0f; //If gets this fast then dissapears


        public float SpeedOfLight = 900.0f;//Is the max speed of anything (and used for gamma but **** the rel stuff)

        public int NumberOfMiniRocks = 2500; //to see if its the removeal or calculation that slows it down
        public int NumberOfMiniRocksEdge = 300;
        //public int NumberOfMiniRocks = 800;
        public int MiniRockSize = 5;
        public int BulletSize = 6;
        public float BulletDistanceScaler = 0.5f; //Scales how far behind the bullet tail is
        public float BulletTailScale = 0.8f;

        public float BulletDistance = 35.0f;
        public float BulletBasicSpeed = 500.0f; //Basic Speed
       
        public float TimeBetweenBulletSum = 0.0f;
        public float TimeBetweenBullets = 0.1f;
        public float TimeInSecondsBetweenAsteroidFrames = 0.015f;
        public float MiniRockMaxStartSpeed = 0.0f;
        public float MiniRockGravityScaler = 22.0f;
        public float BulletGravityScaler = 15.0f;

        float ShipRotation = 0.0f;
        int DegreesAngle = 0; //For Sin and Cos Tables

        public float Thrust = 800.0f; //Will be F / M = A
        public float Gamma;
        public float NewSpeedOfShip = 0.0f;//To make sure dont accelerate past speed of light
        //public float SpeedOfLight = 750.0f; //Helps Define Maximum and Minimum Speeds
        public float SpeedOfShip = 0.0f;
        public float RotationSpeed = 0.0f;
        public float SpinSpeed = 0.00015f; //Controls Speed of Craft Rotation

        public float G = 1500.0f; //Gravitational constant

        //Boolean Constants
        bool boolEngines = false;
        bool IsTurnThrust = false;

        //Count Engine Frame
        int intEngineFrame = 1;
        int intEngineFrameCount = 0;

        // Store some information about the sprite's motion.
        Vector2 ShipVelocity = new Vector2(0.0f, 0.0f);
        
        //Sets size of the ship
        int ShipDimension =50;

        //Adding in my Textures
        // This is a texture we can render.
        Texture2D ShipTexture;
        Texture2D ShipEngineTexture1; //Ones Where Engines are firing
        Texture2D ShipEngineTexture2;
        Texture2D ShipEngineTexture3;
        Texture2D ShipEngineTexture4;
        Texture2D ShipEngineTexture5;
        Texture2D ShipEngineTexture6;

        //Test UfO Texture
        Texture2D UfoTexture;
        Texture2D IntroPage;

        //Asteroid Texture
        Texture2D AsteroidTexture;
        Texture2D Asteroid2Texture;
        Texture2D Asteroid3Texture;

        //Bum Textures
        Texture2D Bum1Texture;
        Texture2D Bum2Texture;
        Texture2D Bum3Texture;
        Texture2D Bum4Texture;
        Texture2D Bum5Texture;
        Texture2D Bum6Texture;
        Texture2D Bum7Texture;
        Texture2D Bum8Texture;
        Texture2D Bum9Texture;

        //Explosion textures
        Texture2D AsteroidExp1;
        Texture2D AsteroidExp2;
        Texture2D AsteroidExp3;
        Texture2D AsteroidExp4;
        Texture2D AsteroidExp5;
        Texture2D AsteroidExp6;
        Texture2D AsteroidExp7;
        Texture2D AsteroidExp8;
        Texture2D AsteroidExp9;
        Texture2D AsteroidExp10;
        Texture2D AsteroidExp11;
        Texture2D AsteroidExp12;
        Texture2D AsteroidExp13;
        Texture2D AsteroidExp14;
        Texture2D AsteroidExp15;
        Texture2D AsteroidExp16;
        Texture2D AsteroidExp17;
        Texture2D AsteroidExp18;
        Texture2D AsteroidExp19;
        Texture2D AsteroidExp20;
        Texture2D AsteroidExp21;
        Texture2D AsteroidExp22;
        Texture2D AsteroidExp23;
        Texture2D AsteroidExp24;
        Texture2D AsteroidExp25;
        Texture2D AsteroidExp26;
        Texture2D AsteroidExp27;

        //BlackHoleTextures
        Texture2D BH0;
        Texture2D BH1;
        Texture2D BH2;
        Texture2D BH3;
        Texture2D BH4;
        Texture2D BH5;
        Texture2D BH6;

        //Min Rock
        Texture2D MiniR; 
 
        //Back Ground
        Texture2D BackGroundTester;
      
        //Bullet Body
        Texture2D BBody1;
        Texture2D BBody2;
        Texture2D BBody3;
        Texture2D BBody4;
        Texture2D BBody5;
        Texture2D BBody6;
        //Bullet Tail
        Texture2D BTail1;
        Texture2D BTail2;


        // Set the coordinates to draw the sprite at.
        Vector2 ShipPositionVector = Vector2.Zero;
        Rectangle ShipPositionRectangle = new Rectangle(0, 0, 0, 0);
        Vector2 ShipOrigin = new Vector2(0,0); //Set As Ship height and width / 2 later
        Vector2 ShipOriginEngine1 = new Vector2(0, 0); //Must be better way of doing
        Vector2 ShipOriginEngine2 = new Vector2(0, 0);
        Vector2 ShipOriginEngine3 = new Vector2(0, 0);
        Vector2 ShipOriginEngine4 = new Vector2(0, 0);
        Vector2 ShipOriginEngine5 = new Vector2(0, 0);
        Vector2 ShipOriginEngine6 = new Vector2(0, 0);

        //UfoOrigin
        Vector2 UfoOrigin = new Vector2(0, 0);

        //BH Origins
        Vector2 BH0Origin = new Vector2(0, 0);
        Vector2 BH1Origin = new Vector2(0, 0);
        Vector2 BH2Origin = new Vector2(0, 0);
        Vector2 BH3Origin = new Vector2(0, 0);
        Vector2 BH4Origin = new Vector2(0, 0);
        Vector2 BH5Origin = new Vector2(0, 0); 
        Vector2 BH6Origin = new Vector2(0, 0); 

        //Bullet Origin
        Vector2 BBodyOrigin1 = new Vector2(0, 0);
        Vector2 BBodyOrigin2 = new Vector2(0, 0);
        Vector2 BBodyOrigin3 = new Vector2(0, 0);
        Vector2 BBodyOrigin4 = new Vector2(0, 0);
        Vector2 BBodyOrigin5 = new Vector2(0, 0);
        Vector2 BBodyOrigin6 = new Vector2(0, 0);
        //Bullet Tail Orgins
        Vector2 BTailOrigin1 = new Vector2(0, 0);
        Vector2 BTailOrigin2 = new Vector2(0, 0);
        
        
        //Asteroid Origin
        Vector2 AsteroidOrigin = new Vector2(0, 0);
        Vector2 Asteroid2Origin = new Vector2(0, 0);
        Vector2 Asteroid3Origin = new Vector2(0, 0);

        //Bum Origin
        Vector2 Bum1Origin = new Vector2(0, 0);
        Vector2 Bum2Origin = new Vector2(0, 0);
        Vector2 Bum3Origin = new Vector2(0, 0);
        Vector2 Bum4Origin = new Vector2(0, 0);
        Vector2 Bum5Origin = new Vector2(0, 0);
        Vector2 Bum6Origin = new Vector2(0, 0);
        Vector2 Bum7Origin = new Vector2(0, 0);
        Vector2 Bum8Origin = new Vector2(0, 0);
        Vector2 Bum9Origin = new Vector2(0, 0);
        

        //Explosin Origin
        Vector2 AsteroidExpOrigin1 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin2 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin3 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin4 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin5 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin6 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin7 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin8 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin9 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin10 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin11 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin12 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin13 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin14 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin15 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin16 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin17 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin18 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin19 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin20 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin21 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin22 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin23 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin24 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin25 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin26 = new Vector2(0, 0);
        Vector2 AsteroidExpOrigin27 = new Vector2(0, 0);
        


        //MiniRock Origin
        Vector2 MiniRockOrigin = new Vector2(0, 0);

        // This is the object that will draw the sprites.
        SpriteBatch spriteBatch;

        
        //Make the sin and cos tables
        double[] SinTable;
        double[] CosTable;




     
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
     
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            base.Initialize();
            
            //Audio
            AEngine = new AudioEngine("SFX\\BHASSound.xgs");
            SBank = new SoundBank(AEngine,"SFX\\SBank.xsb");
            WBank = new WaveBank(AEngine, "SFX\\WBank.xwb");
            
            //Start Intro
            IntroMusic = SBank.GetCue("IM");
            IntroMusic.Play();
            
            //Start in Centre of Screen
            //ShipPositionVector.X = graphics.GraphicsDevice.Viewport.Width / 2;
            //ShipPositionVector.Y = graphics.GraphicsDevice.Viewport.Height / 2;
            ShipPositionVector.X = 100;
            ShipPositionVector.Y = 100;
            //Set Ship Size
            ShipPositionRectangle.Width = ShipDimension;
            ShipPositionRectangle.Height = ShipDimension;

            //Make the Sin and Cos Tables - Increases Speed of Computation
            SinTable = new double[360];
            CosTable = new double[360];
            //Have to put the numbers as Rads
            for (int index = 0; index <= 359; index++)
            {
                SinTable[index] = Math.Sin((double)index * 2 * Math.PI / 360);
                CosTable[index] = Math.Cos((double)index * 2 * Math.PI / 360);
            }

            //Make a BlackHole
            
        
            GameTest.BlackHole BH = new GameTest.BlackHole(graphics.GraphicsDevice.Viewport.Width / 2, graphics.GraphicsDevice.Viewport.Height / 2 , 75, 175.0f);
            //CentralOne
            BlackHoleList.Add(BH);
            BH = null;

            /*

            //GameTest.BlackHole 
            BH = new GameTest.BlackHole(graphics.GraphicsDevice.Viewport.Width / 5.0f, (float)(graphics.GraphicsDevice.Viewport.Height / 1.25), 100, 40.0f);
            BlackHoleList.Add(BH);
            BH = null;
            BH = new GameTest.BlackHole(graphics.GraphicsDevice.Viewport.Width / 5.0f, graphics.GraphicsDevice.Viewport.Height / 5f, 100, 50.0f);
            BlackHoleList.Add(BH);
            BH = null;
            BH = new GameTest.BlackHole(graphics.GraphicsDevice.Viewport.Width / 1.25f, graphics.GraphicsDevice.Viewport.Height / 5.0f, 100, 50.0f);
            BlackHoleList.Add(BH);
            BH = null;
            BH = new GameTest.BlackHole(graphics.GraphicsDevice.Viewport.Width / 1.25f, graphics.GraphicsDevice.Viewport.Height / 1.25f, 100, 50.0f);
            BlackHoleList.Add(BH);
            BH = null;
            
            */ 

        }


        /// Load your graphics content.  If loadAllContent is true, you should
        /// load content from both ResourceManagementMode pools.  Otherwise, just
        /// load ResourceManagementMode.Manual content.
        /// <param name="loadAllContent">Which type of content to load.</param>

        protected override void LoadGraphicsContent(bool loadAllContent)
        {
            if (loadAllContent)
            {

                //Load Shader effect Radial Blur
                eftRadialBlur  = content.Load<Effect>("RadialBlur");
                
                PericlesFont = content.Load<SpriteFont>("Pericles");
                PericlesFontSmall = content.Load<SpriteFont>("PericlesSmall");
                txtNumberAsteroids = new Vector2(20, 20); //Top left of screen


                //Load Font
                
                ShipTexture = content.Load<Texture2D>("Ship");

                ShipEngineTexture1 = content.Load<Texture2D>("EngineFire1");
                ShipEngineTexture2 = content.Load<Texture2D>("EngineFire2");
                ShipEngineTexture3 = content.Load<Texture2D>("EngineFire3");
                ShipEngineTexture4 = content.Load<Texture2D>("EngineFire4");
                ShipEngineTexture5 = content.Load<Texture2D>("EngineFire5");
                ShipEngineTexture6 = content.Load<Texture2D>("EngineFire6");

                //Load UfO Texture and start page
                UfoTexture = content.Load<Texture2D>("UfOBasic3");
                IntroPage = content.Load<Texture2D>("menu");

                //Load Asteroid
                AsteroidTexture = content.Load<Texture2D>("Asteroid");
                Asteroid2Texture = content.Load<Texture2D>("Asteroid2");
                Asteroid3Texture = content.Load<Texture2D>("Asteroid3");


                //Asteroid Explosion
                AsteroidExp1 = content.Load<Texture2D>("AstExp1");
                AsteroidExp2 = content.Load<Texture2D>("AstExp2");
                AsteroidExp3 = content.Load<Texture2D>("AstExp3");
                AsteroidExp4 = content.Load<Texture2D>("AstExp4");
                AsteroidExp5 = content.Load<Texture2D>("AstExp5");
                AsteroidExp6 = content.Load<Texture2D>("AstExp6");
                AsteroidExp7 = content.Load<Texture2D>("AstExp7");
                AsteroidExp8 = content.Load<Texture2D>("AstExp8");
                AsteroidExp9 = content.Load<Texture2D>("AstExp9");
                AsteroidExp10 = content.Load<Texture2D>("AstExp10");
                AsteroidExp11 = content.Load<Texture2D>("AstExp11");
                AsteroidExp12 = content.Load<Texture2D>("AstExp12");
                AsteroidExp13 = content.Load<Texture2D>("AstExp13");
                AsteroidExp14 = content.Load<Texture2D>("AstExp14");
                AsteroidExp15 = content.Load<Texture2D>("AstExp15");
                AsteroidExp16 = content.Load<Texture2D>("AstExp16");
                AsteroidExp17 = content.Load<Texture2D>("AstExp17");
                AsteroidExp18 = content.Load<Texture2D>("AstExp18");
                AsteroidExp19 = content.Load<Texture2D>("AstExp19");
                AsteroidExp20 = content.Load<Texture2D>("AstExp20");
                AsteroidExp21 = content.Load<Texture2D>("AstExp21");
                AsteroidExp22 = content.Load<Texture2D>("AstExp22");
                AsteroidExp23 = content.Load<Texture2D>("AstExp23");
                AsteroidExp24 = content.Load<Texture2D>("AstExp24");
                AsteroidExp25 = content.Load<Texture2D>("AstExp25");
                AsteroidExp26 = content.Load<Texture2D>("AstExp26");
                AsteroidExp27 = content.Load<Texture2D>("AstExp27");


                //Bum
                Bum1Texture = content.Load<Texture2D>("Bum1");
                Bum2Texture = content.Load<Texture2D>("Bum2");
                Bum3Texture = content.Load<Texture2D>("Bum3");
                Bum4Texture = content.Load<Texture2D>("Bum4");
                Bum5Texture = content.Load<Texture2D>("Bum5");
                Bum6Texture = content.Load<Texture2D>("Bum6");
                Bum7Texture = content.Load<Texture2D>("Bum7");
                Bum8Texture = content.Load<Texture2D>("Bum8");
                Bum9Texture = content.Load<Texture2D>("Bum9");


                //Load Black Hole Bmp's
                BH0 = content.Load<Texture2D>("BlackHole0");
                BH1 = content.Load<Texture2D>("BlackHole1");
                BH2 = content.Load<Texture2D>("BlackHole2");
                BH3 = content.Load<Texture2D>("BlackHole3");
                BH4 = content.Load<Texture2D>("BlackHole4");
                BH5 = content.Load<Texture2D>("BlackHole5");
                BH6 = content.Load<Texture2D>("BlackHole6");
                //MiniRock Bitmaps
                MiniR = content.Load<Texture2D>("MinRock");

                //Bullet Body
                BBody1 = content.Load<Texture2D>("Bullet1");
                BBody2 = content.Load<Texture2D>("Bullet2");
                BBody3 = content.Load<Texture2D>("Bullet3");
                BBody4 = content.Load<Texture2D>("Bullet4");
                BBody5 = content.Load<Texture2D>("Bullet5");
                BBody6 = content.Load<Texture2D>("Bullet6");
                //Bullet Tail
                BTail1 = content.Load<Texture2D>("BulletEnd1");
                BTail2 = content.Load<Texture2D>("BulletEnd2");

                //BackGroundTester = content.Load<Texture2D>("BackGroundTester");
                BackGroundTester = content.Load<Texture2D>("Neb");

                spriteBatch = new SpriteBatch( graphics.GraphicsDevice );

               
                //Set the Ship Position Rectange so that its origin is right in the centre so spin ok
                ShipOrigin.X = ShipTexture.Width / 2;
                ShipOrigin.Y = (float)((2.0/3.0) * ShipTexture.Height); //Origin is at 2/3 height to give impression of 

                //Must be easier way!
                ShipOriginEngine1.X = ShipEngineTexture1.Width / 2;
                ShipOriginEngine1.Y = (float)((2.0 / 3.0) * ShipEngineTexture1.Height); //Origin is at 2/3 height to give impression of
                ShipOriginEngine2.X = ShipEngineTexture2.Width / 2;
                ShipOriginEngine2.Y = (float)((2.0 / 3.0) * ShipEngineTexture2.Height); //Origin is at 2/3 height to give impression of
                ShipOriginEngine3.X = ShipEngineTexture3.Width / 2;
                ShipOriginEngine3.Y = (float)((2.0 / 3.0) * ShipEngineTexture3.Height); //Origin is at 2/3 height to give impression of
                ShipOriginEngine4.X = ShipEngineTexture4.Width / 2;
                ShipOriginEngine4.Y = (float)((2.0 / 3.0) * ShipEngineTexture4.Height); //Origin is at 2/3 height to give impression of
                ShipOriginEngine5.X = ShipEngineTexture5.Width / 2;
                ShipOriginEngine5.Y = (float)((2.0 / 3.0) * ShipEngineTexture5.Height); //Origin is at 2/3 height to give impression of
                ShipOriginEngine6.X = ShipEngineTexture6.Width / 2;
                ShipOriginEngine6.Y = (float)((2.0 / 3.0) * ShipEngineTexture6.Height); //Origin is at 2/3 height to give impression of
               
                //UFO
                UfoOrigin.X = UfoTexture.Width / 2;
                UfoOrigin.Y = UfoTexture.Height / 2;
                

                //Defining Black Hole Origin Centre of Black Hole
                BH0Origin.X = BH0.Width / 2;
                BH0Origin.Y = BH0.Height / 2;
                BH1Origin.X = BH0.Width / 2;
                BH1Origin.Y = BH0.Height / 2;
                BH2Origin.X = BH0.Width / 2;
                BH2Origin.Y = BH0.Height / 2;
                BH3Origin.X = BH0.Width / 2;
                BH3Origin.Y = BH0.Height / 2;
                BH4Origin.X = BH0.Width / 2;
                BH4Origin.Y = BH0.Height / 2;
                BH5Origin.X = BH0.Width / 2;
                BH5Origin.Y = BH0.Height / 2;
                BH6Origin.X = BH0.Width / 2;
                BH6Origin.Y = BH0.Height / 2;

                //BulletOrigins
                BBodyOrigin1.X = BBody1.Width / 2;
                BBodyOrigin1.Y = BBody1.Height / 2;
                BBodyOrigin2.X = BBody2.Width / 2;
                BBodyOrigin2.Y = BBody2.Height / 2;
                BBodyOrigin3.X = BBody3.Width / 2;
                BBodyOrigin3.Y = BBody3.Height / 2;
                BBodyOrigin4.X = BBody4.Width / 2;
                BBodyOrigin4.Y = BBody4.Height / 2;
                BBodyOrigin5.X = BBody5.Width / 2;
                BBodyOrigin5.Y = BBody5.Height / 2;
                BBodyOrigin6.X = BBody6.Width / 2;
                BBodyOrigin6.Y = BBody6.Height / 2;
                //Tail Origins
                BTailOrigin1.X = BTail1.Width / 2;
                BTailOrigin1.Y = BTail1.Height / 2;
                BTailOrigin2.X = BTail2.Width / 2;
                BTailOrigin2.Y = BTail2.Height / 2;

                //ASteroid Origin
                AsteroidOrigin.X = AsteroidTexture.Width / 2;
                AsteroidOrigin.Y = AsteroidTexture.Height / 2;
                Asteroid2Origin.X = Asteroid2Texture.Width / 2;
                Asteroid2Origin.Y = Asteroid2Texture.Height / 2;
                Asteroid3Origin.X = Asteroid3Texture.Width / 2;
                Asteroid3Origin.Y = Asteroid3Texture.Height / 2;
                
                AsteroidExpOrigin1.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin1.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin2.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin2.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin3.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin3.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin4.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin4.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin5.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin5.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin6.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin6.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin7.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin7.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin8.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin8.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin9.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin9.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin10.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin10.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin11.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin11.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin12.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin12.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin13.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin13.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin14.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin14.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin15.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin15.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin16.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin16.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin17.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin17.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin18.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin18.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin19.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin19.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin20.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin20.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin21.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin21.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin22.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin22.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin23.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin23.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin24.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin24.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin25.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin25.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin26.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin26.X = AsteroidExp1.Width / 2;
                AsteroidExpOrigin27.Y = AsteroidExp1.Height / 2;
                AsteroidExpOrigin27.X = AsteroidExp1.Width / 2;

                //Bum Origins
                Bum1Origin.X = Bum1Texture.Width / 2;
                Bum1Origin.Y = Bum1Texture.Height / 2;
                Bum2Origin.X = Bum2Texture.Width / 2;
                Bum2Origin.Y = Bum2Texture.Height / 2;
                Bum3Origin.X = Bum3Texture.Width / 2;
                Bum3Origin.Y = Bum3Texture.Height / 2;
                Bum4Origin.X = Bum4Texture.Width / 2;
                Bum4Origin.Y = Bum4Texture.Height / 2;
                Bum5Origin.X = Bum5Texture.Width / 2;
                Bum5Origin.Y = Bum5Texture.Height / 2;
                Bum6Origin.X = Bum6Texture.Width / 2;
                Bum6Origin.Y = Bum6Texture.Height / 2;
                Bum7Origin.X = Bum7Texture.Width / 2;
                Bum7Origin.Y = Bum7Texture.Height / 2;
                Bum8Origin.X = Bum8Texture.Width / 2;
                Bum8Origin.Y = Bum8Texture.Height / 2;
                Bum9Origin.X = Bum9Texture.Width / 2;
                Bum9Origin.Y = Bum9Texture.Height / 2;
                

                //MiniRockOrigin
                MiniRockOrigin.X = MiniR.Width / 2;
                MiniRockOrigin.Y = MiniR.Height / 2;

                
            }

      
       }


    
        /// Unload your graphics content.  If unloadAllContent is true, you should
        /// unload content from both ResourceManagementMode pools.  Otherwise, just
        /// unload ResourceManagementMode.Manual content.  Manual content will get
        /// Disposed by the GraphicsDevice during a Reset.
        /// <param name="unloadAllContent">Which type of content to unload.</param>
        protected override void UnloadGraphicsContent(bool unloadAllContent)
        {
            if (unloadAllContent)
            {
                // TODO: Unload any ResourceManagementMode.Automatic content
                content.Unload();
            }
          
            // TODO: Unload any ResourceManagementMode.Manual content
        }






        //==============================================================================================================
        //==============================================================================================================
        //==============================================================================================================
        //Pretty Much the Game Loop Main!
        protected override void Update(GameTime gameTime)
        {
            // Allows the game to exit
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed) this.Exit();
            
            if (Menu == true)
            {
              
                
                    KeyboardS = Keyboard.GetState();

                    //Exit
                    if ((KeyboardS.IsKeyDown(Keys.Escape)) || (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed))
                    {
                        BackgroundMusic.Stop(AudioStopOptions.Immediate);
                        this.Exit();
                    }
                    //STart
                    if ((KeyboardS.IsKeyDown(Keys.Enter)) || (GamePad.GetState(PlayerIndex.One).Buttons.Start == ButtonState.Pressed))
                    {
                        IntroMusic.Stop(AudioStopOptions.Immediate);
                        Menu = false;
                        BackgroundMusic = SBank.GetCue("BG");
                        BackgroundMusic.Play();

                    }
            }
            else
            {


                SpeedOfShip = (float)Math.Sqrt((double)(xspeed * xspeed) + (yspeed * yspeed));
                //Must Calculate Gamma for Relativistic Effects, probably should remove all this stuff
                Gamma = (float)Math.Sqrt((double)(1 - (((SpeedOfShip * SpeedOfShip)) / ((SpeedOfLight * SpeedOfLight))))); //need to add speed of light variable
                CheckAsteroidCount(); //Puts more asteroids in if needed

                CalculateGravity(gameTime); //Calculates Gravitational Effect
                CheckForCollisions(gameTime); //Looks for all collisions
                RemoveDeadObjects(gameTime);

                CheckForMiniRocks();  //More MiniRocks if needed
                CheckForInput(gameTime);
                UpdatePositions(gameTime);
            }


            //sound
            AEngine.Update();

            //System.Diagnostics.Debug.WriteLine(" Number of asteroids = " + AsteroidList.Count);

            base.Update(gameTime);
        }


        //==============================================================================================================
        //==============================================================================================================
        //==============================================================================================================
        
        
        
        
        
        
        
        
        
        
        //THE INPUT SECTION!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!1
        
        
        
        
        private void CheckForInput(GameTime gameTime)
        {
                int x;
                int y;
                int diameter;
                int rspeed;

                bool doneBH = true;
                Random R = new Random();

            KeyboardS = Keyboard.GetState();

            //Stores the current game pad state
            XBOX1State = GamePad.GetState(PlayerIndex.One);

            
            




            //Exit
            if ((KeyboardS.IsKeyDown(Keys.Escape))||(GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed))
            {
                BackgroundMusic.Stop(AudioStopOptions.Immediate);
                this.Exit();
            }

            
            //Black Holes (Keyboard Code then XBox Code)
            
            if (KeyboardS.IsKeyDown(Keys.OemPlus))
            {
                //Add OnActivated release of button

           

            }
            else if (oldstate.IsKeyDown(Keys.OemPlus))
            {
            
                do
                {

                    doneBH = true;

                    

                    x = (int)(R.NextDouble() * graphics.GraphicsDevice.Viewport.Width);
                    y = (int)(R.NextDouble() * graphics.GraphicsDevice.Viewport.Height);
                    diameter = (int)(MinimumBHDiameter + (R.NextDouble() * MaximumBHDiameter));
                    rspeed = (int)(MiniBHSpinSpeed + (MaxBHSpinSPeed * R.NextDouble()));

                    try
                    {


                        //Check Collisions
                        foreach (GameTest.BlackHole A in BlackHoleList)
                        {
                            BoundingSphere Abound = new BoundingSphere(new Vector3(A.XPosition, A.YPosition, 0), A.Diameter / 2);

                           
                                BoundingSphere Bbound = new BoundingSphere(new Vector3(x, y, 0), diameter / 2);

                                if ((Abound.Intersects(Bbound))) doneBH = false;



                           

                        }

                    }

                    catch
                    {
                    }


                } while (doneBH == false);


                
               

                try
                {
                    GameTest.BlackHole BH = new GameTest.BlackHole(x, y, diameter, rspeed);
                    //CentralOne
                    BlackHoleList.Add(BH);
                    BH = null;
                }
                catch
                {
                }

             
            }


            if (KeyboardS.IsKeyDown(Keys.OemMinus))
            {




            }
            else if (oldstate.IsKeyDown(Keys.OemMinus))
            {
                try
                {

                    BlackHoleList.RemoveAt(0);
                }
                catch
                {
                }
            }

            
           //XBOX CONTROLS

            if ((XBOX1State.DPad.Up == ButtonState.Pressed)&&(XBOX1StateOld.DPad.Up == ButtonState.Released))
            {
              do
                {

                    doneBH = true;



                    x = (int)(R.NextDouble() * graphics.GraphicsDevice.Viewport.Width);
                    y = (int)(R.NextDouble() * graphics.GraphicsDevice.Viewport.Height);
                    diameter = (int)(MinimumBHDiameter + (R.NextDouble() * MaximumBHDiameter));
                    rspeed = (int)(MiniBHSpinSpeed + (MaxBHSpinSPeed * R.NextDouble()));

                    try
                    {


                        //Check Collisions
                        foreach (GameTest.BlackHole A in BlackHoleList)
                        {
                            BoundingSphere Abound = new BoundingSphere(new Vector3(A.XPosition, A.YPosition, 0), A.Diameter / 2);


                            BoundingSphere Bbound = new BoundingSphere(new Vector3(x, y, 0), diameter / 2);

                            if ((Abound.Intersects(Bbound))) doneBH = false;





                        }

                    }

                    catch
                    {
                    }


                } while (doneBH == false);





                try
                {
                    GameTest.BlackHole BH = new GameTest.BlackHole(x, y, diameter, rspeed);
                    //CentralOne
                    BlackHoleList.Add(BH);
                    BH = null;
                }
                catch
                {
                }


            }

            if ((XBOX1State.DPad.Down == ButtonState.Pressed) && (XBOX1StateOld.DPad.Down == ButtonState.Released))
            {
                try
                {

                    BlackHoleList.RemoveAt(0);
                }
                catch
                {
                }
            }

         

            //FullScreen //DOES NOT WORK NEED TOGGLE FULLSCREEN
            if (KeyboardS.IsKeyDown(Keys.F1))
            {
                    //Simply toggle full screen Mode
                graphics.ToggleFullScreen(); 
              
            }

            //Toggle Turning Turn BRaking
            if (KeyboardS.IsKeyDown(Keys.F2))
            {
                //Nothing
            }
            // Otherwise, check to see whether it was down before.
            // (and therefore just released)
            else if (oldstate.IsKeyDown(Keys.F2))
            {
                if (ControlAssist == true)
                {
                    ControlAssist = false;
                }
                else
                {
                    ControlAssist = true;
                    }

            }
            //XBOX
            if ((XBOX1State.Buttons.LeftStick == ButtonState.Pressed)&&(XBOX1StateOld.Buttons.LeftStick == ButtonState.Released))
            {
                if (ControlAssist == true)
                {
                    ControlAssist = false;
                }
                else
                {
                    ControlAssist = true;
                    }

            }

            //Increase Number of Asteroids
            if ((((XBOX1State.DPad.Right == ButtonState.Pressed) && (XBOX1StateOld.DPad.Right == ButtonState.Released)))||((KeyboardS.IsKeyDown(Keys.PageUp))&&(!oldstate.IsKeyDown(Keys.PageUp))))
            {
                NumberOfAsteroids += 1;
            }

            //Decrease Number of Asteroids
            //Increase Number of Asteroids
            if ((((XBOX1State.DPad.Left == ButtonState.Pressed) && (XBOX1StateOld.DPad.Left == ButtonState.Released))) || ((KeyboardS.IsKeyDown(Keys.PageDown)) && (!oldstate.IsKeyDown(Keys.PageDown))))
            {
                if(NumberOfAsteroids > 0) NumberOfAsteroids -= 1;
            }

            //Set Asteroids to zero (PC Only)
            if (KeyboardS.IsKeyDown(Keys.Home)) NumberOfAsteroids = 0;

            //Blow Up All Asteroids
            if ((((XBOX1State.Buttons.Y == ButtonState.Pressed) && (XBOX1StateOld.Buttons.Y == ButtonState.Released))) || ((KeyboardS.IsKeyDown(Keys.End)) && (!oldstate.IsKeyDown(Keys.End))))
            {
                foreach (GameTest.Asteroid A in AsteroidList)
                {
                    A.Health = -1;
                }
            } //Should trigger explosion at health < 1

            //Toggle BackGround
            if (KeyboardS.IsKeyDown(Keys.F3))
            {
                //Nothign
            }
            // Otherwise, check to see whether it was down before.
            // (and therefore just released)
            else if (oldstate.IsKeyDown(Keys.F3))
            {
                if (DisplayBackground == true)
                {
                    DisplayBackground = false;
                }
                else
                {
                    DisplayBackground = true;
                }

            }
            //XBOX Toggle BackGround
            if ((XBOX1State.Buttons.RightStick == ButtonState.Pressed) && (XBOX1StateOld.Buttons.RightStick == ButtonState.Released))
            {
                if (DisplayBackground == true)
                {
                    DisplayBackground = false;
                }
                else
                {
                    DisplayBackground = true;
                }

            }


           


            //Spin Left
            if (KeyboardS.IsKeyDown(Keys.Left))
            {
                IsTurnThrust = true;

                RotationSpeed -= (float)(Thrust * SpinSpeed);
            }
            // Otherwise, check to see whether it was down before.
            // (and therefore just released)
            else if (oldstate.IsKeyDown(Keys.Left))
            {
                // Key has just been released.
                IsTurnThrust = false;
            }
            
            
            //Spin Right
            if (KeyboardS.IsKeyDown(Keys.Right))
            {
                IsTurnThrust = true;
                RotationSpeed += (float)(Thrust * SpinSpeed);
            }
            // Otherwise, check to see whether it was down before.
            // (and therefore just released)
            else if (oldstate.IsKeyDown(Keys.Right))
            {
                // Key has just been released.
                IsTurnThrust = false;
            }


            //XBOPXSPIN
            if ((XBOX1State.ThumbSticks.Left.X > 0.3)||(XBOX1State.ThumbSticks.Left.X < -0.3))
            {
                IsTurnThrust = true;
                RotationSpeed += (float)(Thrust * SpinSpeed * (XBOX1State.ThumbSticks.Left.X - (0.3*(XBOX1State.ThumbSticks.Left.X/Math.Abs(XBOX1State.ThumbSticks.Left.X)))));
            }
            else IsTurnThrust = false;
            
            //XBOXTHRUST
            if (XBOX1State.ThumbSticks.Left.Y > 0.2)
            {
                boolEngines = true;

                //Convert Angle to integer number of degrees
                DegreesAngle = (int)((360.0 / (2 * Math.PI)) * ShipRotation);
                if (DegreesAngle == 360) DegreesAngle = 0; //Stop out of bounds of array

                //Not too relatistic as should be V.F = 0, and also deceleration would not be effected in the same way as this gamma stuff
                xspeed = xspeed + (float)((((XBOX1State.ThumbSticks.Left.Y - 0.2) * Thrust * Gamma) * SinTable[DegreesAngle]) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                yspeed = yspeed - (float)((((XBOX1State.ThumbSticks.Left.Y - 0.2) * Thrust * Gamma) * CosTable[DegreesAngle]) * (float)gameTime.ElapsedGameTime.TotalSeconds);

                //Check New Speed of Ship not too high
                NewSpeedOfShip = (float)Math.Sqrt((double)(xspeed * xspeed) + (yspeed * yspeed));

                if (NewSpeedOfShip > (SpeedOfLight * .995))
                {
                    //Reset Accelerate
                    xspeed = ShipVelocity.X;
                    yspeed = ShipVelocity.Y;
                }
                else
                {

                    //Update the Velocity Vector
                    ShipVelocity.X = xspeed;
                    ShipVelocity.Y = yspeed;
                }
            }else boolEngines = false;


            //Thrust
            if (KeyboardS.IsKeyDown(Keys.Up))
            {
                //Play Thruster Sound
                SBank.PlayCue("thrusters");
                boolEngines = true;
                
                //Convert Angle to integer number of degrees
                DegreesAngle = (int)((360.0 / (2 * Math.PI)) * ShipRotation);
                if (DegreesAngle == 360) DegreesAngle = 0; //Stop out of bounds of array

                //Not too relatistic as should be V.F = 0, and also deceleration would not be effected in the same way as this gamma stuff
                xspeed = xspeed + (float)(((Thrust*Gamma) * SinTable[DegreesAngle]) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                yspeed = yspeed - (float)(((Thrust*Gamma) * CosTable[DegreesAngle]) * (float)gameTime.ElapsedGameTime.TotalSeconds);

                //Check New Speed of Ship not too high
                NewSpeedOfShip = (float)Math.Sqrt((double)(xspeed * xspeed) + (yspeed * yspeed));
                
                if (NewSpeedOfShip > (SpeedOfLight * .995))
                {
                    //Reset Accelerate
                       xspeed = ShipVelocity.X;
                       yspeed = ShipVelocity.Y;
                }else
                {

                    //Update the Velocity Vector
                    ShipVelocity.X = xspeed;
                    ShipVelocity.Y = yspeed;

               }



           }// Otherwise, check to see whether it was down before.
           // (and therefore just released)
           else if (oldstate.IsKeyDown(Keys.Up))
           {
               // Key has just been released.
               boolEngines = false;
           }




            //XBOXFIRE
            if (XBOX1State.Buttons.A  == ButtonState.Pressed)
            {
                //Make sure not firing too fast
                TimeBetweenBulletSum += (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (TimeBetweenBulletSum > TimeBetweenBullets)
                {

                    float txspeed = 1000.0f;
                    float tyspeed = 0.0f;
                    float txposition;
                    float typosition;

                    int rotation;



                    //Add Bullet
                    TimeBetweenBulletSum = 0.0f;


                    txspeed = (float)(ShipVelocity.X + (BulletBasicSpeed * Math.Sin(ShipRotation)));
                    tyspeed = (float)(ShipVelocity.Y - (BulletBasicSpeed * Math.Cos(ShipRotation)));
                    //Need to find a better way of doing that! use a cos look up table

                    txposition = (float)(ShipPositionVector.X + (BulletDistance * Math.Sin(ShipRotation))); //Set posistion away from craft
                    typosition = (float)(ShipPositionVector.Y - (BulletDistance * Math.Cos(ShipRotation)));



                    rotation = (int)((360.0 / 2 * Math.PI) * ShipRotation);



                    //Fire
                    //Add New Bullet
                    GameTest.Bullet BToAdd = new GameTest.Bullet(txposition, typosition, txspeed, tyspeed, rotation);
                    BulletList.Add(BToAdd);
                    BToAdd = null;

                }

            }




                //Fire
            if (KeyboardS.IsKeyDown(Keys.Space))
            {
                

                //Make sure not firing too fast
                TimeBetweenBulletSum += (float)gameTime.ElapsedGameTime.TotalSeconds;
                if(TimeBetweenBulletSum > TimeBetweenBullets)
                {

                    float txspeed = 1000.0f;
                    float tyspeed = 0.0f;
                    float txposition;
                    float typosition;

                    int rotation;

                  

                    //Add Bullet
                    TimeBetweenBulletSum = 0.0f;
                    
                    
                    txspeed = (float)(ShipVelocity.X + (BulletBasicSpeed * Math.Sin(ShipRotation)));
                    tyspeed = (float)(ShipVelocity.Y - (BulletBasicSpeed * Math.Cos(ShipRotation)));
                    //Need to find a better way of doing that! use a cos look up table

                    txposition = (float)(ShipPositionVector.X + (BulletDistance * Math.Sin(ShipRotation ))); //Set posistion away from craft
                    typosition = (float)(ShipPositionVector.Y - (BulletDistance * Math.Cos(ShipRotation)));

               

                rotation = (int)((360.0 / 2*Math.PI) * ShipRotation);
                
                           
                
                //Fire
                //Add New Bullet
                GameTest.Bullet BToAdd = new GameTest.Bullet(txposition, typosition, txspeed, tyspeed, rotation);
                BulletList.Add(BToAdd);
                BToAdd = null;

                    //PLay Sound
                SBank.PlayCue("fire2");
                
                }

            }



            oldstate = KeyboardS;
            //Update Old XBOX State
            XBOX1StateOld = XBOX1State;


        }//End of Check For Input



        /// This is called when the game should draw itself.
        protected override void Draw(GameTime gameTime)
        {
            graphics.GraphicsDevice.Clear(Color.Black);


            //Start Sprite Drawing
            spriteBatch.Begin(SpriteBlendMode.None, SpriteSortMode.Immediate, SaveStateMode.None);

            eftRadialBlur.Begin();
            eftRadialBlur.CurrentTechnique.Passes[0].Begin();

            


                //BackGround
                //if (DisplayBackground == true) spriteBatch.Draw(BackGroundTester, new Rectangle(0, 0, graphics.GraphicsDevice.Viewport.Width, graphics.GraphicsDevice.Viewport.Height), null, Color.White, 0, new Vector2(0, 0), SpriteEffects.None, 1);
                //Top Left
                if (DisplayBackground == true) spriteBatch.Draw(BackGroundTester, Vector2.Zero, Color.White);
                spriteBatch.End();
                //End Blur
                eftRadialBlur.CurrentTechnique.Passes[0].End();
                eftRadialBlur.End();

                //Start Sprite Drawing
                spriteBatch.Begin(SpriteBlendMode.AlphaBlend);
                if (Menu == false)
                {





                //Draw all the stuff
                try //To make sure does not fail
                {

                    //Draw Simple Ass
                    Rectangle TempRec2 = new Rectangle(0, 0, 0, 0);

                    //Set up temp position Rectangle as cant just get rectangle from asteroid class
                    TempRec2.X = 400;
                    TempRec2.Y = 400;
                    TempRec2.Width = 80;
                    TempRec2.Height = 80;

                    //Animate  s silly ass hole
                    AssTimer += (float)gameTime.ElapsedGameTime.TotalSeconds * AssSpeed;

                    if (AssTimer > 0.4f)
                    {
                        AssTimer = 0;
                        AssFrame++;
                        if (AssFrame > 9) AssFrame = 1;
                    }



                    bumangle += rotationspeed;
                    if (rotationspeed > (Math.PI * 2)) rotationspeed = 1;

                    /*
                    if (AssFrame == 1) spriteBatch.Draw(Bum1Texture, TempRec2, null, Color.White, bumangle, Bum1Origin, SpriteEffects.None, 0.5f);
                    if (AssFrame == 2) spriteBatch.Draw(Bum2Texture, TempRec2, null, Color.White, bumangle, Bum2Origin, SpriteEffects.None, 0.5f);
                    if (AssFrame == 3) spriteBatch.Draw(Bum3Texture, TempRec2, null, Color.White, bumangle, Bum3Origin, SpriteEffects.None, 0.5f);
                    if (AssFrame == 4) spriteBatch.Draw(Bum4Texture, TempRec2, null, Color.White, bumangle, Bum4Origin, SpriteEffects.None, 0.5f);
                    if (AssFrame == 5) spriteBatch.Draw(Bum5Texture, TempRec2, null, Color.White, bumangle, Bum5Origin, SpriteEffects.None, 0.5f);
                    if (AssFrame == 6) spriteBatch.Draw(Bum6Texture, TempRec2, null, Color.White, bumangle, Bum6Origin, SpriteEffects.None, 0.5f);
                    if (AssFrame == 7) spriteBatch.Draw(Bum7Texture, TempRec2, null, Color.White, bumangle, Bum7Origin, SpriteEffects.None, 0.5f);
                    if (AssFrame == 8) spriteBatch.Draw(Bum8Texture, TempRec2, null, Color.White, bumangle, Bum8Origin, SpriteEffects.None, 0.5f);
                    if (AssFrame == 9) spriteBatch.Draw(Bum9Texture, TempRec2, null, Color.White, bumangle, Bum9Origin, SpriteEffects.None, 0.5f);
                    */






                    //In Case non Black HOles
                    foreach (GameTest.BlackHole BLACK in BlackHoleList)
                    {
                        ++BLACK.FrameCount;

                        //Spin
                        BLACK.RotationAngle += BLACK.RotationSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        if (BLACK.RotationAngle > (Math.PI * 2)) BLACK.RotationAngle = 0.0f;

                        if (BLACK.FrameCount > 10)
                        {
                            BLACK.FrameCount = 0;
                            ++BLACK.Frame; //Increase Frame

                            //Ensure not too far
                            if (BLACK.Frame > 11) BLACK.Frame = 0;


                        }

                        //Set Tint
                        BLACK.HoleColour = Color.MidnightBlue;


                        //Draw Black Hole
                        if (BLACK.Frame == 0) spriteBatch.Draw(BH0, BLACK.BHPositionRect, null, BLACK.HoleColour, (float)BLACK.RotationAngle, BH0Origin, SpriteEffects.None, 0);
                        if (BLACK.Frame == 1) spriteBatch.Draw(BH1, BLACK.BHPositionRect, null, BLACK.HoleColour, (float)BLACK.RotationAngle, BH1Origin, SpriteEffects.None, 0);
                        if (BLACK.Frame == 2) spriteBatch.Draw(BH2, BLACK.BHPositionRect, null, BLACK.HoleColour, (float)BLACK.RotationAngle, BH2Origin, SpriteEffects.None, 0);
                        if (BLACK.Frame == 3) spriteBatch.Draw(BH3, BLACK.BHPositionRect, null, BLACK.HoleColour, (float)BLACK.RotationAngle, BH3Origin, SpriteEffects.None, 0);
                        if (BLACK.Frame == 4) spriteBatch.Draw(BH2, BLACK.BHPositionRect, null, BLACK.HoleColour, (float)BLACK.RotationAngle, BH2Origin, SpriteEffects.None, 0);
                        if (BLACK.Frame == 5) spriteBatch.Draw(BH1, BLACK.BHPositionRect, null, BLACK.HoleColour, (float)BLACK.RotationAngle, BH1Origin, SpriteEffects.None, 0);
                        if (BLACK.Frame == 6) spriteBatch.Draw(BH0, BLACK.BHPositionRect, null, BLACK.HoleColour, (float)BLACK.RotationAngle, BH0Origin, SpriteEffects.None, 0);
                        if (BLACK.Frame == 7) spriteBatch.Draw(BH4, BLACK.BHPositionRect, null, BLACK.HoleColour, (float)BLACK.RotationAngle, BH4Origin, SpriteEffects.None, 0);
                        if (BLACK.Frame == 8) spriteBatch.Draw(BH5, BLACK.BHPositionRect, null, BLACK.HoleColour, (float)BLACK.RotationAngle, BH5Origin, SpriteEffects.None, 0);
                        if (BLACK.Frame == 9) spriteBatch.Draw(BH6, BLACK.BHPositionRect, null, BLACK.HoleColour, (float)BLACK.RotationAngle, BH6Origin, SpriteEffects.None, 0);
                        if (BLACK.Frame == 10) spriteBatch.Draw(BH5, BLACK.BHPositionRect, null, BLACK.HoleColour, (float)BLACK.RotationAngle, BH5Origin, SpriteEffects.None, 0);
                        if (BLACK.Frame == 11) spriteBatch.Draw(BH4, BLACK.BHPositionRect, null, BLACK.HoleColour, (float)BLACK.RotationAngle, BH4Origin, SpriteEffects.None, 0);




                    }

                    //Draw the Bullets, Bodies and All 
                    foreach (GameTest.Bullet B in BulletList)
                    {
                        Rectangle TempRec = new Rectangle(0, 0, 0, 0);



                        //No Tint On Bullet yet, just White

                        //Work out Tail Position
                        Vector2 UnitDistance = new Vector2(B.XPosition - B.LastXPosition, B.YPosition - B.LastYPosition);
                        //Make Unit Vector
                        UnitDistance.Normalize();

                        //Set up temp position Rectangle as cant just get rectangle from asteroid class
                        TempRec.X = (int)(B.XPosition - (UnitDistance.X * BulletDistanceScaler * BulletSize));
                        TempRec.Y = (int)(B.YPosition - (UnitDistance.Y * BulletDistanceScaler * BulletSize));
                        TempRec.Width = (int)(BulletSize * BulletTailScale);
                        TempRec.Height = (int)(BulletSize * 1.5 * BulletTailScale);


                        float TailRotation = 0;
                        //Working out the Quadrant we are in
                        int TempSide = 0;
                        if (UnitDistance.X > 0)
                        {
                            if (UnitDistance.Y > 0)
                            {
                                TempSide = 4;
                            }
                            else
                            {
                                TempSide = 2;
                            }
                        }
                        else
                        {
                            if (UnitDistance.Y > 0)
                            {
                                TempSide = 3;
                            }
                            else
                            {
                                TempSide = 1;
                            }
                        }

                        if (TempSide == 1)
                        {
                            //Top Left Quadrant
                            TailRotation = -(float)Math.Atan(UnitDistance.X / UnitDistance.Y);
                        }
                        if (TempSide == 2)
                        {
                            //Top Left Quadrant
                            TailRotation = -(float)Math.Atan(UnitDistance.X / UnitDistance.Y);
                        }
                        if (TempSide == 3)
                        {
                            //Top Left Quadrant
                            TailRotation = +(float)(Math.Atan(UnitDistance.Y / UnitDistance.X) - (Math.PI / 2));
                        }
                        if (TempSide == 4)
                        {
                            //Top Left Quadrant
                            TailRotation = +(float)(Math.Atan(UnitDistance.Y / UnitDistance.X) + (Math.PI / 2));
                        }


                        if (B.TailFrame == 0) spriteBatch.Draw(BTail1, TempRec, null, Color.White, TailRotation, BTailOrigin1, SpriteEffects.None, .98f);
                        if (B.TailFrame == 1) spriteBatch.Draw(BTail2, TempRec, null, Color.White, TailRotation, BTailOrigin2, SpriteEffects.None, .98f);

                        //Set up temp position Rectangle as cant just get rectangle from asteroid class
                        TempRec.X = (int)B.XPosition;
                        TempRec.Y = (int)B.YPosition;
                        TempRec.Width = BulletSize;
                        TempRec.Height = BulletSize;

                        //Draw Bulet
                        if (B.Frame == 1) spriteBatch.Draw(BBody1, TempRec, null, Color.White, B.Rotation, BBodyOrigin1, SpriteEffects.None, .98f);
                        if (B.Frame == 2) spriteBatch.Draw(BBody2, TempRec, null, Color.White, B.Rotation, BBodyOrigin2, SpriteEffects.None, .98f);
                        if (B.Frame == 3) spriteBatch.Draw(BBody3, TempRec, null, Color.White, B.Rotation, BBodyOrigin3, SpriteEffects.None, .98f);
                        if (B.Frame == 4) spriteBatch.Draw(BBody4, TempRec, null, Color.White, B.Rotation, BBodyOrigin4, SpriteEffects.None, .98f);
                        if (B.Frame == 5) spriteBatch.Draw(BBody5, TempRec, null, Color.White, B.Rotation, BBodyOrigin5, SpriteEffects.None, .98f);
                        if (B.Frame == 6) spriteBatch.Draw(BBody6, TempRec, null, Color.White, B.Rotation, BBodyOrigin6, SpriteEffects.None, .98f);

                        B.BulletDelay += (float)gameTime.ElapsedGameTime.TotalSeconds;

                        if (B.BulletDelay > TimeInSecondsBetweenBulletFrames)
                        {
                            B.BulletDelay = 0.0f;
                            ++B.Frame;
                            ++B.TailFrame;
                            if (B.Frame > 6) B.Frame = 1;
                            if (B.TailFrame > 1) B.TailFrame = 0;
                        }


                    }


                    //Ok Depending on the Ship State
                    if (boolEngines == false)
                    {
                        //Draw Normal Ship
                        spriteBatch.Draw(ShipTexture, ShipPositionRectangle, null, Color.White, ShipRotation, ShipOrigin, SpriteEffects.None, 0.4f);
                    }
                    else
                    {
                        //If Engines Firing
                        intEngineFrameCount += 1;

                        if (intEngineFrameCount > 0) //Quick Animatin
                        {
                            intEngineFrameCount = 0;

                            ++intEngineFrame;
                            if (intEngineFrame > 6) //Max Number Frames
                                intEngineFrame = 1; //Reset, rem will add one before doing anything!
                        }

                        if (intEngineFrame == 1) spriteBatch.Draw(ShipEngineTexture1, ShipPositionRectangle, null, Color.White, ShipRotation, ShipOriginEngine1, SpriteEffects.None, 0.4f);
                        if (intEngineFrame == 2) spriteBatch.Draw(ShipEngineTexture2, ShipPositionRectangle, null, Color.White, ShipRotation, ShipOriginEngine2, SpriteEffects.None, 0.4f);
                        if (intEngineFrame == 3) spriteBatch.Draw(ShipEngineTexture3, ShipPositionRectangle, null, Color.White, ShipRotation, ShipOriginEngine3, SpriteEffects.None, 0.4f);
                        if (intEngineFrame == 4) spriteBatch.Draw(ShipEngineTexture4, ShipPositionRectangle, null, Color.White, ShipRotation, ShipOriginEngine4, SpriteEffects.None, 0.4f);
                        if (intEngineFrame == 5) spriteBatch.Draw(ShipEngineTexture5, ShipPositionRectangle, null, Color.White, ShipRotation, ShipOriginEngine5, SpriteEffects.None, 0.4f);
                        if (intEngineFrame == 6) spriteBatch.Draw(ShipEngineTexture6, ShipPositionRectangle, null, Color.White, ShipRotation, ShipOriginEngine6, SpriteEffects.None, 0.4f);

                    }

                    //For Each MiniRock
                    foreach (GameTest.MiniRock MR in MiniRockList)
                    {
                        Rectangle TempRec = new Rectangle(0, 0, 0, 0);

                        //Set up temp position Rectangle as cant just get rectangle from asteroid class
                        TempRec.X = (int)MR.XPosition;
                        TempRec.Y = (int)MR.YPosition;
                        TempRec.Width = MiniRockSize;
                        TempRec.Height = MiniRockSize;

                        MR.MiniRockColour = Color.White; //No Tint

                        //Draw Rock
                        spriteBatch.Draw(MiniR, TempRec, null, MR.MiniRockColour, 0, MiniRockOrigin, SpriteEffects.None, 0.99f);

                    }




                    //For Each Asteroid
                    foreach (GameTest.Asteroid AST in AsteroidList)
                    {
                        Rectangle TempRec = new Rectangle(0, 0, 0, 0);

                        //Set up temp position Rectangle as cant just get rectangle from asteroid class
                        TempRec.X = (int)AST.ASPositionRECX;
                        TempRec.Y = (int)AST.ASPositionRECY;
                        TempRec.Width = (int)AST.ASPositionWidth;
                        TempRec.Height = (int)AST.ASPositionHeight;



                        AST.RotationAngle += AST.RotationSpeed;

                        if (AST.RotationAngle > (2 * Math.PI)) AST.RotationAngle -= (float)(2 * Math.PI);
                        if (AST.RotationAngle < 0) AST.RotationAngle += (float)(2 * Math.PI);

                        //Drawdepending on state
                        if (AST.Alive == true)
                        {
                            //Draw Normal 
                            //Draw Asteroid
                            if (AST.JustHit == true)
                            {
                                AST.JustHitTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                                if (AST.JustHitTimer > TimeOfRedAsteroid) AST.JustHit = false;
                                //System.Diagnostics.Debug.WriteLine("JustHIt - " + AST.JustHit.ToString());
                                AST.AsteroidColour = Color.Red;

                                //Draw right Type of Asteroid
                                if (AST.Type == 1) spriteBatch.Draw(AsteroidTexture, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidOrigin, SpriteEffects.None, 0.5f);
                                if (AST.Type == 2) spriteBatch.Draw(Asteroid2Texture, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, Asteroid2Origin, SpriteEffects.None, 0.5f);
                                if (AST.Type == 3) spriteBatch.Draw(Asteroid3Texture, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, Asteroid3Origin, SpriteEffects.None, 0.5f);
                            }
                            else
                            {


                                AST.AsteroidColour = Color.White;
                                //Normal
                                //Draw right Type of Asteroid
                                if (AST.Type == 1) spriteBatch.Draw(AsteroidTexture, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidOrigin, SpriteEffects.None, 0.5f);
                                if (AST.Type == 2) spriteBatch.Draw(Asteroid2Texture, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, Asteroid2Origin, SpriteEffects.None, 0.5f);
                                if (AST.Type == 3) spriteBatch.Draw(Asteroid3Texture, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, Asteroid3Origin, SpriteEffects.None, 0.5f);
                            }

                        }



                        else
                        {
                            if (AST.TrueDead != true)
                            {
                                AST.FrameCount += (float)gameTime.ElapsedGameTime.TotalSeconds;


                                if (AST.FrameCount > TimeInSecondsBetweenAsteroidFrames * (AST.Diameter / 2) / 80.0f)
                                {
                                    AST.FrameCount = 0.0f;



                                    if ((AST.Frame == 4) && (AST.HaveExtraFrame < 2))
                                    {
                                        --AST.Frame;
                                        AST.HaveExtraFrame++;
                                    }


                                    ++AST.Frame;
                                    if (AST.Frame > 27)
                                    {

                                        AST.HaveExtraFrame = 0;
                                        AST.Alive = false;
                                        AST.TrueDead = true;
                                        //will this help?
                                    }


                                }

                                AST.AsteroidColour = Color.White;

                                TempRec.Width = (int)(AST.Diameter * 3);
                                TempRec.Height = (int)(AST.Diameter * 3);

                                //Draw Frames
                                if (AST.Frame == 1) spriteBatch.Draw(AsteroidExp1, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin1, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 2) spriteBatch.Draw(AsteroidExp2, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin2, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 3) spriteBatch.Draw(AsteroidExp3, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin3, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 4) spriteBatch.Draw(AsteroidExp4, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin4, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 5) spriteBatch.Draw(AsteroidExp5, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin5, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 6) spriteBatch.Draw(AsteroidExp6, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin6, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 7) spriteBatch.Draw(AsteroidExp7, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin7, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 8) spriteBatch.Draw(AsteroidExp8, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin8, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 9) spriteBatch.Draw(AsteroidExp9, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin9, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 10) spriteBatch.Draw(AsteroidExp10, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin10, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 11) spriteBatch.Draw(AsteroidExp11, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin11, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 12) spriteBatch.Draw(AsteroidExp12, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin12, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 13) spriteBatch.Draw(AsteroidExp13, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin13, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 14) spriteBatch.Draw(AsteroidExp14, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin14, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 15) spriteBatch.Draw(AsteroidExp15, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin15, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 16) spriteBatch.Draw(AsteroidExp16, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin16, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 17) spriteBatch.Draw(AsteroidExp17, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin17, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 18) spriteBatch.Draw(AsteroidExp18, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin18, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 19) spriteBatch.Draw(AsteroidExp19, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin19, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 20) spriteBatch.Draw(AsteroidExp20, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin20, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 21) spriteBatch.Draw(AsteroidExp21, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin21, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 22) spriteBatch.Draw(AsteroidExp22, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin22, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 23) spriteBatch.Draw(AsteroidExp23, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin23, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 24) spriteBatch.Draw(AsteroidExp24, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin24, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 25) spriteBatch.Draw(AsteroidExp25, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin25, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 26) spriteBatch.Draw(AsteroidExp26, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin26, SpriteEffects.None, 0.5f);
                                if (AST.Frame == 27) spriteBatch.Draw(AsteroidExp27, TempRec, null, AST.AsteroidColour, (float)AST.RotationAngle, AsteroidExpOrigin27, SpriteEffects.None, 0.5f);


                            }
                        }

                    }




                    //spriteBatch.Draw(IntroPage, new Rectangle(0, 0, graphics.GraphicsDevice.Viewport.Width, graphics.GraphicsDevice.Viewport.Height), null, Color.White, 0, new Vector2(0, 0), SpriteEffects.None, 0.5f);
                    //Draw Ufo Test
                    //spriteBatch.Draw(UfoTexture,new Rectangle(300,300,90,90), null, Color.White, ShipRotation , UfoOrigin , SpriteEffects.None, 0.5f);


                }
                catch
                {
                    //Do NOthing, no black holes
                }



                //Testing 
                //System.Diagnostics.Debug.WriteLine("Ship X : " + ShipPositionRectangle.X);
                //System.Diagnostics.Debug.WriteLine("Ship Y : " + ShipPositionRectangle.Y);

                /*
                //Drawing Text on the Screen
                spriteBatch.DrawString(PericlesFont, "Black Holes and Ass Steroids 360 v.01", txtNumberAsteroids,Color.White);
                spriteBatch.DrawString(PericlesFontSmall, "\nMax. Number of Asteroids Set: " + NumberOfAsteroids + "\nNumber of Asteroid Objects: " + AsteroidList.Count + "\nNumber of Black Holes: " + BlackHoleList.Count + "\nNumber of Projectiles: " + BulletList.Count + "\nNumber of Particles: " + MiniRockList.Count + "\nShipX: " + ShipPositionVector.X + "\nShipY: " + ShipPositionVector.Y + "\nAsteroids off Screen: " + NumberAsteroidsOffScreen + "\nNumber Of Asteroids Destroyed: " + NumberOfAsteroidsDestroyed,new Vector2(txtNumberAsteroids.X, txtNumberAsteroids.Y + 5) , Color.White);
                */
                //REset Count
                NumberAsteroidsOffScreen = 0;

               

            }
            else
            {
                //Draw Menu
                spriteBatch.Draw(IntroPage, new Rectangle(0, 0, graphics.GraphicsDevice.Viewport.Width, graphics.GraphicsDevice.Viewport.Height), null, Color.White, 0, new Vector2(0, 0), SpriteEffects.None, 0.5f);
            }
            spriteBatch.End();
            //End Sprite Drawing
            base.Draw(gameTime);
        }






        private void CheckForMiniRocks()
        {
            //Display Number we have
            //System.Diagnostics.Debug.WriteLine("Number of MiniRocks - " + MiniRockList.Count);
            
            //Adds new Rocks
            float RndX = 0;
            float RndY = 0;
            float RndXS = 0.0f;
            float RndYS = 0.0f;

            bool WithinLimits = false;

            //Netx POsition Finding Stuff
            int Side = 0;



            if (MiniRockList.Count < NumberOfMiniRocks)
            {

                if (MiniRockList.Count < (NumberOfMiniRocksEdge))//Just add if not maxed
                {

                    Random Random = new Random();

                    do
                    {
                        //Don't Leave Loop Until Asteroid has ok cordinates

                        //Old Position Finder
                        /*
                        RndX = (float)((-400) + Random.NextDouble() * (graphics.GraphicsDevice.Viewport.Width + (800)));
                        RndY = (float)((-400) + Random.NextDouble() * (graphics.GraphicsDevice.Viewport.Height + (800)));

                        //Check if going to be off screen
                        if (((RndX > (0)) && (RndX < (graphics.GraphicsDevice.Viewport.Width))) || ((RndY > (0)) && (RndY < (graphics.GraphicsDevice.Viewport.Height))))
                        {
                            //Get Rid of Asteroid
                            WithinLimits = false;
                        }
                        else
                        {
                            WithinLimits = true;
                        }
                    }
                
                    */

                        Side = Convert.ToInt32(3 * Random.NextDouble());

                        //System.Diagnostics.Debug.WriteLine("Side - " + Side);
                        if (Side == 0)
                        {
                            //Top
                            RndY = -100;
                            RndX = (float)(-100 + (Random.NextDouble() * (graphics.GraphicsDevice.Viewport.Width + 200)));
                        }
                        if (Side == 1)
                        {
                            //Bottom
                            RndY = 100 + graphics.GraphicsDevice.Viewport.Height;
                            RndX = (float)(-100 + (Random.NextDouble() * (graphics.GraphicsDevice.Viewport.Width + 200)));
                        }
                        if (Side == 2)
                        {
                            //Left
                            RndX = -100;
                            RndY = (float)(-100 + (Random.NextDouble() * (graphics.GraphicsDevice.Viewport.Height + 200)));
                        }
                        if (Side == 3)
                        {
                            //Right
                            RndX = 100 + graphics.GraphicsDevice.Viewport.Width;
                            RndY = (float)(-100 + (Random.NextDouble() * (graphics.GraphicsDevice.Viewport.Height + 200)));
                        }

                        //RndXS = (float)((-MiniRockMaxStartSpeed / 2) + (Random.NextDouble() * MiniRockMaxStartSpeed));
                        //RndYS = (float)((-MiniRockMaxStartSpeed / 2) + (Random.NextDouble() * MiniRockMaxStartSpeed));

                        //Have No Speed
                        RndXS = 0.0f;
                        RndYS = 0.0f;


                        //Add New MiniRock
                        GameTest.MiniRock RockToAdd = new GameTest.MiniRock(RndX, RndY, RndXS, RndYS);
                        MiniRockList.Add(RockToAdd);
                        RockToAdd = null;

                        WithinLimits = true; //with this method is always ok


                    } while (WithinLimits == false);
                }
            }

            else
            {
                //If Too Many
                MiniRockList.RemoveAt(0);
            }
            }






        private void CheckAsteroidCount()
        {
            //Display Number we have
            //System.Diagnostics.Debug.WriteLine("Number of Asteroids - " + AsteroidList.Count);


            //Adds New Asteroids

            float RndX = 0;
            float RndY = 0;
            float RndXS;
            float RndYS;
            int RndRad;
            float RndRSpeed;

            int RndType;

            //For new place finding
            int Side;


            //Quick Check if too many asteroids (only in debug this will happen)

            if (AsteroidList.Count > NumberOfAsteroids)
            {
                AsteroidList.RemoveAt(0);
            }


            if (AsteroidList.Count < NumberOfAsteroids)
            {
                

                Random Random = new Random();

                RndType = Random.Next(100);

                if (RndType > 98)
                {
                    RndType = 2;
                }
                else
                {
                    if (RndType < 60)
                    {

                        RndType = 1;
                    }
                    else
                    {
                        RndType = 3;
                    }
                }

                Side = Convert.ToInt32(3 * Random.NextDouble());

                if (Side == 0)
                {
                    //Top
                    RndY = -100;
                    RndX = (float)(-100 + (Random.NextDouble() * (graphics.GraphicsDevice.Viewport.Width + 200)));
                }
                if (Side == 1)
                {
                    //Bottom
                    RndY = 100 + graphics.GraphicsDevice.Viewport.Height;
                    RndX = (float)(-100 + (Random.NextDouble() * (graphics.GraphicsDevice.Viewport.Width + 200)));
                }
                if (Side == 2)
                {
                    //Left
                    RndX = -100;
                    RndY = (float)(-100 + (Random.NextDouble() * (graphics.GraphicsDevice.Viewport.Height + 200)));
                }
                if (Side == 3)
                {
                    //Right
                    RndX = 100 + graphics.GraphicsDevice.Viewport.Width;
                    RndY = (float)(-100 + (Random.NextDouble() * (graphics.GraphicsDevice.Viewport.Height + 200)));
                }

                //Set the asteroid starting speed
                bool FastEnough = false;
                do
                {

                    RndXS = (float)((-AsteroidMaxStartSpeed / 2) + (Random.NextDouble() * AsteroidMaxStartSpeed));
                    RndYS = (float)((-AsteroidMaxStartSpeed / 2) + (Random.NextDouble() * AsteroidMaxStartSpeed));

                    if ((Math.Abs(RndXS) > AsteroidMaxStartSpeed / 30) || (Math.Abs(RndYS) > AsteroidMaxStartSpeed / 30))
                    {
                        FastEnough = true;
                    }

                } while (FastEnough == false);



                do
                {
                    RndRad = (int)(Random.NextDouble() * AsteroidMaxdiameter);
                } while (RndRad < AsteroidMindiameter);


                RndRSpeed = (float)((-AsteroidMaxStartRotationSpeed / 2) + (AsteroidMaxStartRotationSpeed * Random.NextDouble()));
                
                                 
                //Add New Asteroid
                GameTest.Asteroid AsteroidToAdd = new GameTest.Asteroid(RndX, RndY, RndXS, RndYS, RndRad, RndRSpeed, RndType);
                AsteroidList.Add(AsteroidToAdd);
                AsteroidToAdd = null;
                
            }
            

        }

        private void CalculateGravity(GameTime gameTime)
        {
            //Work out acceleration of gravity upon ship, if over light speed after acceleration then scale to light speed
            foreach (GameTest.BlackHole hole in BlackHoleList)
            {
                //Work out stuff on ship
                //Ok this uses the unit vector technique

                //Basically we work out the difference in x and y, + or - , then diviide by length and get unit vectors
                //times these by grav strength 
                double XDiff;
                double YDiff;
                double UnitX;
                double UnitY;
                double DistanceToMass;
                double GravStrength;

                float PercentageOfLightSquared;


                XDiff = hole.XPosition - ShipPositionVector.X;  //Work out diff x and y
                YDiff = hole.YPosition - ShipPositionVector.Y;

                DistanceToMass = Math.Sqrt((XDiff * XDiff) + (YDiff * YDiff)); // Ye Old Pithagoras, to get distance from mass

                UnitX = XDiff / DistanceToMass;  //Get unit vectors in right direction 
                UnitY = YDiff / DistanceToMass;

                GravStrength = ((G * hole.Mass) / (((DistanceToMass) * (DistanceToMass)))); // Ye old GM/r^2 , work out acc due to grav

                //Calculate Acceleration
                xspeed = (float)(xspeed + (UnitX * GravStrength * (float)gameTime.ElapsedGameTime.TotalSeconds));  // acceleration * Unit in x and y!
                yspeed = (float)(yspeed + (UnitY * GravStrength * (float)gameTime.ElapsedGameTime.TotalSeconds));

                //Check New Speed of Ship not too high (To Optimize will do squares
                //NewSpeedOfShip = (float)Math.Sqrt((double)(xspeed * xspeed) + (yspeed * yspeed));
                NewSpeedOfShip = (float)((xspeed * xspeed) + (yspeed * yspeed));

                PercentageOfLightSquared = (float)(SpeedOfLight * .995);

                if (NewSpeedOfShip > (PercentageOfLightSquared*PercentageOfLightSquared))
                {
                    NewSpeedOfShip = (float)Math.Sqrt(NewSpeedOfShip); // Only do the Square root if have to

                    //Scale to Light Speed
                    xspeed = (float)(xspeed * ((SpeedOfLight * .995) / NewSpeedOfShip));
                    yspeed = (float)(yspeed * ((SpeedOfLight * .995) / NewSpeedOfShip));
                }

                //Update the Velocity Vector
                ShipVelocity.X = xspeed;
                ShipVelocity.Y = yspeed;


                //Now For Each Asteroid About
                foreach (GameTest.Asteroid ast in AsteroidList)
                {
                  
                    XDiff = hole.XPosition - ast.XPosition;  //Work out diff x and y
                    YDiff = hole.YPosition - ast.YPosition;

                    DistanceToMass = Math.Sqrt((XDiff * XDiff) + (YDiff * YDiff)); // Ye Old Pithagoras, to get distance from mass

                    UnitX = XDiff / DistanceToMass;  //Get unit vectors in right direction 
                    UnitY = YDiff / DistanceToMass;

                    GravStrength = ((G * hole.Mass) / (((DistanceToMass) * (DistanceToMass)))); // Ye old GM/r^2 , work out acc due to grav

                    //Put limit on Grav Strength
                    if ((ast.HitByAsteroid == true) && (GravStrength > GravStrengthMaxInAsteroid)) GravStrength = GravStrengthMaxInAsteroid;

                    //Only stop if going into blackhole
                    if ((ast.Health < 0)&&(ast.HasHitCentre == true))
                    {
                        //No Change
                        ast.XSpeed = 0;
                        ast.YSpeed = 0;
                    }

                    else
                    {



                        //Calculate Acceleration
                        ast.XSpeed = (float)(ast.XSpeed + (UnitX * GravStrength * (float)gameTime.ElapsedGameTime.TotalSeconds));  // acceleration * Unit in x and y!
                        ast.YSpeed = (float)(ast.YSpeed + (UnitY * GravStrength * (float)gameTime.ElapsedGameTime.TotalSeconds));

                       


                    }
                    //Update the Velocity Vector
                    ast.VelocityVectorX = ast.XSpeed;
                    ast.VelocityVectorY = ast.YSpeed;
                   
                }

                //Now For Each Bullet About
                foreach (GameTest.Bullet ast in BulletList)
                {

                    XDiff = hole.XPosition - ast.XPosition;  //Work out diff x and y
                    YDiff = hole.YPosition - ast.YPosition;

                    DistanceToMass = Math.Sqrt((XDiff * XDiff) + (YDiff * YDiff)); // Ye Old Pithagoras, to get distance from mass

                    UnitX = XDiff / DistanceToMass;  //Get unit vectors in right direction 
                    UnitY = YDiff / DistanceToMass;

                    GravStrength = ((G * hole.Mass) / (((DistanceToMass) * (DistanceToMass)))); // Ye old GM/r^2 , work out acc due to grav

                    //Calculate Acceleration
                    ast.XSpeed = (float)(ast.XSpeed + (UnitX * GravStrength * BulletGravityScaler * (float)gameTime.ElapsedGameTime.TotalSeconds));  // acceleration * Unit in x and y!
                    ast.YSpeed = (float)(ast.YSpeed + (UnitY * GravStrength * BulletGravityScaler* (float)gameTime.ElapsedGameTime.TotalSeconds));

                  
                }


                //Now For Each MiniRock About
                foreach (GameTest.MiniRock MR in MiniRockList)
                {
                    float NewSpeedOfRock;

                    XDiff = hole.XPosition - MR.XPosition;  //Work out diff x and y
                    YDiff = hole.YPosition - MR.YPosition;

                    DistanceToMass = Math.Sqrt((XDiff * XDiff) + (YDiff * YDiff)); // Ye Old Pithagoras, to get distance from mass

                    UnitX = XDiff / DistanceToMass;  //Get unit vectors in right direction 
                    UnitY = YDiff / DistanceToMass;

                    GravStrength = ((G * hole.Mass) / (((DistanceToMass) * (DistanceToMass)))); // Ye old GM/r^2 , work out acc due to grav

                    //Calculate Acceleration
                    MR.XSpeed = (float)(MR.XSpeed + (UnitX * GravStrength * MiniRockGravityScaler* (float)gameTime.ElapsedGameTime.TotalSeconds));  // acceleration * Unit in x and y!
                    MR.YSpeed = (float)(MR.YSpeed + (UnitY * GravStrength * MiniRockGravityScaler * (float)gameTime.ElapsedGameTime.TotalSeconds));

                    //Check New Speed of Ship not too high (To Optimize will do squares
                    //NewSpeedOfShip = (float)Math.Sqrt((double)(xspeed * xspeed) + (yspeed * yspeed));
                    NewSpeedOfRock = (float)((MR.XSpeed * MR.XSpeed) + (MR.YSpeed * MR.YSpeed));


                    if (NewSpeedOfRock > (MiniRockMaxSpeed * MiniRockMaxSpeed))
                    {
                        NewSpeedOfRock = (float)Math.Sqrt(NewSpeedOfRock); // Only do the Square root if have to

                        //Scale to Light Speed
                        MR.XSpeed = (float)(MR.XSpeed * ((MiniRockMaxSpeed) / NewSpeedOfRock));
                        MR.YSpeed = (float)(MR.YSpeed * ((MiniRockMaxSpeed) / NewSpeedOfRock));
                    }


                 }

            }

            }


        
        //Update the Sprites Position
        private void UpdatePositions(GameTime gameTime)
        {
            //Check Wrap
            //Set up the boundaries for the wrapping featureS
            int MaxX = graphics.GraphicsDevice.Viewport.Width + 100;
            int MinX = -100 ;
            int MaxY = graphics.GraphicsDevice.Viewport.Height + 100;
            int MinY = -100 ;
            

            //Update Bullet Positions and Ensure that are not in Black Hole
            try
            {
                foreach (GameTest.Bullet A in BulletList)
                {
                    //Update Last Positions for Tails
                    A.LastXPosition = A.XPosition;
                    A.LastYPosition = A.YPosition;

                    //Move the bullet
                    A.XPosition += A.XSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                    A.YPosition += A.YSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;

                   
                    //Check Not Disapeared!
                    if ((A.XPosition < -(300)) || (A.XPosition > graphics.GraphicsDevice.Viewport.Width + (300)) || (A.YPosition < -(300)) || (A.YPosition > graphics.GraphicsDevice.Viewport.Height + (300)))
                    {
                        A.Alive = false;
                        

                    }
                    
                    //Make Sure Not in Black Hole
                    BoundingSphere BulletSphere = new BoundingSphere(new Vector3(A.XPosition, A.YPosition, 0), (BulletSize/2));

                    foreach (GameTest.BlackHole BH in BlackHoleList)
                    {

                        BoundingSphere BHSphere = new BoundingSphere(new Vector3(BH.XPosition, BH.YPosition, 0), (BH.Diameter / 2) * DistanceInBlackHoleFactor);

                        if (BHSphere.Intersects(BulletSphere)) A.Alive = false;
                       

                    }


                }

                ObjectToDestroyCollection.Clear();


                bool done = false;
                NumberAsteroidsOffScreen = 0;

                foreach (GameTest.Asteroid A in AsteroidList)
                {
                    //Make Sure Zero if Dead
                    if (A.HasHitCentre == true)
                    {
                        A.VelocityVectorX = 0;
                        A.VelocityVectorY = 0;
                    } // also in grav calculations


                    A.XPosition += A.VelocityVectorX * (float)gameTime.ElapsedGameTime.TotalSeconds;
                    A.YPosition += A.VelocityVectorY * (float)gameTime.ElapsedGameTime.TotalSeconds;



                    bool HasWrapped = false; //Used to see if needed wrap or not

                    do
                    {


                        done = false;


                        // Wrap if needed
                        if (A.XPosition > MaxX)
                        {
                            A.XPosition = -50;
                            done = true;
                            HasWrapped = true;

                            
                        }

                        else if (A.XPosition < MinX)
                        {
                            A.XPosition = graphics.GraphicsDevice.Viewport.Width + 50;
                            done = true;
                            HasWrapped = true;
                            
                        }

                        if (A.YPosition > MaxY)
                        {
                            A.YPosition = -50;
                            HasWrapped = true;
                            
                        }

                        else if (A.YPosition < MinY)
                        {
                            A.YPosition = graphics.GraphicsDevice.Viewport.Height + +50;
                            done = true;
                            HasWrapped = true;
                            
                        }
                    } while (done == true);


                    //if has been off screen and is too fast then destroy
                    if (HasWrapped == true)
                    {
                        //If too fast then destory

                        if ((Math.Abs(A.XSpeed) > MaxAsteroidSpeedBeforeRemoval) || (Math.Abs(A.YSpeed) > MaxAsteroidSpeedBeforeRemoval))
                        {
                            A.Alive = false;
                            A.TrueDead = true;
                        }
                    }
                    
                    A.ASPositionRECX = (int)A.XPosition;
                    A.ASPositionRECY = (int)A.YPosition;



                    //Check and Count the number offscreen

                    if ((A.YPosition < 0) || (A.YPosition > graphics.GraphicsDevice.Viewport.Height) || (A.XPosition < 0) || (A.XPosition > graphics.GraphicsDevice.Viewport.Width))
                    {
                        //Add to count
                        NumberAsteroidsOffScreen++;
                    }
               
                }

                //Now Destroy all the Asteroids that we need to . I GET AN ERROR FOR SOME REASON

                
                

                
                
                
                
                
                //Now Update and maybe destroy the minirocks
                    foreach (GameTest.MiniRock MR in MiniRockList)
                    {
                        MR.XPosition += MR.XSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        MR.YPosition += MR.YSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;

                        //Check Not Disapeared!
                        if ((MR.XPosition < -(300)) || (MR.XPosition > graphics.GraphicsDevice.Viewport.Width + (300)) || (MR.YPosition < -(300)) || (MR.YPosition > graphics.GraphicsDevice.Viewport.Height + (300)))
                        {
                            //Get Rid of MiniRock (Use Asteroid to Destroy stuff as principle is the same!
                            GameTest.ObjectToDestroy tempMiniRock = new GameTest.ObjectToDestroy(MiniRockList.IndexOf(MR));
                            ObjectToDestroyCollection.Add(tempMiniRock);
                            tempMiniRock = null;
                        }

                        //Make Sure Not in Black Hole
                        BoundingSphere MRSphere = new BoundingSphere(new Vector3(MR.XPosition, MR.YPosition, 0), MiniRockSize / 2);

                        foreach (GameTest.BlackHole BH in BlackHoleList)
                        {

                            BoundingSphere BHSphere = new BoundingSphere(new Vector3(BH.XPosition, BH.YPosition, 0), (BH.Diameter / 2) * DistanceInBlackHoleFactor);

                            if (BHSphere.Intersects(MRSphere))
                            {
                                try
                                {

                                    //Get Rid of MiniRock (Use Asteroid to Destroy stuff as principle is the same!
                                    GameTest.ObjectToDestroy tempMiniRock = new GameTest.ObjectToDestroy(MiniRockList.IndexOf(MR));
                                    ObjectToDestroyCollection.Add(tempMiniRock);
                                    tempMiniRock = null;

                                }

                                catch
                                {
                                    //Nothing
                                }
                            }

                      
                        }


                    }
                
                    //Now Destroy all the Asteroids that we need to . I GET AN ERROR FOR SOME REASON


                    foreach (GameTest.ObjectToDestroy MiniRock in ObjectToDestroyCollection)
                    {
                        try
                        {

                            MiniRockList.RemoveAt(MiniRock.INDEX);
                            //System.Diagnostics.Debug.WriteLine("Removal Succesfull!" + AsteroidList.Count);
                        }
                        catch
                        {
                            //Do Nothing above to stop trying to delete somthing that is delted!
                        }

                    }


                    //Clear the list
                    ObjectToDestroyCollection.Clear();
                
            }
            catch
            {
                //Nothing
            }


            //Rotate the Ship
            //ShipRotation += (float)((Math.PI) * RotationSpeed * (float)(gameTime.ElapsedGameTime.TotalSeconds * Gamma));
            //Do not slow due to reletivity which is just **** anyway
            ShipRotation += (float)((Math.PI) * RotationSpeed * (float)(gameTime.ElapsedGameTime.TotalSeconds));
            // Key has just been pressed.
            //Check if too Low
            if (ShipRotation < 0.0f) ShipRotation += (float)(2 * Math.PI);
            if (ShipRotation > (2 * Math.PI)) ShipRotation -= (float)(2 * Math.PI);


            // Move the sprite by speed, scaled by elapsed time.
            //Movementbased of ship Speed vector
            ShipPositionVector += ShipVelocity * (float)gameTime.ElapsedGameTime.TotalSeconds;
            ShipPositionRectangle.X = (int)ShipPositionVector.X;
            ShipPositionRectangle.Y = (int)ShipPositionVector.Y;

            //Stretch Incorrect Way Version
            //Limits Maximum Stretch Factor
            //ShipStretchFactor = (xspeed * xspeed) + (yspeed * yspeed);
            //if (ShipStretchFactor > 2000000) ShipStretchFactor = 2000000;
            //Let's Try and Stetch the Ship As Fast as it goes
            //ShipPositionRectangle.Height = (int)(ShipDimension + (1 * (ShipStretchFactor / 50000)));
            //ShipPositionRectangle.Width = (int)(ShipDimension - (1 * (ShipStretchFactor / 50000)));

            //Relativitic Version
            //In This Version only shrinks along direction of travel
           if (DoRelativityStretch == true) ShipPositionRectangle.Height = (int)(ShipDimension * Gamma);


           

            // Wrap if needed
            if (ShipPositionVector.X > MaxX)
            {
                ShipPositionVector.X = -50 - (ShipPositionRectangle.Width / 2);
            }

            else if (ShipPositionVector.X < MinX)
            {
                ShipPositionVector.X = graphics.GraphicsDevice.Viewport.Width + (ShipPositionRectangle.Width / 2) + 50;
            }

            if (ShipPositionVector.Y > MaxY)
            {
                ShipPositionVector.Y = -50 - (ShipPositionRectangle.Height / 2);
            }

            else if (ShipPositionVector.Y < MinY)
            {
                ShipPositionVector.Y = graphics.GraphicsDevice.Viewport.Height + (ShipPositionRectangle.Height / 2) + 50;
            }

            //IF USING CONTROL ASSIST SLOW ROTATION SPEED
            if (((ControlAssist == true) && (IsTurnThrust == false))) RotationSpeed = RotationSpeed / TurnBrakeForce;

            foreach (GameTest.BlackHole B in BlackHoleList)
            {
                B.CalculateNewDiameterAndRectangle();
            }

        }








        private void CheckForCollisions(GameTime gameTime)
        {
            float RndXS;
            float RndYS;
            Random RND = new Random();

            float Angle;
            //Do collision stuff here
         
            //Assign Everyting a Stupid Boundary Sphere.

         

            //Bullets and Asteroids
            foreach (GameTest.Asteroid AST in AsteroidList)
            {
                if ((AST.Alive == true) || (AST.HitByAsteroid == true))
                {
                    
                    //Bounding Sphere and Other Stuff needed
                    BoundingSphere BAsteroid = new BoundingSphere(new Vector3(AST.XPosition, AST.YPosition, 0), ((AST.Diameter * BoundarySphereFactor) / 2));
                    //Calculate Relative Mass
                    float ASTMass = (float)(AST.Density * (4.0 / 3.0) * 3.141 * ((AST.Diameter / 2) * (AST.Diameter / 2) * (AST.Diameter / 2)));



                    //Just checkin ghealth in case have been ordered to explode!
                    if (AST.Health < 0)
                    {


                        AST.Alive = false;

                        AST.RotationSpeed = 0; //Stop Spinning = true
                        AST.JustHit = false;


                        //Add Fast Moving MiniRocks
                        //Add New MiniRock

                        //Only add rocks if hit by bullet

                        if (AST.HitByAsteroid == false)
                        {
                            NumberOfAsteroidsDestroyed += 1;

                            if (AST.HaveExploded == false)
                            {
                                AST.HaveExploded = true;

                                float RockSpeedScaler = 1.0f;


                                for (int i = 0; i < (int)(AST.Diameter * NumExpRocks); i++)
                                {


                                    Angle = (float)(.01 + (RND.NextDouble() * Math.PI * 2 * .95)); //.95 ot miss out of range ****

                                    //System.Diagnostics.Debug.WriteLine("Angle  " + Angle);
                                    RockSpeedScaler = (float)RND.NextDouble() + 1.0f;


                                    RndXS = (float)(AST.XSpeed + (AST.Diameter / RockSpeedScaler * ExpRockSpeedFactor * Math.Sin(Angle)));
                                    RndYS = (float)(AST.YSpeed - (AST.Diameter / RockSpeedScaler * ExpRockSpeedFactor * Math.Cos(Angle)));


                                    GameTest.MiniRock RockToAdd = new GameTest.MiniRock(AST.XPosition, AST.YPosition, RndXS, RndYS);
                                    MiniRockList.Add(RockToAdd);
                                    RockToAdd = null;


                                }
                            }
                        }
                        else
                        {
                            //if is currently hit by an asteroid change size
                            //Reduce Size of Asteroid
                            AST.Diameter = (int)((double)AST.Diameter / AsteroidBlackHoleFallSizeScaler);
                            AST.ASPositionWidth = AST.Diameter;
                            AST.ASPositionHeight = AST.Diameter;
                            AST.XSpeed = AST.XSpeed / AsteroidBalckHoleFallSpeedScaler;
                            AST.YSpeed = AST.YSpeed / AsteroidBalckHoleFallSpeedScaler;
                        }
                    }



                   



                    //Only if hit by asteroid is false
                    if (AST.HitByAsteroid == false)
                    {


                        //Now check for black hole collision
                        foreach (GameTest.BlackHole BH in BlackHoleList)
                        {
                            BoundingSphere BBH = new BoundingSphere(new Vector3(BH.XPosition, BH.YPosition, 0), ((BH.Diameter * BHBoundaryShereFactor) / 2));
                            BoundingSphere BBHSmall = new BoundingSphere(new Vector3(BH.XPosition, BH.YPosition, 0), ((BH.Diameter * BHBoundaryShereFactorCentre) / 2));

                            //Check for Collision
                            if (BAsteroid.Intersects(BBH))
                            {
                                //Have Collided
                                if (AST.Health >= 0) SBank.PlayCue("exphitast"); //Play Sound when asteroid hits BHole
                                AST.Health = -1; //Ensure destruction
                                AST.HitByAsteroid = true;

                                //Now to add the blackholes mass
                                BH.Mass += (BlackHoleMassAdditionScaleFactor)*(float)(AST.Density * (4.0 / 3.0) * 3.141 * ((AST.Diameter / 2) * (AST.Diameter / 2) * (AST.Diameter / 2)));


                                
                                //INital slow down not needed
                                //AST.XSpeed = (AST.XSpeed / AST.XSpeed)/10;
                               // AST.YSpeed = (AST.YSpeed / AST.YSpeed)/10;

                                //Now if near centre then remove all speed
                                if (BAsteroid.Intersects(BBHSmall))
                                {
                                    AST.HasHitCentre = true;
                                }

                                //Make Black Hole Update Mass and Size if been hit
                                BH.CalculateNewDiameterAndRectangle();
                              

                            }



                        }





                       
                        //Now check against Bullets
                        foreach (GameTest.Bullet BUL in BulletList)
                        {
                            BoundingSphere BBullet = new BoundingSphere(new Vector3(BUL.XPosition, BUL.YPosition, 0), ((BulletSize * BoundarySphereFactor) / 2));

                            //Check Bullet Interception
                            if (BAsteroid.Intersects(BBullet) && (BUL.Alive == true))
                            {

                                //System.Diagnostics.Debug.WriteLine("Asteroid Health - " + AST.Health);

                                if (AST.Health > 0.0f)
                                {
                                    AST.Health = AST.Health - BulletStrength; //Take Off Bullet
                                    AST.JustHit = true;
                                    AST.JustHitTimer = 0.0f;

                                    AST.Alive = true;
                                    BUL.Alive = false;
                                }
                                if (AST.Health <= 0.0f)
                                {
                                    NumberOfAsteroidsDestroyed += 1;
                                    
                                    //PLay Explosion Sound
                                    SBank.PlayCue("explosion");

                                    //System.Diagnostics.Debug.WriteLine("Asteroid Hit");
                                    BUL.Alive = true;
                                    AST.Alive = false;

                                    AST.RotationSpeed = 0; //Stop Spinning = true
                                    AST.JustHit = false;


                                    //Add Fast Moving MiniRocks
                                    //Add New MiniRock

                                    if (AST.HaveExploded == false)
                                    {
                                        AST.HaveExploded = true;

                                        float RockSpeedScaler = 1.0f;


                                        for (int i = 0; i < (int)(AST.Diameter * NumExpRocks); i++)
                                        {


                                            Angle = (float)(.01 + (RND.NextDouble() * Math.PI * 2 * .95)); //.95 ot miss out of range ****

                                            //System.Diagnostics.Debug.WriteLine("Angle  " + Angle);
                                            RockSpeedScaler = (float)RND.NextDouble() + 1.0f;


                                            RndXS = (float)(AST.XSpeed + (AST.Diameter / RockSpeedScaler * ExpRockSpeedFactor * Math.Sin(Angle)));
                                            RndYS = (float)(AST.YSpeed - (AST.Diameter / RockSpeedScaler * ExpRockSpeedFactor * Math.Cos(Angle)));


                                            GameTest.MiniRock RockToAdd = new GameTest.MiniRock(AST.XPosition, AST.YPosition, RndXS, RndYS);
                                            MiniRockList.Add(RockToAdd);
                                            RockToAdd = null;


                                        }
                                    }


                                }

                            }



                        }


                        //Now go through all other asteroids and do collisions
                        foreach (GameTest.Asteroid AST2 in AsteroidList)
                        {
                            if (AST != AST2) //Make sure not same object!
                            {


                                //Check collision
                                BoundingSphere BAsteroid2 = new BoundingSphere(new Vector3(AST2.XPosition, AST2.YPosition, 0), ((AST2.Diameter * BoundarySphereFactor) / 2));

                                if (BAsteroid2.Intersects(BAsteroid) && (AST.Alive == true)&&(AST2.Alive == true))
                                {

                                    //System.Diagnostics.Debug.WriteLine("Asteroid Inter collision!!");
                                    float AST2Mass = (float)(AST2.Density * (4.0 / 3.0) * 3.141 * ((AST2.Diameter / 2) * (AST2.Diameter / 2) * (AST2.Diameter / 2)));

                                    //System.Diagnostics.Debug.WriteLine("Masses : " + AST2Mass + " & " + ASTMass);
                                    //Now work out new movement vectors

                                    Vector2 UnitDistance = new Vector2(BAsteroid.Center.X - BAsteroid2.Center.X, BAsteroid.Center.Y - BAsteroid2.Center.Y);
                                    UnitDistance.Normalize(); //Mak it unit vector
                                    //System.Diagnostics.Debug.WriteLine("Unit Vector : " + UnitDistance.X + " & " + UnitDistance.Y);


                                    //Calculate length of component of the movement vectors along n
                                    Vector2 ASTVelocity = new Vector2(AST.XSpeed, AST.YSpeed);
                                    Vector2 AST2Velocity = new Vector2(AST2.XSpeed, AST2.YSpeed);

                                    float ASTComponent = Vector2.Dot(ASTVelocity, UnitDistance);
                                    float AST2Component = Vector2.Dot(AST2Velocity, UnitDistance);

                                    //System.Diagnostics.Debug.WriteLine("Components : " + ASTComponent + "," +AST2Component);

                                    // Using the optimized version,
                                    // optimizedP =  2(a1 - a2)
                                    //              -----------
                                    //                m1 + m2

                                    float optimizedP = (float)((2.0 * (ASTComponent - AST2Component)) / (ASTMass + AST2Mass));
                                    //System.Diagnostics.Debug.WriteLine("POptimized : " + optimizedP);

                                    Vector2 NewASTVelocity = ASTVelocity - (optimizedP * AST2Mass * UnitDistance);
                                    Vector2 NewAST2Velocity = AST2Velocity + (optimizedP * ASTMass * UnitDistance);
                                    //System.Diagnostics.Debug.WriteLine("New Velocities : (" + NewASTVelocity.X + "," + NewASTVelocity.Y + ") & (" + NewAST2Velocity.X + "," + NewAST2Velocity.Y + ")");

                                    AST.XSpeed = NewASTVelocity.X;
                                    AST.YSpeed = NewASTVelocity.Y;

                                    AST2.XSpeed = NewAST2Velocity.X;
                                    AST2.YSpeed = NewAST2Velocity.Y;

                                    //Lol why do i have two cords for these stupid asteroids!
                                    AST.VelocityVectorX = AST.XSpeed;
                                    AST.VelocityVectorY = AST.YSpeed;

                                    AST2.VelocityVectorX = AST2.XSpeed;
                                    AST2.VelocityVectorY = AST2.YSpeed;

                                    //Need to make sure the two asteroids are not touching now so seperate them
                                    float Distance = (AST.XPosition - AST2.XPosition) / UnitDistance.X;
                                    //Gives Number of Unit Vectors
                                    float NumberToCorrect = (((AST.Diameter / 2) + (AST2.Diameter / 2)) * BoundarySphereFactor) - Distance;
                                    //Correct Values
                                    AST.XPosition = AST.XPosition + (NumberToCorrect * UnitDistance.X);
                                    AST.YPosition = AST.YPosition + (NumberToCorrect * UnitDistance.Y);
                                    AST2.XPosition = AST2.XPosition - (NumberToCorrect * UnitDistance.X);
                                    AST2.YPosition = AST2.YPosition - (NumberToCorrect * UnitDistance.Y);



                                }


                            }

                        }
                    }
                }
            }

        }

        private void RemoveDeadObjects(GameTime gameTime)
        {
            //Remove them when truely dead, update code!

            ObjectToDestroyCollection.Clear();
            
            //Remove Asteroids
            foreach (GameTest.Asteroid A in AsteroidList)
            {
                if ((A.TrueDead == true))
                
                {
                    //Remove them

                    GameTest.ObjectToDestroy Asteroid = new GameTest.ObjectToDestroy(AsteroidList.IndexOf(A));
                    ObjectToDestroyCollection.Add(Asteroid);
                    Asteroid = null;
                }
            }
            
            
            foreach (GameTest.ObjectToDestroy Asteroid in ObjectToDestroyCollection)
            {
                try
                {

                    AsteroidList.RemoveAt(Asteroid.INDEX);
                    //System.Diagnostics.Debug.WriteLine("Removal Succesfull!" + AsteroidList.Count);
                }
                catch
                {
                    //Do Nothing
                }

            }
            
            
            //Clear the list
            ObjectToDestroyCollection.Clear();
            
            //Remove Bullets
            foreach (GameTest.Bullet A in BulletList)
            {
                if (A.Alive == false)
                {


                    GameTest.ObjectToDestroy tempBullet = new GameTest.ObjectToDestroy(BulletList.IndexOf(A));
                    ObjectToDestroyCollection.Add(tempBullet);
                    tempBullet = null;
                }
            }
            
            
            foreach (GameTest.ObjectToDestroy bullet in ObjectToDestroyCollection)
            {
                try
                {

                    BulletList.RemoveAt(bullet.INDEX);
                    //System.Diagnostics.Debug.WriteLine("Removal Succesfull!" + AsteroidList.Count);
                }
                catch
                {
                    //Do Nothing
                }

            }

           


            

            //Clear the list
            ObjectToDestroyCollection.Clear();


        }


    }



 
}

