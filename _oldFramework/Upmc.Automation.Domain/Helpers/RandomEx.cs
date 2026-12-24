namespace Upmc.Automation.Domain.Helpers;

/// <summary>
/// random extensions
/// </summary>
public class RandomEx : Random
{
    private uint _boolBits;

    /// <summary>
    /// random extensions
    /// </summary>
    public RandomEx() { }
    /// <summary>
    /// random extensions
    /// </summary>
    /// <param name="seed"></param>
    public RandomEx(int seed) : base(seed) { }

    /// <summary>
    /// next boolean value
    /// </summary>
    /// <returns></returns>
    public bool NextBoolean()
    {
        _boolBits >>= 1;

        if (_boolBits <= 1)
        {
            _boolBits = (uint)~Next();
        }

        return (_boolBits & 1).Equals(0);
    }
}