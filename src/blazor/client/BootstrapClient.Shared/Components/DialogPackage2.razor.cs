// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using PetaPoco;
using System.Text;

namespace BootstrapClient.Web.Shared.Components;

/// <summary>
/// 
/// </summary>
public partial class DialogPackage2
{
    [Inject]
    [NotNull]
    private IGddzcszr2? Gddzcszr2Service { get; set; }

    [NotNull]
    private List<Gddzcszr2Entity>? Items { get; set; }


    [Inject]
    [NotNull]
    private ISerialPortFactory? SerialPortFactory { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }


    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        var sql = new Sql("SELECT * from GDCSZR2");
        var items = Gddzcszr2Service.GetItemsByPageIndex(1, 1000, sql);

        Items = items.Items;
    }

    private async Task OnClickSend()
    {
        OnClickPackage();

        if (!string.IsNullOrEmpty(Data))
        {
            var data = Data.Split(' ').Select(i => Convert.ToByte(i, 16));
            foreach (var service in SerialPortFactory.GetServices())
            {
                if (service.IsOpen)
                {
                    service.Send(data.ToArray());
                    await ToastService.Success("参数上注", "发送成功");
                }
            }
        }
    }

    private string? Data { get; set; }

    private void OnClickPackage()
    {
        Data = null;

        if (Items != null)
        {
            var d = ParseData();
            var payload = new List<string>();
            for (var index = 0; index <= d.Length - 2; index += 2)
            {
                var item = d.Substring(index, 2);
                if (!string.IsNullOrEmpty(item))
                {
                    payload.Add(item);
                }
            }
            Data = string.Join(" ", [.. payload]);
        }
    }

    private string ParseData()
    {
        float f1;
        int f2;
        byte[] b1;
        var packHeader = "EB90";//数据包头部
        var packHeadBody = "052FC001007903FF";//数据包头部

        foreach (var item in Items)
        {
            var f3 = item.ZLFL;
            if (f3 == 0)
            {
                f1 = Convert.ToSingle(item.ZLCS);
                b1 = BitConverter.GetBytes(f1);

            }
            else
            {
                f2 = Convert.ToInt32(item.ZLCS);
                b1 = BitConverter.GetBytes(f2);
            }
            Array.Reverse(b1);

            StringBuilder builder = new StringBuilder();
            for (int j = 0; j < b1.Length; j++)
            {
                builder.Append(string.Format("{0:X2}", b1[j]));
                

            }

            packHeadBody += builder.ToString().ToUpper();
        }                   

        var d = packHeader+packHeadBody;
        var payload = new List<string>();
        for (var index = 0; index <= d.Length - 2; index += 2)
        {
            var item = d.Substring(index, 2);
            if (!string.IsNullOrEmpty(item))
            {
                payload.Add(item);
            }
        }
        Data = string.Join(" ", [.. payload]);


        var total = Data.Split().Skip(2).Sum(i => Convert.ToInt32(i, 16));

        int result = ~total;

        string crc = result.ToString("X2").PadLeft(4, '0');

        string k = crc.Substring(crc.Length - 4, 4);

        var dataString1 = $"{packHeadBody}{k}";     

        return packHeader + dataString1;
    }

    private Task<bool> OnSaveAsync(Gddzcszr2Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Gddzcszr2Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }
}
