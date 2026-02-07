using SingleKui.Network.IP;
using System.Net;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Test1();
            Test2();
        }
        static void Test2()
        {
            IPAddressPool iPAddressPool = IPAddressPool.Empty;
            IPNetwork iPNetwork = IPNetwork.Parse("FEC0:172:16:0::0/64");
            iPAddressPool.TryAdd(iPNetwork);
            iPAddressPool.TryAdd("FEC0:172:16:1::0/64");
            iPAddressPool.TryAdd("FEC0:172:16:2::0","FEC0:172:16:4::255");
            iPAddressPool.TryRemove("FEC0:172:16:2::0/65");
            foreach (IPNetwork iPNetwor2 in iPAddressPool.GetIPv6Networks())
            {
                Console.WriteLine($"{iPNetwor2.ToString()}");
            }
            //if(IPAddressPool.TryToIPv6Block("FEC0:172:16:4::256", 0xFFFF0000 , out IPBlock<UInt128> block))
            //if(IPAddressPool.TryToIPv6Block("FEC0:172:16:4::256", 1 , out IPBlock<UInt128> block))
            if(IPAddressPool.TryToIPv6Block("FEC0:172:16:4::256", UInt128.MaxValue , out IPBlock<UInt128> block))
            {
                iPAddressPool.Add(block);
            } 
            foreach(IPBlock<UInt128> iPBlock in iPAddressPool.GetIPv6Blocks())
            {
                Console.WriteLine($"{iPBlock.MinIPAddress}\t{iPBlock.MaxIPAddress}");
            }
            bool result = iPAddressPool.Contains("FEC0:172:16:2::129");
            Console.WriteLine($"{result}");
            result = iPAddressPool.Contains("FEC0:172:16:2::119");
            Console.WriteLine($"{result}");
            result = IPAddressPool.All.Contains("::/0");
            Console.WriteLine($"{result}");
            result = IPAddressPool.All.Contains(IPAddress.Parse("FFFF:FFFF:FFFF:FFFF:FFFF:FFFF:FFFF:FFFf"));
            if(IPAddressPool.TryToIPv6Block(IPAddress.Parse("FFFF:FFFF:FFFF:FFFF:FFFF:FFFF:FFFF:FFFF") , out IPBlock<UInt128> block1))
            {
                Console.WriteLine($"{block1.MinIPAddress}\t{block1.MaxIPAddress}");
            }
            foreach(IPBlock<UInt128> iPBlock in IPAddressPool.All.GetIPv6Blocks())
            {
                Console.WriteLine($"{iPBlock.MinIPAddress}\t{iPBlock.MaxIPAddress}");
            }
            Console.WriteLine($"{result}");
        }
        static void Test1()
        {
            IPAddressPool iPAddressPool = IPAddressPool.Empty;
            IPNetwork iPNetwork = IPNetwork.Parse("172.16.0.0/24");
            iPAddressPool.TryAdd(iPNetwork);
            iPAddressPool.TryAdd("172.16.1.0/24");
            iPAddressPool.TryAdd("172.16.2.0","172.16.4.255");
            iPAddressPool.TryRemove("172.16.2.0/25");
            foreach (IPNetwork iPNetwor2 in iPAddressPool.GetIPv4Networks())
            {
                Console.WriteLine($"{iPNetwor2.ToString()}");
            }
            //if(IPAddressPool.TryToIPv4Block("172.16.4.255", UInt32.MaxValue , out IPBlock<UInt32> block))
            //if(IPAddressPool.TryToIPv4Block("172.16.4.255", 2 , out IPBlock<UInt32> block))
            if(IPAddressPool.TryToIPv4Block("172.16.4.255", 256 , out IPBlock<UInt32> block))
            {
                iPAddressPool.Add(block);
            } 
            foreach(IPBlock<UInt32> iPBlock in iPAddressPool.GetIPv4Blocks())
            {
                Console.WriteLine($"{iPBlock.MinIPAddress}\t{iPBlock.MaxIPAddress}");
            }
            bool result = iPAddressPool.Contains("172.16.2.129");
            Console.WriteLine($"{result}");
            result = iPAddressPool.Contains("172.16.2.119");
            Console.WriteLine($"{result}");
            result = IPAddressPool.All.Contains("0.0.0.0");
            Console.WriteLine($"{result}");
            result = IPAddressPool.All.Contains("255.255.255.255");
            Console.WriteLine($"{result}");
        }
    }
}
