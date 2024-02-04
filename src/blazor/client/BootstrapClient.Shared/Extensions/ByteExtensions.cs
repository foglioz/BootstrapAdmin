// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

namespace BootstrapClient.Web.Shared.Extensions;

/// <summary>
/// 
/// </summary>
public static class ByteArrayExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="source"></param>
    /// <param name="length">补位后总长度</param>
    /// <returns></returns>
    public static string ToBinString(this IEnumerable<byte> source, int length = 16)
    {
        return Convert.ToString(ToHex(source), 2).PadLeft(length, '0');
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static int ToHex(this IEnumerable<byte> source)
    {
        return Convert.ToInt32(string.Join("", source.Select(i => i.ToString("X"))), 16);
    }
}
