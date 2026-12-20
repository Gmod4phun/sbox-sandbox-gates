public enum IrisType
{
    Standard,
    Atlantis,
    // Goauld
}

public enum RingState
{
	STOPPED,
	STARTING,
	FULLSPEED,
	STOPPING
}

public enum DialType
{
	SLOW,
	FAST,
	INSTANT,
	NOX,
	DHD,
	MANUAL
}

public enum GateState
{
	IDLE,
	ACTIVE,
	DIALING,
	OPENING,
	OPEN,
	CLOSING
}

public enum GlyphType
{
	MILKYWAY,
	PEGASUS,
	UNIVERSE
}

public enum TimedTaskCategory
{
	GENERIC,
	DIALING,
	SYMBOL_ROLL_PEGASUS_DHD,
	SET_BUSY
}

public class DhdData
{
    public DhdData(string buttonMaterialGroup, string pressSnd, string dialSnd)
    {
        ButtonMaterialGroup = buttonMaterialGroup;
        ButtonPressSound = pressSnd;
        DialPressSound = dialSnd;
    }

    public string ButtonMaterialGroup { get; set;}
    public string ButtonPressSound { get; set;}
    public string DialPressSound { get; set;}
}