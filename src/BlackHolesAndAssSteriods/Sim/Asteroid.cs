namespace GameTest;

/// <summary>
/// Port of legacy/Asteroid.cs without the XNA Color and Rectangle fields. Keeps the
/// collision and explosion state the simulation reads: Health, HitByAsteroid, HasHitCentre,
/// JustHit / JustHitTimer (red flash), HaveExploded (debris spawned once) and
/// Frame / FrameCount / HaveExtraFrame (explosion animation).
/// </summary>
public class Asteroid
{
    //Variables
    int type = 0;

    float xposition;
    float yposition;
    int diameter;
    float rotationSpeed = 0.0f;
    float angle = 0.0f;
    float density = 0.0f;

    // Speed: the original keeps both a Vector2 and xspeed/yspeed; gravity writes the speeds
    // and copies them into the vector, UpdatePositions moves by the vector.
    float velocityX;
    float velocityY;
    float xspeed;
    float yspeed;

    float ASteroidHealthScaler = 2.0f;

    bool alive = true;
    bool truedead = false;

    bool hitbyasteroid = false;
    bool hashitcentre = false;

    float health = 0;

    // Asteroid.cs:41-46.
    bool justhit = false;
    float justhittimer = 0.0f;
    bool haveexploded = false;
    int haveextraframe = 0;

    int frame = 0;
    float framecount = 0;

    public Asteroid(float XPOS, float YPOS, float XS, float YS, int Rdiameter, float RSpeed, int TYPE)
    {
        xposition = XPOS;
        yposition = YPOS;

        type = TYPE;

        framecount = 1;

        xspeed = XS;
        yspeed = YS;

        velocityX = xspeed;
        velocityY = yspeed;

        // Integer Rdiameter / 2 as in Asteroid.cs:82.
        health = (Rdiameter / 2) * ASteroidHealthScaler * (type);

        if (type == 1) density = 1.0f;
        if (type == 2) density = 2.0f;
        if (type == 3) density = 1.0f;

        rotationSpeed = RSpeed;

        diameter = Rdiameter;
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

    public int Diameter
    {
        get { return diameter; }
        set { diameter = value; }
    }

    public float RotationSpeed
    {
        get { return rotationSpeed; }
        set { rotationSpeed = value; }
    }

    public float Density
    {
        get { return density; }
        set { density = value; }
    }

    public float RotationAngle
    {
        get { return angle; }
        set { angle = value; }
    }

    public float VelocityVectorX
    {
        get { return velocityX; }
        set { velocityX = value; }
    }

    public float VelocityVectorY
    {
        get { return velocityY; }
        set { velocityY = value; }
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

    public float FrameCount
    {
        get { return framecount; }
        set { framecount = value; }
    }

    public float Health
    {
        get { return health; }
        set { health = value; }
    }

    public int Frame
    {
        get { return frame; }
        set { frame = value; }
    }

    public int Type
    {
        get { return type; }
        set { type = value; }
    }

    public bool JustHit
    {
        get { return justhit; }
        set { justhit = value; }
    }

    public float JustHitTimer
    {
        get { return justhittimer; }
        set { justhittimer = value; }
    }

    public bool HaveExploded
    {
        get { return haveexploded; }
        set { haveexploded = value; }
    }

    public int HaveExtraFrame
    {
        get { return haveextraframe; }
        set { haveextraframe = value; }
    }
}
