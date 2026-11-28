using Unity.Netcode.Components;

/// <summary>
/// for NetworkTransform
/// </summary>
public class ClientNetworkTransform : NetworkTransform
{

    /// <summary>
    /// for separated movement contol (clients and host)
    /// </summary>
    /// <returns></returns>
    protected override bool OnIsServerAuthoritative()
    {
        return false; // set authoritate in current client 
    }
}
