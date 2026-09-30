using System.Net;
using System.Numerics;
using System.Runtime.InteropServices;

namespace SingleKui.Network.IP
{
    /// <summary><code>
    /// IPv4 地址块表示为 IPBlock&lt;UInt32&gt;
    /// IPv6 地址块表示为 IPBlock&lt;UInt128&gt;
    /// </code></summary>
    /// <typeparam name="T">只能为 UInt32 或 UInt128 </typeparam>
    /// <param name="max">高地址</param>
    /// <param name="min">低地址</param>
    [StructLayout(LayoutKind.Sequential)]
    public unsafe readonly struct IPBlock<T> where T : unmanaged, IBinaryInteger<T> , IMinMaxValue<T>
    {
        /// <summary>
        /// 一个IP地址占用byte长度
        /// </summary>
        public readonly static int IPByteLength = sizeof(T);
        /// <summary>
        /// 一个IP地址占用bit长度
        /// </summary>
        public readonly static int IPBitLength = 8 * IPByteLength;
        /// <summary>
        /// 比较两个地址块的关系
        /// </summary>
        #region IComparer<IPBlock<T>>
        /// <summary>
        /// 一个地址块是否完全包含另一个地址块
        /// </summary>
        public readonly static IComparer<IPBlock<T>> ContainComparer = new IPBlockContainComparer();
        /// <summary>
        /// 一个地址块是否与另一个地址块重叠、相邻
        /// </summary>
        public readonly static IComparer<IPBlock<T>> OverlapAndAdjacencyComparer = new IPBlockOverlapAndAdjacencyComparer();
        /// <summary>
        /// 一个地址块是否与另一个地址块重叠，即包含一个或多个相同地址
        /// </summary>
        public readonly static IComparer<IPBlock<T>> OverlapComparer = new IPBlockOverlapComparer();
        #endregion
        /// <summary>
        /// 用整型数表示最小IP地址、低地址，字节顺序为主机顺序
        /// </summary>
        public readonly T MinValue = T.Zero ;
        /// <summary>
        /// 用整型数表示最大IP地址、高地址，字节顺序为主机顺序
        /// </summary>
        public readonly T MaxValue = T.Zero;
        /// <summary>
        /// 最小IP地址、低地址
        /// </summary>
        public IPAddress MinIPAddress => new(HostIntToNetworkOrderBytes(this.MinValue));
        /// <summary>
        /// 最大IP地址、高地址
        /// </summary>
        public IPAddress MaxIPAddress => new(HostIntToNetworkOrderBytes(this.MaxValue));
        /// <summary>
        /// 在静态构造函数中，对类型参数进行判断
        /// </summary>
        /// <exception cref="ArgumentException"></exception>
        static IPBlock()
        {
            //限制无符号类型
            if( T.MinValue != T.Zero ) throw new ArgumentException("类型参数错误，请设置为 UInt32 、 UInt128");
            switch( IPBitLength )
            {
                // IPv4 32位
                case 32 : break;
                // IPv6 128位
                case 128 : break;
                default : throw new ArgumentException("类型参数错误，请设置为 UInt32 、 UInt128");
            }
        }
        /// <summary>
        /// 用两个整型数表示地址块，地址块区间为[min , max]， 只允许库调用。
        /// </summary>
        /// <param name="min">
        /// 用整型数表示最小IP地址、低地址，字节顺序为主机顺序
        /// </param>
        /// <param name="max">
        /// 用整型数表示最大IP地址、高地址，字节顺序为主机顺序
        /// </param>
        /// <exception cref="ArgumentException"></exception>
        internal IPBlock( T min, T max ){
            if (max < min) throw new ArgumentException("参数错误：max < min");
            this.MaxValue = max; this.MinValue = min;
        }
        /// <summary>
        /// 用一个整型数表示一个地址，地址块中只有该地址， 只允许库调用。
        /// </summary>
        /// <param name="m">整型数表示的一个地址</param>
        internal IPBlock(T m) => this.MaxValue = this.MinValue = m;
        /// <summary>
        /// 将一个网络顺序（大端序）字节组，转换为主机整型数
        /// </summary>
        /// <param name="bytes">网络顺序（大端序）字节组</param>
        /// <returns></returns>
        public static T NetworkOrderBytesToHostInt(Byte[] bytes)
        {
            if (BitConverter.IsLittleEndian)
            {
                Byte* resultBytes = stackalloc Byte[IPByteLength];
                for (int i = 0 ; i < IPByteLength ; ++i) resultBytes[i] = bytes[IPByteLength - 1 - i] ;
                return *(T*)resultBytes;
            }
            else fixed (Byte* ptr = bytes ) return *(T*)ptr;
        }
        /// <summary>
        /// 将一个主机整型数，转换为网络顺序（大端序）字节组
        /// </summary>
        /// <param name="host">主机整型数</param>
        /// <returns></returns>
        public static Byte[] HostIntToNetworkOrderBytes(T host)
        {
            Byte[] result = new Byte[IPByteLength];
            fixed( Byte* ptr = result) *(T*)ptr = host;
            if(BitConverter.IsLittleEndian)
            {
                Byte swap = 0;
                for (int i = 0 ; i < IPByteLength - 1 - i ; ++i)
                {
                    swap = result[i];
                    result[i] = result[IPByteLength - 1 - i];
                    result[IPByteLength - 1 - i] = swap;
                }
            }
            return result;
        }
        /// <summary>
        /// 将地址块转换为一个或多个CIDR格式表示，IP-address/prefix-length，如：192.168.0.0/16，FEC0:10:115:48::/64
        /// </summary>
        /// <returns>
        /// </returns>
        /// <remarks><code>
        /// 如： 172.16.71.11   -----  172.19.155.56
        /// 包括一下子网：
        ///     172.16.71.11/32
        ///     172.16.71.12/30
        ///     172.16.71.16/28
        ///     172.16.71.32/27
        ///     172.16.71.64/26
        ///     172.16.71.128/25
        ///     172.16.72.0/21
        ///     172.16.80.0/20
        ///     172.16.96.0/19
        ///     172.16.128.0/17
        ///     172.17.0.0/16
        ///     172.18.0.0/16
        ///     172.19.0.0/17
        ///     172.19.128.0/20
        ///     172.19.144.0/21
        ///     172.19.152.0/23
        ///     172.19.154.0/24
        ///     172.19.155.0/27
        ///     172.19.155.32/28
        ///     172.19.155.48/29
        ///     172.19.155.56/32
        /// 如： FEC0:172:16:71::11 ---- FEC0:172:19:155::55
        /// 包括一下子网：
        ///     FEC0:172:16:71::11/128
        ///     FEC0:172:16:71::12/127
        ///     FEC0:172:16:71::14/126
        ///     FEC0:172:16:71::18/125
        ///     FEC0:172:16:71::20/123
        ///     FEC0:172:16:71::40/122
        ///     FEC0:172:16:71::80/121
        ///     ......
        ///     FEC0:172:16:71:8000::/65
        ///     FEC0:172:16:72::/63
        ///     FEC0:172:16:74::/62
        ///     FEC0:172:16:78::/61
        ///     FEC0:172:16:80::/57
        ///     FEC0:172:16:8000::/49
        ///     FEC0:172:17::/48
        ///     FEC0:172:18::/48
        ///     FEC0:172:19:000::/56
        ///     FEC0:172:19:100::/58
        ///     FEC0:172:19:140::/60
        ///     FEC0:172:19:150::/62
        ///     FEC0:172:19:154::/64
        ///     FEC0:172:19:155::/122
        ///     FEC0:172:19:155::40/124
        ///     FEC0:172:19:155::50/126
        ///     FEC0:172:19:155::54/127
        /// </code></remarks>
        public IEnumerable<IPNetwork> GetIPNetworks()
        {
            //当只有一个地址时
            if (this.MinValue == this.MaxValue)
            {
                yield return new IPNetwork( new IPAddress( HostIntToNetworkOrderBytes( this.MinValue ) ), IPBitLength );
                yield break;
            }
            //0.0.0.0/0 ， 0.0.0.0 ---- 255.255.255.255
            //::/0 ， :: ---- FFFF:FFFF:FFFF:FFFF:FFFF:FFFF:FFFF:FFFF
            if (this.MinValue == this.MaxValue + T.One )
            {
                yield return new IPNetwork( new IPAddress( HostIntToNetworkOrderBytes( T.Zero ) ), 0 );
                yield break;
            }
            T mask = T.MaxValue , addOrSub = T.One;
            T startIP = this.MinValue , endIP = this.MaxValue;
            for (int prefix = IPBitLength ; prefix >= 1; --prefix)
            {
                if ((startIP & addOrSub) == addOrSub)
                {
                    yield return new IPNetwork( new IPAddress( HostIntToNetworkOrderBytes( startIP ) ), prefix );
                    startIP += addOrSub;
                }
                if (endIP >= startIP && (endIP & addOrSub) == T.Zero)
                {
                    endIP &= mask;
                    yield return new IPNetwork( new IPAddress( HostIntToNetworkOrderBytes( endIP ) ), prefix );
                    endIP -= addOrSub;
                }
                if (startIP >= endIP)
                {
                    yield break;
                }
                mask <<= 1;
                addOrSub <<= 1;
            }
        }
        /// <summary>
        /// 是否包括这个地址
        /// </summary>
        /// <param name="addr"></param>
        /// <returns></returns>
        public bool Contains(T addr) => this.MinValue <= addr && addr <= this.MaxValue;
        /// <summary>
        /// 将本地址块与另一个地址块重叠的部分去掉，即去掉本地址块中属于另一个地址块的地址， 得到新地址块
        /// </summary>
        /// <param name="iPBlock">要去掉的地址块</param>
        /// <param name="newIPBlocks">新地址块集合</param>
        /// <returns><code>
        /// this ----- ，iPBlock ======
        /// -------   ========
        ///  没有重叠部分，原地址块不变，返回 0 ， newIPBlocks 为 [] ；
        ///  ---------
        ///        ===
        ///        ======
        ///  部分重叠，原地址块变为一个新地址块，返回 1 ， newIPBlocks 为 [ newBlock ]；
        ///  ---------
        ///      ===
        ///  this完全包含iPBlock，原地址块变为两个新地址块 ，返回 2 ，newIPBlocks 为 [ newBlock1 , newBlock2 ] 且 newBlock1.MaxValue 小于 newBlock2.MinValue。
        ///     ----
        ///  ==========
        ///  this被iPBlock完全包含，原地址被消除，返回 3 ， newIPBlocks为 [] ；
        /// </code></returns>
        public int Remove(in IPBlock<T> iPBlock , out IPBlock<T>[] newIPBlocks )
        {
            //     ---------
            //     =====
            //  ======
            //  ==============
            if (iPBlock.MinValue <= this.MinValue && this.MinValue <= iPBlock.MaxValue)
            {
                // 如果x被完全y包含，则x整个去掉，否则去掉重叠部分
                if (this.MaxValue <= iPBlock.MaxValue) {
                    newIPBlocks = [];
                    return 3;
                }
                else
                {
                    newIPBlocks = [new IPBlock<T>(iPBlock.MaxValue + T.One, this.MaxValue)];
                    return 1;
                }
            }
            // -----------
            //     =====
            //     =======
            //    =============
            else if (this.MinValue < iPBlock.MinValue && iPBlock.MinValue <= this.MaxValue)
            {
                // 如果x完全包含y，则分两段，否则去掉重叠部分
                if(iPBlock.MaxValue < this.MaxValue)
                {
                    newIPBlocks = [
                        new IPBlock<T>(this.MinValue, iPBlock.MinValue - T.One) ,
                        new IPBlock<T>(iPBlock.MaxValue + T.One, this.MaxValue)
                    ] ;
                    return 2;

                }
                else
                {
                    newIPBlocks = [ new IPBlock<T>(this.MinValue, iPBlock.MinValue - T.One) ];
                    return 1;
                }
            }
            //不变
            newIPBlocks = [];
            return 0;
        }
        /// <summary>
        /// 如果 x地址块 与 y地址块 重叠、相邻，则合并x、y，产生新的 z地址块。
        /// </summary>
        /// <param name="iPBlock">要合并的地址块</param>
        /// <param name="newIPBlock">成功合并后，新的地址块</param>
        /// <returns><code>
        /// ------  
        ///    ======
        /// 如果 this地址块 与 iPBlock地址块 重叠，则合并产生新的地址块 newIPBlock，返回true；
        /// ------======
        /// 如果 this地址块 与 iPBlock地址块 相邻，则合并x、y，产生新的地址块 newIPBlock，返回true；
        /// ------ ======
        /// 如果 this地址块 与 iPBlock地址块 有间隔，则未定义 newIPBlock ，返回false；
        /// </code></returns>
        public bool TryCombine(in IPBlock<T> iPBlock , out IPBlock<T> newIPBlock)
        {
            //重叠
            if (iPBlock.MinValue <= this.MinValue && this.MinValue <= iPBlock.MaxValue)
            {
                newIPBlock = new IPBlock<T>(
                        iPBlock.MinValue,
                        iPBlock.MaxValue <= this.MaxValue ? this.MaxValue : iPBlock.MaxValue
                    );
                return true;
            }
            //重叠
            else if (this.MinValue <= iPBlock.MinValue && iPBlock.MinValue <= this.MaxValue)
            {
                newIPBlock = new IPBlock<T>(
                        this.MinValue,
                        iPBlock.MaxValue <= this.MaxValue ? this.MaxValue : iPBlock.MaxValue
                    );
                return true;
            }
            //增加判断条件，避免极值： T.MinValue - 1 T.MaxValue + 1
            // 考虑 T.MaxValue + 1 == T.MinValue ，T.MinValue - 1 == T.MaxValue
            //相邻
            else if (iPBlock.MaxValue < this.MinValue && ( iPBlock.MaxValue + T.One ) == this.MinValue)
            {
                newIPBlock = new IPBlock<T>( iPBlock.MinValue, this.MaxValue );
                return true;
            }
            //增加判断条件，避免极值： T.MinValue - 1 T.MaxValue + 1
            // 考虑 T.MaxValue + 1 == T.MinValue ，T.MinValue - 1 == T.MaxValue
            //相邻
            else if (this.MaxValue < iPBlock.MinValue && ( this.MaxValue + T.One ) == iPBlock.MinValue)
            {
                newIPBlock = new IPBlock<T>( this.MinValue, iPBlock.MaxValue );
                return true;
            }
            newIPBlock = new IPBlock<T>();
            return false;
        }
        /// <summary>
        /// 用字符串表示地址块
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"[{this.MinIPAddress.ToString()} , {this.MaxIPAddress.ToString()}]";
        }

