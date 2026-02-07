using System.Net;
using System.Net.Sockets;

namespace SingleKui.Network.IP
{
    public class IPAddressPool
    {
        /// <summary>
        /// 按顺序保存ipv4地址块
        /// </summary>
        private readonly List<IPBlock<UInt32>> _ipv4SortedList = [];
        /// <summary>
        /// 按顺序保存ipv6地址块
        /// </summary>
        private readonly List<IPBlock<UInt128>> _ipv6SortedList = [];
        public IPAddressPool()
        {
            _ipv4SortedList = [];
            _ipv6SortedList = [];
        }
        /// <summary>
        /// 初始为空的地址池·
        /// </summary>
        public static IPAddressPool Empty => new();
        /// <summary>
        /// 初始包含所有ipv4、ipv6的地址池
        /// </summary>
        public static IPAddressPool All => IPAddressPool.Empty.Add(IPv4All).Add(IPv6All);
        /// <summary>
        /// 添加一个ipv4地址块到地址池
        /// </summary>
        /// <param name="block">要添加的地址块</param>
        /// <returns>地址池</returns>
        public IPAddressPool Add(IPBlock<UInt32> block)
        {
            int index ;
            do{
                index = this._ipv4SortedList.BinarySearch(block, IPBlock<UInt32>.OverlapAndAdjacencyComparer);
                if (index >= 0 && this._ipv4SortedList[index].TryCombine(block, out IPBlock<UInt32> result))
                {
                    block = result;
                    this._ipv4SortedList.RemoveAt(index);
                }
            } while (index >= 0) ;
            this._ipv4SortedList.Insert(~index, block);
            return this;
        }
        /// <summary>
        /// 添加一个ipv6地址块到地址池
        /// </summary>
        /// <param name="block">要添加的地址块</param>
        /// <returns>地址池</returns>
        public IPAddressPool Add(IPBlock<UInt128> block)
        {
            int index ;
            do
            {
                index = this._ipv6SortedList.BinarySearch(block, IPBlock<UInt128>.OverlapAndAdjacencyComparer);
                if (index >= 0 && this._ipv6SortedList[index].TryCombine(block, out IPBlock<UInt128> result))
                {
                    block = result;
                    this._ipv6SortedList.RemoveAt(index);
                }
            } while (index >= 0);
            this._ipv6SortedList.Insert(~index, block);
            return this;
        }
        /// <summary>
        /// 添加一个IP地址
        /// </summary>
        /// <param name="iPAddress"></param>
        /// <returns>是否成功添加</returns>
        public bool TryAdd(IPAddress iPAddress)
        {
            if (TryToIPv4Block(iPAddress, out IPBlock<UInt32> ipv4Block)) this.Add(ipv4Block);
            else if (TryToIPv6Block(iPAddress, out IPBlock<UInt128> ipv6Block)) this.Add(ipv6Block);
            else return false;
            return true;
        }
        /// <summary>
        /// 添加一个IP子网
        /// </summary>
        /// <param name="iPNetwork"></param>
        /// <returns>是否成功添加</returns>
        public bool TryAdd(in IPNetwork iPNetwork)
        {
            if (TryToIPv4Block(iPNetwork, out IPBlock<UInt32> ipv4Block)) this.Add(ipv4Block);
            else if (TryToIPv6Block(iPNetwork, out IPBlock<UInt128> ipv6Block)) this.Add(ipv6Block);
            else return false;
            return true;
        }
        /// <summary><code>
        /// 添加字符串表示的一个CIDR子网或IP地址
        /// IP地址：   192.168.234.41  FEC0:192:168:23::41
        /// IP子网：   192.168.23.0/24 FEC0:192:168:23::/64
        /// </code></summary>
        /// <param name="ipAddrOrNetwork"></param>
        /// <returns>是否成功添加</returns>
        public bool TryAdd(String? ipAddrOrNetwork)
        {
            if (TryToIPv4Block(ipAddrOrNetwork, out IPBlock<UInt32> ipv4Block)) this.Add(ipv4Block);
            else if (TryToIPv6Block(ipAddrOrNetwork, out IPBlock<UInt128> ipv6Block)) this.Add(ipv6Block);
            else return false;
            return true;
        }
        /// <summary><code>
        /// 添加UTF-8字符数组表示的一个CIDR子网或IP地址
        /// IP地址：   192.168.234.41  FEC0:192:168:23::41
        /// IP子网：   192.168.23.0/24 FEC0:192:168:23::/64
        /// </code></summary>
        /// <param name="ipAddrOrNetwork"></param>
        /// <returns>是否成功添加</returns>
        public bool TryAdd(ReadOnlySpan<Byte> ipAddrOrNetwork)
        {
            if (TryToIPv4Block(ipAddrOrNetwork, out IPBlock<UInt32> ipv4Block)) this.Add(ipv4Block);
            else if (TryToIPv6Block(ipAddrOrNetwork, out IPBlock<UInt128> ipv6Block)) this.Add(ipv6Block);
            else return false;
            return true;
        }
        /// <summary><code>
        /// 添加字符数组表示的一个CIDR子网或IP地址
        /// IP地址：   192.168.234.41  FEC0:192:168:23::41
        /// IP子网：   192.168.23.0/24 FEC0:192:168:23::/64
        /// </code></summary>
        /// <param name="ipAddrOrNetwork"></param>
        /// <returns>是否成功添加</returns>
        public bool TryAdd(ReadOnlySpan<Char> ipAddrOrNetwork)
        {
            if (TryToIPv4Block(ipAddrOrNetwork, out IPBlock<UInt32> ipv4Block)) this.Add(ipv4Block);
            else if (TryToIPv6Block(ipAddrOrNetwork, out IPBlock<UInt128> ipv6Block)) this.Add(ipv6Block);
            else return false;
            return true;
        }
        /// <summary>
        /// 添加一个IP地址区间[min , max]
        /// </summary>
        /// <param name="min">最小IP</param>
        /// <param name="max">最大IP</param>
        /// <returns>是否成功添加</returns>
        public bool TryAdd(IPAddress min, IPAddress max)
        {
            if (TryToIPv4Block(min , max, out IPBlock<UInt32> ipv4Block)) this.Add(ipv4Block);
            else if (TryToIPv6Block(min , max , out IPBlock<UInt128> ipv6Block)) this.Add(ipv6Block);
            else return false;
            return true;
        }
        /// <summary><code>
        /// 添加一个IP地址区间[min , max]
        /// 用字符串表示两个IPv4地址，地址块区间为[min , max]
        /// </code></summary>
        /// <param name="min">最小IP</param>
        /// <param name="max">最大IP</param>
        /// <returns>是否成功添加</returns>
        public bool TryAdd(String? min, String? max)
        {
            if (TryToIPv4Block(min , max, out IPBlock<UInt32> ipv4Block)) this.Add(ipv4Block);
            else if (TryToIPv6Block(min , max , out IPBlock<UInt128> ipv6Block)) this.Add(ipv6Block);
            else return false;
            return true;
        }
        /// <summary><code>
        /// 添加一个IP地址区间[min , max]
        /// 用UTF-8字符数组表示两个IPv4地址，地址块区间为[min , max]
        /// </code></summary>
        /// <param name="min">最小IP</param>
        /// <param name="max">最大IP</param>
        /// <returns>是否成功添加</returns>
        public bool TryAdd(ReadOnlySpan<Byte> min, ReadOnlySpan<Byte> max)
        {
            if (TryToIPv4Block(min , max, out IPBlock<UInt32> ipv4Block)) this.Add(ipv4Block);
            else if (TryToIPv6Block(min , max , out IPBlock<UInt128> ipv6Block)) this.Add(ipv6Block);
            else return false;
            return true;
        }
        /// <summary><code>
        /// 添加一个IP地址区间[min , max]
        /// 用字符数组表示两个IPv4地址，地址块区间为[min , max]
        /// </code></summary>
        /// <param name="min">最小IP</param>
        /// <param name="max">最大IP</param>
        /// <returns>是否成功添加</returns>
        public bool TryAdd(ReadOnlySpan<Char> min, ReadOnlySpan<Char> max)
        {
            if (TryToIPv4Block(min , max, out IPBlock<UInt32> ipv4Block)) this.Add(ipv4Block);
            else if (TryToIPv6Block(min , max , out IPBlock<UInt128> ipv6Block)) this.Add(ipv6Block);
            else return false;
            return true;
        }
        /// <summary>
        /// 地址池是否包含一个地址块的所有地址
        /// </summary>
        /// <param name="iPBlock">地址块</param>
        /// <returns>是否包含</returns>
        public bool Contains(in IPBlock<UInt32> iPBlock) => 0 <= this._ipv4SortedList.BinarySearch( iPBlock, IPBlock<UInt32>.ContainComparer);
        /// <summary>
        /// 地址池是否包含一个地址块的所有地址
        /// </summary>
        /// <param name="iPBlock">地址块</param>
        /// <returns>是否包含</returns>
        public bool Contains(in IPBlock<UInt128> iPBlock) => 0 <= this._ipv6SortedList.BinarySearch(iPBlock, IPBlock<UInt128>.ContainComparer);
        /// <summary>
        /// 是否包括某个IP地址
        /// </summary>
        /// <param name="iPAddress"></param>
        /// <returns>是否包含</returns>
        public bool Contains(IPAddress iPAddress)
        {
            if (TryToIPv4Block(iPAddress, out IPBlock<UInt32> ipv4Block)) return this.Contains(ipv4Block);
            else if (TryToIPv6Block(iPAddress, out IPBlock<UInt128> ipv6Block)) return this.Contains(ipv6Block);
            else return false;
        }
        /// <summary>
        /// 是否包括某个IP子网所有地址
        /// </summary>
        /// <param name="iPAddress"></param>
        /// <returns>是否包含</returns>
        public bool Contains(in IPNetwork iPNetwork)
        {
            if (TryToIPv4Block(iPNetwork, out IPBlock<UInt32> ipv4Block)) return this.Contains(ipv4Block);
            else if (TryToIPv6Block(iPNetwork, out IPBlock<UInt128> ipv6Block)) return this.Contains(ipv6Block);
            else return false;
        }
        /// <summary><code>
        /// 是否包括某个IP地址或子网所有地址
        /// 用字符串表示一个CIDR子网或IP地址
        /// IP地址：   192.168.234.41
        /// IP子网：   192.168.23.0/24
        /// </code></summary>
        /// <param name="iPAddress"></param>
        /// <returns>是否包含</returns>
        public bool Contains(String? ipAddrOrNetwork)
        {
            if (TryToIPv4Block(ipAddrOrNetwork, out IPBlock<UInt32> ipv4Block)) return this.Contains(ipv4Block);
            else if (TryToIPv6Block(ipAddrOrNetwork, out IPBlock<UInt128> ipv6Block)) return this.Contains(ipv6Block);
            else return false;
        }
        /// <summary><code>
        /// 是否包括某个IP地址或子网所有地址
        /// 用UTF-8字符数组表示一个CIDR子网或IP地址
        /// IP地址：   192.168.234.41
        /// IP子网：   192.168.23.0/24
        /// </code></summary>
        /// <param name="iPAddress"></param>
        /// <returns>是否包含</returns>
        public bool Contains(ReadOnlySpan<Byte> ipAddrOrNetwork)
        {
            if (TryToIPv4Block(ipAddrOrNetwork, out IPBlock<UInt32> ipv4Block)) return this.Contains(ipv4Block);
            else if (TryToIPv6Block(ipAddrOrNetwork, out IPBlock<UInt128> ipv6Block)) return this.Contains(ipv6Block);
            else return false;
        }
        /// <summary><code>
        /// 是否包括某个IP地址或子网所有地址
        /// 用字符数组表示一个CIDR子网或IP地址
        /// IP地址：   192.168.234.41
        /// IP子网：   192.168.23.0/24
        /// </code></summary>
        /// <param name="iPAddress"></param>
        /// <returns>是否包含</returns>
        public bool Contains(ReadOnlySpan<Char> ipAddrOrNetwork)
        {
            if (TryToIPv4Block(ipAddrOrNetwork, out IPBlock<UInt32> ipv4Block)) return this.Contains(ipv4Block);
            else if (TryToIPv6Block(ipAddrOrNetwork, out IPBlock<UInt128> ipv6Block)) return this.Contains(ipv6Block);
            else return false;
        }
        /// <summary>
        /// 清空地址池
        /// </summary>
        public void Clear()
        {
            this._ipv4SortedList.Clear();
            this._ipv6SortedList.Clear();
        }
        /// <summary>
        /// 将地址块包含的所有地址从地址池中去掉。
        /// </summary>
        /// <param name="iPBlock">地址块</param>
        /// <returns>地址池</returns>
        public IPAddressPool Remove(IPBlock<UInt32> iPBlock)
        {
            int index;
            do{
                index = this._ipv4SortedList.BinarySearch(iPBlock , IPBlock<UInt32>.OverlapComparer);
                if (index >= 0)
                {
                    switch(this._ipv4SortedList[index].Remove(iPBlock, out IPBlock<UInt32>[] newIPBlocks))
                    {
                        //  ----    ---    -----
                        //        =======
                        //    ===============
                        // 集合中某个地址块被完全包含，则从集合中去掉该地址块
                        // 继续循环，处理集合中其它地址块重叠
                        case 3:
                            this._ipv4SortedList.RemoveAt(index);
                            break;
                        //  ----  ----- -----
                        //          ==
                        // 集合中某个地址块完全包含要移除的地址块，产生两个新地址块，添加到集合中
                        case 2:
                            this._ipv4SortedList.RemoveAt(index);
                            // 先插大IPBlock，再插小IPBlock，大的往后移动一位
                            this._ipv4SortedList.Insert(index, newIPBlocks[1]);
                            this._ipv4SortedList.Insert(index, newIPBlocks[0]);
                            // 不必对其它IPBlock分析，跳出while
                            return this;
                        //  ----  -----   -----
                        //          ====
                        //          ========
                        // 集合中某个地址块部分重叠要移除的地址块，截断集合中一个地址块
                        // 继续循环，处理集合中其它地址块重叠
                        case 1:
                            this._ipv4SortedList.RemoveAt(index);
                            this._ipv4SortedList.Insert(index, newIPBlocks[0]);
                            break;
                        default:return this;
                    }
                }
            } while (index >= 0) ;
            return this;
        }
        /// <summary>
        /// 将地址块包含的所有地址从地址池中去掉。
        /// </summary>
        /// <param name="iPBlock">地址块</param>
        /// <returns>地址池</returns>
        public IPAddressPool Remove(IPBlock<UInt128> iPBlock)
        {
            int index;
            do{
                index = this._ipv6SortedList.BinarySearch(iPBlock , IPBlock<UInt128>.OverlapComparer);
                if (index >= 0)
                {
                    switch(this._ipv6SortedList[index].Remove(iPBlock, out IPBlock<UInt128>[] newIPBlocks))
                    {
                        //  ----    ---    -----
                        //        =======
                        //    ===============
                        // 集合中某个地址块被完全包含，则从集合中去掉该地址块
                        // 继续循环，处理集合中其它地址块重叠
                        case 3:
                            this._ipv6SortedList.RemoveAt(index);
                            break;
                        //  ----  ----- -----
                        //          ==
                        // 集合中某个地址块完全包含要移除的地址块，产生两个新地址块，添加到集合中
                        case 2:
                            this._ipv6SortedList.RemoveAt(index);
                            // 先插大IPBlock，再插小IPBlock，大的往后移动一位
                            this._ipv6SortedList.Insert(index, newIPBlocks[1]);
                            this._ipv6SortedList.Insert(index, newIPBlocks[0]);
                            // 不必对其它IPBlock分析，跳出while
                            return this;
                        //  ----  -----   -----
                        //          ====
                        //          ========
                        // 集合中某个地址块部分重叠要移除的地址块，截断集合中一个地址块
                        // 继续循环，处理集合中其它地址块重叠
                        case 1:
                            this._ipv6SortedList.RemoveAt(index);
                            this._ipv6SortedList.Insert(index, newIPBlocks[0]);
                            break;
                        default:return this;
                    }
                }
            } while (index >= 0) ;
            return this;
        }
        /// <summary>
        /// 将某个地址从地址池中去掉。
        /// </summary>
        /// <param name="iPBlock">地址块</param>
        /// <returns>该地址无法转换为内部地址块形式，无法处理，返回false。</returns>
        public bool TryRemove(IPAddress iPAddress)
        {
            if (TryToIPv4Block(iPAddress, out IPBlock<UInt32> ipv4Block)) this.Remove(ipv4Block);
            else if (TryToIPv6Block(iPAddress, out IPBlock<UInt128> ipv6Block)) this.Remove(ipv6Block);
            else return false;
            return true;
        }
        /// <summary>
        /// 将某个子网地址从地址池中去掉。
        /// </summary>
        /// <param name="iPBlock">地址块</param>
        /// <returns>该地址无法转换为内部地址块形式，无法处理，返回false。</returns>
        public bool TryRemove(IPNetwork iPNetwork)
        {
            if (TryToIPv4Block(iPNetwork, out IPBlock<UInt32> ipv4Block)) this.Remove(ipv4Block);
            else if (TryToIPv6Block(iPNetwork, out IPBlock<UInt128> ipv6Block)) this.Remove(ipv6Block);
            else return false;
            return true;
        }
        /// <summary><code>
        /// 将某个子网地址或IP地址从地址池中去掉。
        /// 用字符串表示一个CIDR子网或IP地址
        /// IP地址：   192.168.234.41
        /// IP子网：   192.168.23.0/24
        /// </code></summary>
        /// <param name="iPBlock">地址块</param>
        /// <returns>该地址无法转换为内部地址块形式，无法处理，返回false。</returns>
        public bool TryRemove(String? ipAddrOrNetwork)
        {
            if (TryToIPv4Block(ipAddrOrNetwork, out IPBlock<UInt32> ipv4Block)) this.Remove(ipv4Block);
            else if (TryToIPv6Block(ipAddrOrNetwork, out IPBlock<UInt128> ipv6Block)) this.Remove(ipv6Block);
            else return false;
            return true;
        }
        /// <summary><code>
        /// 将某个子网地址或IP地址从地址池中去掉。
        /// 用字符串表示一个CIDR子网或IP地址
        /// IP地址：   192.168.234.41
        /// IP子网：   192.168.23.0/24
        /// </code></summary>
        /// <param name="iPBlock">地址块</param>
        /// <returns>该地址无法转换为内部地址块形式，无法处理，返回false。</returns>
        public bool TryRemove(ReadOnlySpan<Byte> ipAddrOrNetwork)
        {
            if (TryToIPv4Block(ipAddrOrNetwork, out IPBlock<UInt32> ipv4Block)) this.Remove(ipv4Block);
            else if (TryToIPv6Block(ipAddrOrNetwork, out IPBlock<UInt128> ipv6Block)) this.Remove(ipv6Block);
            else return false;
            return true;
        }
        /// <summary><code>
        /// 将某个子网地址或IP地址从地址池中去掉。
        /// 用字符串表示一个CIDR子网或IP地址
        /// IP地址：   192.168.234.41
        /// IP子网：   192.168.23.0/24
        /// </code></summary>
        /// <param name="iPBlock">地址块</param>
        /// <returns>该地址无法转换为内部地址块形式，无法处理，返回false。</returns>
        public bool TryRemove(ReadOnlySpan<Char> ipAddrOrNetwork)
        {
            if (TryToIPv4Block(ipAddrOrNetwork, out IPBlock<UInt32> ipv4Block)) this.Remove(ipv4Block);
            else if (TryToIPv6Block(ipAddrOrNetwork, out IPBlock<UInt128> ipv6Block)) this.Remove(ipv6Block);
            else return false;
            return true;
        }
        /// <summary>
        /// 获取地址池中所有的IPv4地址块
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IPBlock<UInt32>> GetIPv4Blocks() => this._ipv4SortedList;
        /// <summary>
        /// 获取地址池中所有的IPv4子网
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IPNetwork> GetIPv4Networks()
        {
            foreach(IPBlock<UInt32> iPBlock in this._ipv4SortedList)
                foreach(IPNetwork iPNetwork in  iPBlock.GetIPNetworks())
                    yield return iPNetwork;
        }
        /// <summary>
        /// 获取地址池中所有的IPv6地址块
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IPBlock<UInt128>> GetIPv6Blocks() => this._ipv6SortedList;
        /// <summary>
        /// 获取地址池中所有的IPv6子网
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IPNetwork> GetIPv6Networks()
        {
            foreach(IPBlock<UInt128> iPBlock in this._ipv6SortedList)
                foreach(IPNetwork iPNetwork in  iPBlock.GetIPNetworks())
                    yield return iPNetwork;
        }
        #region IPBlock utility
        /// <summary>
        /// 所有IPv4地址
        /// </summary>
        public static readonly IPBlock<UInt32> IPv4All = new(UInt32.MinValue, UInt32.MaxValue);
        /// <summary>
        /// 所有IPv6地址
        /// </summary>
        public static readonly IPBlock<UInt128> IPv6All = new(UInt128.MinValue, UInt128.MaxValue);
        /// <summary>
        /// 用一个IPv4地址创建地址块，只包含该地址。
        /// </summary>
        /// <param name="ip">ip地址</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv4Block(IPAddress ip , out IPBlock<UInt32> result)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
            {
                UInt32 ipAddr = IPBlock<UInt32>.NetworkOrderBytesToHostInt(ip.GetAddressBytes());
                result = new IPBlock<UInt32>(ipAddr, ipAddr);
                return true;
            }
            result = new IPBlock<UInt32>();
            return false;
        }
        /// <summary>
        /// 将一个IPv4网络前缀转为地址块，IP-address/prefix-length CIDR，如：172.16.0.0/16
        /// </summary>
        /// <param name="iPNetwork"></param>
        /// <param name="result">结果</param>
        public static bool TryToIPv4Block(in IPNetwork iPNetwork , out IPBlock<UInt32> result)
        {
            if (iPNetwork.BaseAddress.AddressFamily == AddressFamily.InterNetwork)
            {
                UInt32 baseAddress = IPBlock<UInt32>.NetworkOrderBytesToHostInt(iPNetwork.BaseAddress.GetAddressBytes());
                result = new IPBlock<UInt32>(
                        baseAddress,
                        // 参考 C# >>> 运算符，右操作数低5位有效
                        iPNetwork.PrefixLength < IPBlock<UInt32>.IPBitLength ?
                            baseAddress |= (UInt32.MaxValue >>> iPNetwork.PrefixLength) :
                            baseAddress
                    );
                return  true;
            }
            result = new IPBlock<UInt32>();
            return false;
        }
        /// <summary><code>
        /// 用字符串表示的一个CIDR子网或IP地址创建地址块
        /// IP地址：   192.168.234.41
        /// IP子网：   192.168.23.0/24
        /// </code></summary>
        /// <param name="ipAddrOrNetwork"></param>
        /// <param name="result">结果</param>
        public static bool TryToIPv4Block(String? ipAddrOrNetwork, out IPBlock<UInt32> result)
        {
            if (IPNetwork.TryParse(ipAddrOrNetwork, out IPNetwork iPNetwork)) return TryToIPv4Block(iPNetwork, out result);
            if(IPAddress.TryParse(ipAddrOrNetwork, out IPAddress? iPAddress)) return TryToIPv4Block(iPAddress, out result);
            result = new IPBlock<UInt32>();
            return false;
        }
        /// <summary><code>
        /// 用UTF-8字符数组表示的一个CIDR子网或IP地址创建地址块
        /// IP地址：   192.168.234.41
        /// IP子网：   192.168.23.0/24
        /// </code></summary>
        /// <param name="ipAddrOrNetwork"></param>
        /// <param name="result">结果</param>
        public static bool TryToIPv4Block(ReadOnlySpan<Byte> ipAddrOrNetwork , out IPBlock<UInt32> result)
        {
            if (IPNetwork.TryParse(ipAddrOrNetwork, out IPNetwork iPNetwork)) return TryToIPv4Block(iPNetwork, out result);
            if(IPAddress.TryParse(ipAddrOrNetwork, out IPAddress? iPAddress)) return TryToIPv4Block(iPAddress, out result);
            result = new IPBlock<UInt32>();
            return false;
        }
        /// <summary><code>
        /// 用字符数组表示的一个CIDR子网或IP地址创建地址块
        /// IP地址：   192.168.234.41
        /// IP子网：   192.168.23.0/24
        /// </code></summary>
        /// <param name="ipAddrOrNetwork"></param>
        /// <param name="result">结果</param>
        public static bool TryToIPv4Block(ReadOnlySpan<Char> ipAddrOrNetwork , out IPBlock<UInt32> result)
        {
            if (IPNetwork.TryParse(ipAddrOrNetwork, out IPNetwork iPNetwork)) return TryToIPv4Block(iPNetwork, out result);
            if(IPAddress.TryParse(ipAddrOrNetwork, out IPAddress? iPAddress)) return TryToIPv4Block(iPAddress, out result);
            result = new IPBlock<UInt32>();
            return false;
        }
        /// <summary>
        /// 用 最小地址 和 ip个数 表示一个地址块
        /// </summary>
        /// <param name="startIP">最小地址</param>
        /// <param name="ipNum">从最小地址开始多少个地址，包含最小地址，大于0</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv4Block(IPAddress startIP, UInt32 ipNum , out IPBlock<UInt32> result)
        {
            if (startIP.AddressFamily == AddressFamily.InterNetwork && ipNum > 0)
            {
                UInt32 start = IPBlock<UInt32>.NetworkOrderBytesToHostInt(startIP.GetAddressBytes());
                result = new IPBlock<UInt32>(
                        start,
                        UInt32.MaxValue - start > --ipNum ? start + ipNum : UInt32.MaxValue
                    );
                return true;
            }
            result = new IPBlock<UInt32>();
            return false;
        }
        /// <summary>
        /// 用 最小地址 和 ip个数 表示一个地址块
        /// </summary>
        /// <param name="startIP">字符串表示的最小地址</param>
        /// <param name="ipNum">从最小地址开始多少个地址，包含最小地址，大于0</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv4Block(String? startIP, UInt32 ipNum , out IPBlock<UInt32> result)
        {
            if (IPAddress.TryParse(startIP, out IPAddress? iPAddress)) return TryToIPv4Block(iPAddress , ipNum , out result) ;
            result = new IPBlock<UInt32>();
            return false;
        }
        /// <summary>
        /// 用 最小地址 和 ip个数 表示一个地址块
        /// </summary>
        /// <param name="startIP">UTF-8字符数组表示的最小地址</param>
        /// <param name="ipNum">从最小地址开始多少个地址，包含最小地址，大于0</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv4Block(ReadOnlySpan<Byte> startIP, UInt32 ipNum , out IPBlock<UInt32> result)
        {
            if (IPAddress.TryParse(startIP, out IPAddress? iPAddress)) return TryToIPv4Block(iPAddress , ipNum , out result) ;
            result = new IPBlock<UInt32>();
            return false;
        }
        /// <summary>
        /// 用 最小地址 和 ip个数 表示一个地址块
        /// </summary>
        /// <param name="startIP">字符数组表示的最小地址</param>
        /// <param name="ipNum">从最小地址开始多少个地址，包含最小地址，大于0</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv4Block(ReadOnlySpan<Char> startIP, UInt32 ipNum , out IPBlock<UInt32> result)
        {
            if (IPAddress.TryParse(startIP, out IPAddress? iPAddress)) return TryToIPv4Block(iPAddress , ipNum , out result) ;
            result = new IPBlock<UInt32>();
            return false;
        }
        /// <summary>
        /// 用两个IPv4地址包含的区间表示地址块，[min , max]
        /// </summary>
        /// <param name="min">最小IPv4地址</param>
        /// <param name="max">最大IPv4地址</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv4Block(IPAddress min, IPAddress max , out IPBlock<UInt32> result)
        {
            if (min.AddressFamily == AddressFamily.InterNetwork && max.AddressFamily == AddressFamily.InterNetwork)
            {
                UInt32 minValue = IPBlock<UInt32>.NetworkOrderBytesToHostInt(min.GetAddressBytes());
                UInt32 maxValue = IPBlock<UInt32>.NetworkOrderBytesToHostInt(max.GetAddressBytes());
                if (minValue <= maxValue)
                {
                    result = new IPBlock<UInt32>(minValue,maxValue);
                    return true;
                }
            }
            result = new IPBlock<UInt32>();
            return false;
        }
        /// <summary>
        /// 用字符串表示两个IPv4地址，地址块区间为[min , max]
        /// </summary>
        /// <param name="min">最小IPv4地址</param>
        /// <param name="max">最大IPv4地址</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv4Block(String? min, String? max , out IPBlock<UInt32> result)
        {
            if (IPAddress.TryParse(min, out IPAddress? ipMin) && IPAddress.TryParse(max, out IPAddress? ipMax)) return TryToIPv4Block(ipMin, ipMax , out result);
            result = new IPBlock<UInt32>();
            return false;
        }
        /// <summary>
        /// 用UTF-8字符数组表示两个IPv4地址，地址块区间为[min , max]
        /// </summary>
        /// <param name="min">最小IPv4地址</param>
        /// <param name="max">最大IPv4地址</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv4Block(ReadOnlySpan<Byte> min, ReadOnlySpan<Byte> max , out IPBlock<UInt32> result)
        {
            if (IPAddress.TryParse(min, out IPAddress? ipMin) && IPAddress.TryParse(max, out IPAddress? ipMax)) return TryToIPv4Block(ipMin, ipMax ,out result);
            result = new IPBlock<UInt32>();
            return false;
        }
        /// <summary>
        /// 用字符数组表示两个IPv4地址，地址块区间为[min , max]
        /// </summary>
        /// <param name="min">最小IPv4地址</param>
        /// <param name="max">最大IPv4地址</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv4Block(ReadOnlySpan<Char> min, ReadOnlySpan<Char> max , out IPBlock<UInt32> result )
        {
            if (IPAddress.TryParse(min, out IPAddress? ipMin) && IPAddress.TryParse(max, out IPAddress? ipMax)) return TryToIPv4Block(ipMin, ipMax , out result);
            result = new IPBlock<UInt32>();
            return false;
        }
        /// <summary>
        /// 用一个IPv6地址创建地址块，只包含该地址。
        /// </summary>
        /// <param name="ip">ip地址</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv6Block(IPAddress ip , out IPBlock<UInt128> result)
        {
            if (ip.AddressFamily == AddressFamily.InterNetworkV6)
            {
                UInt128 ipAddr = IPBlock<UInt128>.NetworkOrderBytesToHostInt(ip.GetAddressBytes());
                result = new IPBlock<UInt128>(ipAddr, ipAddr);
                return true;
            }
            result = new IPBlock<UInt128>();
            return false;
        }
        /// <summary>
        /// 将一个IPv6网络前缀转为地址块，IP-address/prefix-length CIDR，如：FEC0:172:16:0:10::/64
        /// </summary>
        /// <param name="iPNetwork"></param>
        /// <param name="result">结果</param>
        public static bool TryToIPv6Block(in IPNetwork iPNetwork , out IPBlock<UInt128> result )
        {
            if (iPNetwork.BaseAddress.AddressFamily == AddressFamily.InterNetworkV6)
            {
                UInt128 baseAddress = IPBlock<UInt128>.NetworkOrderBytesToHostInt(iPNetwork.BaseAddress.GetAddressBytes());
                result = new IPBlock<UInt128>(
                        baseAddress,
                        // 参考 C# >>> 运算符，右操作数低5位有效
                        iPNetwork.PrefixLength < IPBlock<UInt128>.IPBitLength ?
                            baseAddress |= (UInt128.MaxValue >>> iPNetwork.PrefixLength) :
                            baseAddress
                    );
                return true;
            }
            result = new IPBlock<UInt128>();
            return false;
        }
        /// <summary><code>
        /// 用字符串表示的一个CIDR子网或IP地址创建地址块
        /// IP地址：   FEC0:192:168:23::41
        /// IP子网：   FEC0:192:168:23::/64
        /// </code></summary>
        /// <param name="ipAddrOrNetwork"></param>
        /// <param name="result">结果</param>
        public static bool TryToIPv6Block(String? ipAddrOrNetwork , out IPBlock<UInt128> result)
        {
            if (IPNetwork.TryParse(ipAddrOrNetwork, out IPNetwork iPNetwork)) return TryToIPv6Block(iPNetwork , out result);
            if (IPAddress.TryParse(ipAddrOrNetwork, out IPAddress? iPAddress)) return TryToIPv6Block(iPAddress , out result );
            result = new IPBlock<UInt128>();
            return false;
        }
        /// <summary><code>
        /// 用UTF-8字符数组表示的一个CIDR子网或IP地址创建地址块
        /// IP地址：   FEC0:192:168:23::41
        /// IP子网：   FEC0:192:168:23::/64
        /// </code></summary>
        /// <param name="ipAddrOrNetwork"></param>
        /// <param name="result">结果</param>
        public static bool TryToIPv6Block(ReadOnlySpan<Byte> ipAddrOrNetwork , out IPBlock<UInt128> result)
        {
            if (IPNetwork.TryParse(ipAddrOrNetwork, out IPNetwork iPNetwork)) return TryToIPv6Block(iPNetwork , out result);
            if (IPAddress.TryParse(ipAddrOrNetwork, out IPAddress? iPAddress)) return TryToIPv6Block(iPAddress , out result );
            result = new IPBlock<UInt128>();
            return false;
        }
        /// <summary><code>
        /// 用字符数组表示的一个CIDR子网或IP地址创建地址块
        /// IP地址：   FEC0:192:168:23::41
        /// IP子网：   FEC0:192:168:23::/64
        /// </code></summary>
        /// <param name="ipAddrOrNetwork"></param>
        /// <param name="result">结果</param>
        public static bool TryToIPv6Block(ReadOnlySpan<Char> ipAddrOrNetwork , out IPBlock<UInt128> result)
        {
            if (IPNetwork.TryParse(ipAddrOrNetwork, out IPNetwork iPNetwork)) return TryToIPv6Block(iPNetwork , out result);
            if (IPAddress.TryParse(ipAddrOrNetwork, out IPAddress? iPAddress)) return TryToIPv6Block(iPAddress , out result );
            result = new IPBlock<UInt128>();
            return false;
        }
        /// <summary>
        /// 用 最小地址 和 ip个数 表示一个地址块
        /// </summary>
        /// <param name="startIP">最小地址</param>
        /// <param name="ipNum">从最小地址开始多少个地址，包含最小地址，大于0</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv6Block(IPAddress startIP, UInt128 ipNum , out IPBlock<UInt128> result)
        {
            if (startIP.AddressFamily == AddressFamily.InterNetworkV6 && ipNum > 0)
            {
                UInt128 start = IPBlock<UInt128>.NetworkOrderBytesToHostInt(startIP.GetAddressBytes());
                result = new IPBlock<UInt128>(
                        start,
                        UInt128.MaxValue - start > --ipNum ? start + ipNum : UInt128.MaxValue
                    );
                return true;
            }
            result = new IPBlock<UInt128>();
            return false;
        }
        /// <summary>
        /// 用 最小地址 和 ip个数 表示一个地址块
        /// </summary>
        /// <param name="startIP">字符串表示的最小地址</param>
        /// <param name="ipNum">从最小地址开始多少个地址，包含最小地址，大于0</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv6Block(String? startIP, UInt128 ipNum , out IPBlock<UInt128> result)
        {
            if (IPAddress.TryParse(startIP, out IPAddress? iPAddress)) return TryToIPv6Block(iPAddress , ipNum , out result) ;
            result = new IPBlock<UInt128>();
            return false;
        }
        /// <summary>
        /// 用 最小地址 和 ip个数 表示一个地址块
        /// </summary>
        /// <param name="startIP">UTF-8字符数组表示的最小地址</param>
        /// <param name="ipNum">从最小地址开始多少个地址，包含最小地址，大于0</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv6Block(ReadOnlySpan<Byte> startIP, UInt128 ipNum , out IPBlock<UInt128> result)
        {
            if (IPAddress.TryParse(startIP, out IPAddress? iPAddress)) return TryToIPv6Block(iPAddress , ipNum , out result) ;
            result = new IPBlock<UInt128>();
            return false;
        }
        /// <summary>
        /// 用 最小地址 和 ip个数 表示一个地址块
        /// </summary>
        /// <param name="startIP">字符数组表示的最小地址</param>
        /// <param name="ipNum">从最小地址开始多少个地址，包含最小地址，大于0</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv6Block(ReadOnlySpan<Char> startIP, UInt128 ipNum , out IPBlock<UInt128> result)
        {
            if (IPAddress.TryParse(startIP, out IPAddress? iPAddress)) return TryToIPv6Block(iPAddress , ipNum , out result) ;
            result = new IPBlock<UInt128>();
            return false;
        }
        /// <summary>
        /// 用两个IPv6地址包含的区间表示地址块，[min , max]
        /// </summary>
        /// <param name="min">最小IPv6地址</param>
        /// <param name="max">最大IPv6地址</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv6Block(IPAddress min, IPAddress max , out IPBlock<UInt128> result)
        {
            if (min.AddressFamily == AddressFamily.InterNetworkV6 && max.AddressFamily == AddressFamily.InterNetworkV6)
            {
                UInt128 minValue = IPBlock<UInt128>.NetworkOrderBytesToHostInt(min.GetAddressBytes());
                UInt128 maxValue = IPBlock<UInt128>.NetworkOrderBytesToHostInt(max.GetAddressBytes());
                if (minValue <= maxValue)
                {
                    result = new IPBlock<UInt128>(minValue,maxValue);
                    return true;
                }
            }
            result = new IPBlock<UInt128>();
            return false;
        }
        /// <summary>
        /// 用字符串表示两个IPv6地址，地址块区间为[min , max]
        /// </summary>
        /// <param name="min">最小IPv6地址</param>
        /// <param name="max">最大IPv6地址</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv6Block(String? min, String? max , out IPBlock<UInt128> result)
        {
            if (IPAddress.TryParse(min, out IPAddress? ipMin) && IPAddress.TryParse(max, out IPAddress? ipMax)) return TryToIPv6Block(ipMin, ipMax , out result);
            result = new IPBlock<UInt128>();
            return false;
        }
        /// <summary>
        /// 用UTF-8字符数组表示两个IPv6地址，地址块区间为[min , max]
        /// </summary>
        /// <param name="min">最小IPv6地址</param>
        /// <param name="max">最大IPv6地址</param>
        public static bool TryToIPv6Block(ReadOnlySpan<Byte> min, ReadOnlySpan<Byte> max , out IPBlock<UInt128> result)
        {
            if (IPAddress.TryParse(min, out IPAddress? ipMin) && IPAddress.TryParse(max, out IPAddress? ipMax)) return TryToIPv6Block(ipMin, ipMax , out result);
            result = new IPBlock<UInt128>();
            return false;
        }
        /// <summary>
        /// 用字符数组表示两个IPv6地址，地址块区间为[min , max]
        /// </summary>
        /// <param name="min">最小IPv6地址</param>
        /// <param name="max">最大IPv6地址</param>
        /// <param name="result">结果</param>
        public static bool TryToIPv6Block(ReadOnlySpan<Char> min, ReadOnlySpan<Char> max , out IPBlock<UInt128> result)
        {
            if (IPAddress.TryParse(min, out IPAddress? ipMin) && IPAddress.TryParse(max, out IPAddress? ipMax)) return TryToIPv6Block(ipMin, ipMax , out result);
            result = new IPBlock<UInt128>();
            return false;
        }
        #endregion
    }
}
