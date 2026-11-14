namespace GameTest;

/// <summary>
/// Port of legacy/BlackHole.cs without the XNA Rectangle and Color fields. Holes never move.
/// </summary>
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

    bool alive = true;

    // A float, as in legacy/BlackHole.cs:28; the mass formula promotes it to double.
    float BlackHoleMassDensity = 0.003f;

    /// <summary>
    /// The original built its own unseeded generator for the start frame (BlackHole.cs:59);
    /// the port takes the game's single seeded Random instead.
    /// </summary>
    public BlackHole(float XPOS, float YPOS, int RDiameter, float RSpeed, Random random)
    {
        xposition = XPOS;
        yposition = YPOS;

        rotationSpeed = RSpeed;

        diameter = RDiameter;

        // Integer RDiameter / 2 kept on purpose (BlackHole.cs:50): D=75 uses 37.
        mass = (float)(BlackHoleMassDensity * (4.0 / 3.0) * System.Math.PI * (RDiameter / 2) * (RDiameter / 2) * (RDiameter / 2));

        // Convert.ToInt32 rounds half to even, so 0..11 (BlackHole.cs:60).
        frame = Convert.ToInt32(11 * random.NextDouble());
    }

    /// <summary>
    /// BlackHole.cs:65. Truncating cast kept: the D=75 start hole recomputes to 73.9999991, so 73.
    /// </summary>
    public void CalculateNewDiameterAndRectangle()
    {
        diameter = (int)(2.0 * System.Math.Pow((((double)mass * 3.0) / (4.0 * Math.PI * BlackHoleMassDensity)), (1.0 / 3.0)));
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

    public float Mass
    {
        get { return mass; }
        set { mass = value; }
    }

    public int Diameter
    {
        get { return diameter; }
        set { diameter = value; }
    }

    public int FrameCount
    {
        get { return framecount; }
        set { framecount = value; }
    }

    public int Frame
    {
        get { return frame; }
        set { frame = value; }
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

    public bool Alive
    {
        get { return alive; }
        set { alive = value; }
    }
}
