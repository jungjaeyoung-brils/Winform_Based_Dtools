using System;
using System.Collections.Generic;
using System.Text;

namespace Communication.Core
{
    public enum CommunicationState
    {
        Disconnected,
        Connecting,
        ClientConnected,
        Listening,
        ServerConnected
    }
}
