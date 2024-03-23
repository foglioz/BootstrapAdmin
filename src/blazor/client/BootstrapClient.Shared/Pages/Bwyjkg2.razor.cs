// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using Microsoft.AspNetCore.Hosting;
using System.Text;
using PetaPoco;
using Microsoft.Extensions.Options;

namespace BootstrapClient.Web.Shared.Pages;

/// <summary>
/// 
/// </summary>
public partial class Bwyjkg2
{

    private bool IsDemo { get; set; }

    [NotNull]
    private List<SelectedItem>? Apps { get; set; }

    [NotNull]
    private List<SelectedItem>? Themes { get; set; }

    [Inject]
    [NotNull]
    private Microsoft.Extensions.Configuration.IConfiguration? Configuration { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [Inject]
    [NotNull]
    private DefaultTcpClientService? TcpClientService { get; set; }


    private List<UploadFile> PreviewFileList { get; } = new();

    private string? DefaultLogo { get; set; }

    [NotNull]
    private string? DefaultLogoFolder { get; set; }

    [NotNull]
    private CancellationTokenSource? ReadToken { get; set; }

    [Inject]
    [NotNull]
    private IWebHostEnvironment? WebHost { get; set; }

    [CascadingParameter]
    [NotNull]
    private Layout? Layout { get; set; }
    private IEnumerable<Bwyjkg2Entity>? Data { get; set; }

    [NotNull]
    private List<StepOption>? Items { get; set; }

    private Step? _step1;
    

    private string _receiveData;


    private static void PrevStep(Step? step)
    {
        step?.Prev();
    }

    private static void NextStep(Step? step)
    {
        step?.Next();
    }

    private static void ResetStep(Step? step)
    {
        step?.Reset();
    }

    private static void StopStep(Step? step)
    {
        //step?.Stop();
    }

    [Inject]
    [NotNull]
    private IBwyjkg2? Bwyjkg2Service { get; set; }



    private Task<QueryData<Bwyjkg2Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql("SELECT * from BWYJKG_Script");
     
       
        var items = Bwyjkg2Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        var ret = new QueryData<Bwyjkg2Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }





    private async Task Test()
    {
        await Task.Delay(10);
        //foreach (var searchs in options.CustomerSearches)

        //{
        //    await TcpClientService.SendAsync(TestInstructions);
        //    await Task.Delay(3000);
        //}
    }

    private bool _connected;

    private async Task OnConnectAsync()
    {
        await TcpClientService.ConnectAsync("192.168.117.7", 20001);
        _connected = true;
        StateHasChanged();
    }

    private Task OnCloseAsync()
    {
        TcpClientService.Close();
        _connected = false;
        StateHasChanged();
        return Task.CompletedTask;
    }

    private async Task OnSendAsync(string command, bool receive = false)
    {
        await TcpClientService.SendAsync(command);

        if (receive)
        {
            var buffer = await TcpClientService.Receive();
            if (buffer.Any())
            {
                _receiveData = Encoding.ASCII.GetString(buffer.ToArray());
                StateHasChanged();
            }
        }
    }
}
