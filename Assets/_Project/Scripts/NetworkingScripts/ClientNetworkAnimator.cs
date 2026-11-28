using Unity.Netcode.Components;

/// <summary>
/// for NetworkAnimator
/// </summary>
public class ClientNetworkAnimator : NetworkAnimator
{
    /// <summary>
    /// for separated animation contol (clients and host)
    /// </summary>
    /// <returns></returns>
    protected override bool OnIsServerAuthoritative()
    {
        return false; // set authoritate in current client 
    }
}
