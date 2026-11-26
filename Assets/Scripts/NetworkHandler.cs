using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NetworkHandler
{
    public class TcpManager : SharpSingleton<TcpManager>
    {
    }

    public class UdpManager : SharpSingleton<UdpManager>
    {
    }

    public class FtpManager : SharpSingleton<FtpManager>
    {
    }

    public class HttpManager : SharpSingleton<HttpManager>
    {
    }
}

namespace NetworkData
{
    public class TcpClient
    {
        
    }

    public class TcpServer
    {
        
    }
    
    public class UdpClient
    {
        
    }
}