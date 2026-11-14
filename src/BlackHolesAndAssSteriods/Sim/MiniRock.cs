namespace GameTest;

/// <summary>
/// Port of legacy/MiniRock.cs without the XNA Color: small non-interacting rocks with
/// increased gravity that pile into the black holes.
/// </summary>
public class MiniRock
{
    float xposition;
    float yposition;

    float xspeed;
    float yspeed;

    bool alive = true;

    public MiniRock(float XPOS, float YPOS, float XS, float YS)
    {
        xposition = XPOS;
        yposition = YPOS;

        xspeed = XS;
        yspeed = YS;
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