        #region IComparer<IPBlock<T>>实现
        /// <summary>
        /// 一个地址块是否完全包含另一个地址块
        /// </summary>
        private class IPBlockContainComparer : IComparer<IPBlock<T>>
        {
            /// <summary>
            /// x地址块是否完全包含y地址块
            /// </summary>
            /// <param name="x">地址块</param>
            /// <param name="y">地址块</param>
            /// <returns>
            /// <code>
            /// x ------ ，y ======
            /// ------ ------
            ///                =======
            ///           =======
            /// x低地址比y低地址小或相等，x高地址比y高地址小，可能包含y地址块部分地址，返回-1；
            /// ------ ------- ------
            ///         ====
            /// x低地址比y低地址小或相等，x高地址比y高地址大或相等，完全包含y地址块地址，返回0；
            ///            --------
            ///    =======
            ///    ===========
            ///    =====================
            /// x低地址比y低地址大，可能包含y地址块部分地址，返回1；
            /// </code>
            /// </returns>
            int IComparer<IPBlock<T>>.Compare( IPBlock<T> x, IPBlock<T> y)
            {
                if (x.MinValue <= y.MinValue)
                {
                    if (x.MaxValue < y.MaxValue) return -1;
                    else return 0;
                }
                else return 1;
            }
        }
        /// <summary>
        /// 一个地址块是否与另一个地址块重叠、相邻
        /// </summary>
        private class IPBlockOverlapAndAdjacencyComparer : IComparer<IPBlock<T>>
        {
            /// <summary>
            /// x地址块是否与y地址块重叠、相邻
            /// </summary>
            /// <param name="x">地址块</param>
            /// <param name="y">地址块</param>
            /// <returns>
            /// <code>
            /// x ------ ， y ======
            /// ------
            ///         ======
            /// x高地址 小于 y低地址 且不相邻，返回-1；
            ///         -------
            /// ======
            /// y高地址 小于 x低地址 且不相邻，返回1；
            /// 其它情形，x地址块 与 y地址块 重叠或相邻，返回0；
            /// </code>
            /// </returns>
            int IComparer<IPBlock<T>>.Compare(IPBlock<T> x, IPBlock<T> y)
            {
                //增加判断条件，避免极值： T.MinValue - 1 T.MaxValue + 1
                // 考虑 T.MaxValue + 1 == T.MinValue ，T.MinValue - 1 == T.MaxValue
                // x高地址 小于 y低地址 且不相邻
                if (x.MaxValue < y.MinValue && ( T.One + x.MaxValue ) < y.MinValue) return -1;
                //增加判断条件，避免极值： T.MinValue - 1 T.MaxValue + 1
                // y高地址 小于 x低地址 且不相邻
                if (y.MaxValue < x.MinValue && ( T.One + y.MaxValue ) < x.MinValue) return 1;
                // x地址块 与 y地址块 重叠或相邻
                return 0;
            }
        }
        /// <summary>
        /// 一个地址块是否与另一个地址块重叠，即包含一个或多个相同地址
        /// </summary>
        private class IPBlockOverlapComparer : IComparer<IPBlock<T>>
        {
            /// <summary>
            /// x地址块是否与y地址块重叠，即x地址块与y地址块包含一个或多个相同地址
            /// </summary>
            /// <param name="x">地址块</param>
            /// <param name="y">地址块</param>
            /// <returns><code>
            /// x ------ ， y ======
            /// ------
            ///         ========
            /// x高地址 小于 y低地址，返回-1；
            ///         -------
            /// ======
            /// y高地址 小于 x低地址，返回1；
            /// 其它情形，x地址块 与 y地址块 重叠，返回0；
            /// </code></returns>
            int IComparer<IPBlock<T>>.Compare(IPBlock<T> x, IPBlock<T> y)
            {
                // x高地址 小于 y低地址
                if (x.MaxValue < y.MinValue) return -1;
                // y高地址 小于 x低地址
                if (y.MaxValue < x.MinValue) return 1;
                return 0;
            }
        }
        #endregion
    }
}
