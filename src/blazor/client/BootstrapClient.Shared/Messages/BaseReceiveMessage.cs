// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone




namespace BootstrapClient.Web.Shared.Messages;

/// <summary>
/// 
/// </summary>
public abstract class BaseReceiveMessage
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="data"></param>
    public BaseReceiveMessage(byte[] data)
    {
        Header = data.Take(8).ToArray();
        Body = data.Skip(8).ToArray();
    }

    /// <summary>
    /// 
    /// </summary>
    public byte[] Header { get; }

    /// <summary>
    /// 
    /// </summary>
    public byte[] Body { get; }

    /// <summary>
    /// 判断电文是否合规
    /// </summary>
    /// <returns></returns>
    public virtual bool Valid() => true;
}
