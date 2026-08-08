using System.Net;
using SingleKui.Network.IP;

namespace test2
{
    class Program
    {
        /*
         * 从 http://as.chacuo.net/company 下载所有中国网络公司所有iP地址段，放在 data/asn 文件夹。
         * 下载 http://ftp.apnic.net/apnic/stats/apnic/delegated-apnic-latest，放在 data/delegated-apnic-latest/delegated-apnic-latest.txt 文件。
         * 从以上文件提取的IPv4原始信息，放在 data/ipv4.txt
         * 从以上文件提取的IPv6原始信息，放在 data/ipv6.txt
         * 合并IPv4地址块，按照 ip/subnet 格式，结果放在 data/whitelist_ipv4.txt 文件
         * 合并IPv6地址块，按照 ip/subnet 格式，结果放在 data/whitelist_ipv6.txt 文件
         * 每次运行前需清除旧结果文件
         */
        static void Main(string[] args)
        {
            string asn_dir = @"data/asn";
            string fileInput = @"data/delegated-apnic-latest.txt";
            string fileOutput1 = @"data/ipv4.txt";
            string fileOutput2 = @"data/whitelist_ipv4.txt";
            string fileOutput3 = @"data/ipv6.txt";
            string fileOutput4 = @"data/whitelist_ipv6.txt";
            string fileOutputHKIpv4 = @"data/hkwhitelist_ipv4.txt";
            string fileOutputHKIpv6 = @"data/hkwhitelist_ipv6.txt";
            IPAddressPool iPAddressPool = IPAddressPool.Empty;
            if (File.Exists(fileOutput1) || File.Exists(fileOutput2))
            {
                Console.WriteLine($"{fileOutput1} 或 {fileOutput2}     exists!!!!");
                Console.ReadKey();
                return;
            }
            string[] asn_files = Directory.GetFiles(asn_dir);
            foreach (string asn_file in asn_files) Console.WriteLine(asn_file);
            var asn_ipv4s = from asn_file in asn_files
                            from line in File.ReadAllLines(asn_file)
                            let fields = line.Split(' ', '\t')
                            select new { startIpv4Str = fields[0], endIpv4Str = fields[1], startIpv4 = IPAddress.Parse(fields[0]), endIpv4 = IPAddress.Parse(fields[1]) };
            StreamWriter streamWriter1 = File.CreateText(fileOutput1);
            foreach (var asn_ipv4 in asn_ipv4s)
            {
                iPAddressPool.TryAdd(asn_ipv4.startIpv4, asn_ipv4.endIpv4);
                string str = string.Format("{0}----{1}", asn_ipv4.startIpv4Str, asn_ipv4.endIpv4Str);
                streamWriter1.WriteLine(str);
            }
            // @"../../../data/delegated-apnic-latest.txt" ;
            var add_ipv4s = from line in File.ReadAllLines(fileInput)
                            where line.Contains("|CN|ipv4|", StringComparison.OrdinalIgnoreCase)
                            let fields = line.Split('|')
                            select new { ipStr = fields[3], ipNumStr = fields[4], ip = IPAddress.Parse(fields[3]), ipNum = uint.Parse(fields[4]) };
            foreach (var add_ipv4 in add_ipv4s)
            {
                if (IPAddressPool.TryToIPv4Block(add_ipv4.ip, add_ipv4.ipNum, out IPBlock<UInt32> ipv4Block)) iPAddressPool.Add(ipv4Block);
                string str = string.Format("{0}\t{1}", add_ipv4.ipStr, add_ipv4.ipNumStr);
                streamWriter1.WriteLine(str);
            }
            streamWriter1.Close();
            StreamWriter streamWriter2 = File.CreateText(fileOutput2);
            foreach (IPNetwork iPNetwork in iPAddressPool.GetIPv4Networks())
            {
                streamWriter2.WriteLine(iPNetwork.ToString());
            }
            streamWriter2.Close();
            #region HK IPv4
            add_ipv4s = from line in File.ReadAllLines(fileInput)
                            where line.Contains("|HK|ipv4|", StringComparison.OrdinalIgnoreCase)
                            let fields = line.Split('|')
                            select new { ipStr = fields[3], ipNumStr = fields[4], ip = IPAddress.Parse(fields[3]), ipNum = uint.Parse(fields[4]) };
            foreach (var add_ipv4 in add_ipv4s)
            {
                if (IPAddressPool.TryToIPv4Block(add_ipv4.ip, add_ipv4.ipNum, out IPBlock<UInt32> ipv4Block)) iPAddressPool.Remove(ipv4Block);
            }
            streamWriter2 = File.CreateText(fileOutputHKIpv4);
            foreach (IPNetwork iPNetwork in iPAddressPool.GetIPv4Networks())
            {
                streamWriter2.WriteLine(iPNetwork.ToString());
            }
            streamWriter2.Close();
            #endregion
            // IPv6
            var add_ipv6s = from line in File.ReadAllLines(fileInput)
                            where line.Contains("|CN|ipv6|", StringComparison.OrdinalIgnoreCase)
                            let fields = line.Split('|')
                            select new { ipStr = fields[3], ipPreStr = fields[4], iPNetwork = new IPNetwork(IPAddress.Parse(fields[3]), int.Parse(fields[4])) };
            StreamWriter streamWriter3 = File.CreateText(fileOutput3);
            foreach (var add_ipv6 in add_ipv6s)
            {
                iPAddressPool.TryAdd(add_ipv6.iPNetwork);
                string str = string.Format("{0}/{1}", add_ipv6.ipStr, add_ipv6.ipPreStr);
                streamWriter3.WriteLine(str);
            }
            streamWriter3.Close();
            StreamWriter streamWriter4 = File.CreateText(fileOutput4);
            foreach (IPNetwork iPNetwork in iPAddressPool.GetIPv6Networks())
            {
                streamWriter4.WriteLine(iPNetwork.ToString());
            }
            streamWriter4.Close();
            #region HK IPv6
            add_ipv6s = from line in File.ReadAllLines(fileInput)
                            where line.Contains("|HK|ipv6|", StringComparison.OrdinalIgnoreCase)
                            let fields = line.Split('|')
                            select new { ipStr = fields[3], ipPreStr = fields[4], iPNetwork = new IPNetwork(IPAddress.Parse(fields[3]), int.Parse(fields[4])) };
            foreach (var add_ipv6 in add_ipv6s)
            {
                iPAddressPool.TryRemove(add_ipv6.iPNetwork);
            }
            streamWriter4 = File.CreateText(fileOutputHKIpv6);
            foreach (IPNetwork iPNetwork in iPAddressPool.GetIPv6Networks())
            {
                streamWriter4.WriteLine(iPNetwork.ToString());
            }
            streamWriter4.Close();
            #endregion
        }
    }
}
