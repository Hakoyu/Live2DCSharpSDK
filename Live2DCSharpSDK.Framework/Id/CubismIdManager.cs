namespace Live2DCSharpSDK.Framework.Id;

/// <summary>
/// 管理 ID 名称.
/// </summary>
public class CubismIdManager
{
    /// <summary>
    /// 已注册的 ID 列表 (保留注册顺序).
    /// </summary>
    private readonly List<string> _ids = [];

    /// <summary>
    /// O(1) 去重与规范实例查找表.
    /// </summary>
    private readonly HashSet<string> _idSet = new(StringComparer.Ordinal);

    /// <summary>
    /// 从列表注册 ID 名称.
    /// </summary>
    /// <param name="list">ID 名称列表</param>
    public void RegisterIds(List<string> list)
    {
        ArgumentNullException.ThrowIfNull(list);
        foreach (string item in list)
        {
            GetId(item);
        }
    }

    /// <summary>
    /// 根据 ID 名称获取 ID.
    /// 未注册的 ID 名称也会被注册, 已注册的返回驻留的规范字符串实例.
    /// </summary>
    /// <param name="item">ID 名称</param>
    public string GetId(string item)
    {
        if (_idSet.TryGetValue(item, out string? existing))
        {
            return existing;
        }

        _idSet.Add(item);
        _ids.Add(item);

        return item;
    }

    /// <summary>
    /// 按字符跨度零分配查找已注册的规范 ID; 未注册时才分配字符串并登记.
    /// </summary>
    /// <param name="item">ID 名称跨度</param>
    public string GetId(ReadOnlySpan<char> item)
    {
        var lookup = _idSet.GetAlternateLookup<ReadOnlySpan<char>>();
        if (lookup.TryGetValue(item, out string? existing))
        {
            return existing;
        }

        string created = new(item);
        _idSet.Add(created);
        _ids.Add(created);
        return created;
    }
}
