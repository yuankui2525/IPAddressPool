# SingleKui.Network.IP
IP地址池管理IPv4、IPv6地址，实现增加、删除、判断包含功能。
## 使用说明
<pre>
- 初始化一个空地址池
	IPAddressPool pool = IPAddressPool.Empty
- 初始化一个地址池，包含所有IPv4、IPv6地址
	IPAddressPool pool = IPAddressPool.All
- 清空地址池
	pool.Clear();
- 向地址池中添加IPv4或IPv6地址
	pool.TryAdd("172.16.24.22");
	pool.TryAdd("FEC0:172:16:24::22");
- 向地址池中添加IPv4或IPv6子网
	pool.TryAdd("172.16.24.0/24");
	pool.TryAdd("FEC0:172:16:24::0/64");
- 从地址池中去除IPv4或IPv6地址
	pool.TryAdd("172.16.24.22");
	pool.TryAdd("FEC0:172:16:24::22");
- 从地址池中去除IPv4或IPv6子网
	pool.TryRemove("172.16.24.0/24");
	pool.TryRemove("FEC0:172:16:24::0/64");
- 地址池是否包含某个IPv4或IPv6地址
	pool.Contains("172.16.24.22");
	pool.Contains("FEC0:172:16:24::22");
- 地址池是否包含某个IPv4或IPv6子网所有地址
	pool.Contains("172.16.24.0/24");
	pool.Contains("FEC0:172:16:24::0/64");
- 地址池所有IPv4子网
	pool.GetIPv4Networks();
- 地址池所有IPv6子网
	pool.GetIPv6Networks();
</pre>