// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapBlazor.Components;
using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Messages;
using BootstrapClient.Web.Shared.Services;
using PetaPoco;
using RJCP.IO.Ports;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace BootstrapClient.Web.Shared.Pages;
/// <summary>
/// 
/// </summary>
public partial class Fzzl1v1
{
    [Inject]
    [NotNull]
    private IFzzl1v1? Fzzl1v1Service { get; set; }

    [Inject]
    [NotNull]
    private ToastService? ToastService { get; set; }

    [Inject]
    [NotNull]
    private DownloadService? DownloadService { get; set; }

    [Inject]
    [NotNull]
    private ITableExcelExport? ExcelExport { get; set; }

    [Inject]
    [NotNull]
    private ICxapidqlog1? Cxapidqlog1Service { get; set; }
    [Inject]
    [NotNull]
    private ICxapidqlog1v1? Cxapidqlog1v1Service { get; set; }

    [Inject]
    [NotNull]
    private ICxapidqlog2? Cxapidqlog2Service { get; set; }
    [Inject]
    [NotNull]
    private ICxapidqlog2v1? Cxapidqlog2v1Service { get; set; }

    [Inject]
    [NotNull]
    private IMnfztxcs1? Mnfztxcs1Service { get; set; }

    [NotNull]
    private ITableSearchModel CustomerSearchModel { get; set; } = new Fzzl1v1SearchModel();

    private IEnumerable<Fzzl1v1Entity>? Data { get; set; }

    //获取可以选择的接口通讯
    //private IEnumerable<Mnfztxcs1Entity>? rs422jk { get; set; }

    [NotNull]
    private Table<Fzzl1v1Entity>? TableFzzl1v1 { get; set; }

    private List<ConsoleMessageItem> Messages { get; } = new();

    [NotNull]
    private List<Mnfztxcs1Entity>? Items { get; set; }

    [Inject]
    [NotNull]
    private ISerialPortFactory? SerialPortFactory { get; set; }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        Items = Mnfztxcs1Service.GetAll(new Sql("SELECT * from MNFZTXCSRS422"));
    }

    private void OnClickOpen(Mnfztxcs1Entity device)
    {
        var service = SerialPortFactory.GetService(device.ID);
        if (!service.IsOpen)
        {
            var parity = Parity.None;
            if (Enum.TryParse<Parity>(device.Parity, out var p))
            {
                parity = p;
            }
            service.Open(device.JKID, device.BAUD, parity);
        }
    }

    private void OnClickClose(Mnfztxcs1Entity device)
    {
        var service = SerialPortFactory.GetService(device.ID);
        if (service.IsOpen)
        {
            service.Close();
        }
    }

    private bool GetComState(Mnfztxcs1Entity device)
    {
        var service = SerialPortFactory.GetService(device.ID);
        return service.IsOpen;
    }

    private Task<bool> OnSaveAsync(Fzzl1v1Entity itema, ItemChangedType itemChangedType)
    {
        var ret = Fzzl1v1Service.SaveAsync(itema);
        return Task.FromResult(ret);
    }

    private Task<QueryData<Fzzl1v1Entity>> OnQueryAsync(QueryPageOptions options)
    {
        // 拼接数据库查询条件
        var sql = new Sql(" SELECT * from ZL_Script");
        foreach (var searchs in options.CustomerSearches)
        {
            var f = searchs.GetFilterConditions();
            if (f.FilterAction == FilterAction.GreaterThanOrEqual)
            {
                sql.Where($"{f.FieldKey} >= @0", f.FieldValue);
            }
            else if (f.FilterAction == FilterAction.LessThanOrEqual)
            {
                sql.Where($"{f.FieldKey} <= @0", f.FieldValue);
            }
            else if (f.FilterAction == FilterAction.Contains)
            {
                sql.Where($"{f.FieldKey} like @0", $"%{f.FieldValue}%");
            }
            else
            {
                sql.Where($"{f.FieldKey} = @0", f.FieldValue);
            }
        }
        if (!string.IsNullOrEmpty(options.SortName))
        {
            sql.OrderBy($"{options.SortName} {options.SortOrder}");
        }
        var items = Fzzl1v1Service.GetItemsByPageIndex(options.PageIndex, options.PageItems, sql);

        // 保存数据用于下载
        Data = items.Items;

        var ret = new QueryData<Fzzl1v1Entity>()
        {
            Items = items.Items,
            TotalCount = int.Parse(items.TotalItems.ToString()),
            IsAdvanceSearch = options.CustomerSearches.Any()
        };
        return Task.FromResult(ret);
    }

    private Task ExportExcelAsync()
    {
        return Task.CompletedTask;
    }


    private async Task ExportExcelAsync(ITableExportContext<Fzzl1v1Entity> context)
    {
        var sql = new Sql("  SELECT * from ZL_Script");

        var options = context.BuildQueryPageOptions();
        foreach (var searchs in options.CustomerSearches)
        {
            var filter = searchs.GetFilterConditions();
            if (filter.Filters != null)
            {
                foreach (var f in filter.Filters)
                {
                    if (f.FilterAction == FilterAction.GreaterThanOrEqual)
                    {
                        sql.Where($"{f.FieldKey} >= @0", f.FieldValue);
                    }
                    else if (f.FilterAction == FilterAction.Contains)
                    {
                        sql.Where($"{f.FieldKey} like @0", $"%{f.FieldValue}%");
                    }
                    else if (f.FilterAction == FilterAction.LessThanOrEqual)
                    {
                        sql.Where($"{f.FieldKey} <= @0", f.FieldValue);
                    }
                    else
                    {
                        sql.Where($"{f.FieldKey} = @0", f.FieldValue);
                    }
                }
            }
        }

        var data = Fzzl1v1Service.GetAll(sql);
        if (data != null)
        {
            var exportTitle = "导出 Excel 操作";
            var option = new ToastOption
            {
                Title = exportTitle,
                Category = ToastCategory.Information,
                Content = "正在导出 Excel 请稍等"
            };
            await ToastService.Show(option);

            var ret = await ExcelExport.ExportAsync(data, TableFzzl1v1.Columns, $"ZL_Script-{DateTime.Now:yyyyMMddHHmmss}.xlsx");

            option = new ToastOption
            {
                Title = exportTitle,
                Category = ret ? ToastCategory.Success : ToastCategory.Error,
                Content = ret ? "文件下载成功" : "文件下载失败"
            };
            await ToastService.Show(option);
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }

    private CancellationTokenSource? _sendCancellationToekSource;



    //连接串口参数

    //private Task OnClickConnectAsync(Mnfztxcs1Entity entity1)
    //{
    //    //获取通讯波特率
    //    var btl = entity1.BAUD;
    //    //获取物理串口ID
    //    var jk = entity1.JKID;
    //    //获取物理Parity
    //    var parity = Parity.None;
    //    if (Enum.TryParse<Parity>(entity1.Parity, out var p))
    //    {
    //        parity = p;
    //    }
    //    SerialPortService.Open(jk, btl, parity);

    //    _sendCancellationToekSource = new();
    //    return Task.CompletedTask;
    //}

    //private Task OnClickSendAsync2()
    //{

    //    //关闭串口通讯链接
    //    SerialPortService.Close();
    //    _connected = false;

    //    if (_sendCancellationToekSource != null)
    //    {
    //        _sendCancellationToekSource.Cancel();
    //    }
    //    // 关闭串口链接
    //    Messages.Add(new()
    //    {
    //        Message = $"  {DateTime.Now} : 关闭串口链接"
    //    });
    //    _sendCancellationToekSource = new();
    //    return Task.CompletedTask;
    //}

    private ConcurrentDictionary<int, ISerialPortService> _cache = new();

    private async Task OnClickSendAsync(Fzzl1v1Entity entity)
    {


        //获取数据库中需要发送的命令次数 默认1
        int count = entity.Count;
        //获取数据库中每次发送的命令间隔ms 默认1000ms
        int interval = entity.Interval;

        //获取命令长度
        var messageLength = entity.MessageLength;
        //获取命令扣减补偿值
        var messageLengthkjz = entity.MessageLengthkjz;
        //创建串口链接 
        //SerialPortService.Open(JK, BTL, parity);

        _sendCancellationToekSource = new();
        //获取指令名称
        var zlmc = entity.SNAME;



        if (zlmc == "快帧遥测")
        {
            for (var indexky = 0; indexky < count; indexky++)
            {
                try
                {
                    var total = 0;
                    var code = entity.ZLC.Split(' ').Skip(2);
                    foreach (var c in code)
                    {
                        total += Convert.ToInt32(c, 16);
                    }
                    string crc = total.ToString("X2").PadLeft(4, '0');
                    var dataString = $"{entity.ZLC} {crc.Substring(0, 2)} {crc.Substring(2)}";
                    //获取ID
                    //_cache.Add(entity.ID!);
                    if (!string.IsNullOrWhiteSpace(dataString))
                    {
                        //格式化数据
                        var data = dataString.Split(' ').Select(i => Convert.ToByte(i, 16));
                        //SerialPortService.Send([.. data]);

                        var receiveData = new List<byte>();
                        while (true)
                        {
                            // 准备数据缓存区读取反馈数据
                            var receiveBuffer = new byte[1024];
                            //var len = SerialPortService.Read(receiveBuffer);
                            //if (len == 0)
                            //{
                            //    // 对方关闭或超时
                            //    break;
                            //}
                            //// 读取数据
                            //receiveData.AddRange(receiveBuffer.Take(len));
                            ////判断预计长度
                            //if (receiveData.Count >= messageLength)
                            //{
                            //    break;
                            //}

                            //if (_sendCancellationToekSource.IsCancellationRequested)
                            //{
                            //    break;
                            //}
                        }
                        var buffer = receiveData.Take(messageLength).ToArray();
                        var verifyCode = Convert.ToInt32(string.Join("", buffer.TakeLast(2).Select(i => i.ToString("X"))), 16);
                        //获取配置 校验开始的 数字
                        int jyksw = entity.JYKSW;
                        //原始数据长度
                        int yscd = receiveData.Count;
                        ////计算实际 校验数字
                        var sjbwcd = yscd - jyksw;
                        //数据包返回值
                        var fhz = Convert.ToString(string.Join("", buffer.Select(i => i.ToString("X"))));

                        var msg = new Message1ACF5A(buffer, messageLength - messageLengthkjz - entity.JYKSW);
                        if (msg.Valid())
                        {
                            var items = msg.Parse();
                            //item.TMT037 = dataString;
                            Cxapidqlog1v1Service.SaveAsync1(items);
                            var log = msg.ParseLog();
                            Cxapidqlog1Service.SaveAsync(log);

                        }
                        else
                        {
                            // 数据包不合规

                            //_connected = true;
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // 错误发生处理

                    //_connected = true;
                }
                // 等待时间

                StateHasChanged();

                try
                {
                    await Task.Delay(interval, _sendCancellationToekSource.Token);
                }
                catch (TaskCanceledException)
                {
                    break;
                }


                //_connected = true;
            }

            // 资源释放
            if (_sendCancellationToekSource.IsCancellationRequested)
            {
                _sendCancellationToekSource.Dispose();
                _sendCancellationToekSource = null;
            }
        }
        else if (zlmc == "慢帧遥测")
        {
            for (var indexmy = 0; indexmy < count; indexmy++)
            {
                try
                {
                    var totalmy = 0;
                    var codemy = entity.ZLC.Split(' ').Skip(2);
                    foreach (var c in codemy)
                    {
                        totalmy += Convert.ToInt32(c, 16);
                    }
                    string crcmy = totalmy.ToString("X2").PadLeft(4, '0');
                    var dataStringmy = $"{entity.ZLC} {crcmy.Substring(0, 2)} {crcmy.Substring(2)}";


                    if (!string.IsNullOrWhiteSpace(dataStringmy))
                    {
                        //格式化数据
                        var datamy = dataStringmy.Split(' ').Select(i => Convert.ToByte(i, 16));
                        //SerialPortService.Send([.. datamy]);

                        var receiveDatamy = new List<byte>();
                        while (true)
                        {
                            // 准备数据缓存区读取反馈数据
                            var receiveBuffermy = new byte[1024];
                            //var lenmy = SerialPortService.Read(receiveBuffermy);
                            //if (lenmy == 0)
                            //{
                            //    // 对方关闭或超时
                            //    break;
                            //}
                            //// 读取数据
                            //receiveDatamy.AddRange(receiveBuffermy.Take(lenmy));
                            ////判断预计长度
                            //if (receiveDatamy.Count >= messageLength)
                            //{
                            //    break;
                            //}

                            //if (_sendCancellationToekSource.IsCancellationRequested)
                            //{
                            //    break;
                            //}
                        }
                        var buffermy = receiveDatamy.Take(messageLength).ToArray();
                        var verifyCodemy = Convert.ToInt32(string.Join("", buffermy.TakeLast(2).Select(i => i.ToString("X"))), 16);
                        //获取配置 校验开始的 数字
                        int jykswmy = entity.JYKSW;
                        //原始数据长度
                        int yscdmy = receiveDatamy.Count;
                        ////计算实际 校验数字
                        var sjbwcdmy = yscdmy - jykswmy;
                        //数据包返回值
                        var fhzmy = Convert.ToString(string.Join("", buffermy.Select(i => i.ToString("X"))));

                        var msg = new Message1ACF52(buffermy, messageLength - messageLengthkjz - entity.JYKSW);
                        if (msg.Valid())
                        {
                            var items = msg.Parse();
                            //item.TMT037 = dataString;
                            Cxapidqlog2v1Service.SaveAsync1(items);
                            var log = msg.ParseLog();
                            Cxapidqlog2Service.SaveAsync(log);
                        }
                        else
                        {

                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // 错误发生处理

                }
                // 等待时间

                StateHasChanged();

                try
                {
                    await Task.Delay(interval, _sendCancellationToekSource.Token);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
                //_connected = true;
            }
            // 资源释放
            if (_sendCancellationToekSource.IsCancellationRequested)
            {
                _sendCancellationToekSource.Dispose();
                _sendCancellationToekSource = null;
            }
        }



        //关闭串口通讯链接
        //SerialPortService.Close();

        // 资源释放
        //if (_sendCancellationToekSource.IsCancellationRequested)
        //{
        //    _sendCancellationToekSource.Dispose();
        //    _sendCancellationToekSource = null;
        //}

        // 关闭串口链接

    }

    private bool GetSendState(Fzzl1v1Entity item)
    {
        //_connected = true;
        //return !_cache.Contains(item.ID!);
        var ret = true;
        if (SerialPortFactory.GetServices().Any(i => i.IsOpen) && !_cache.TryGetValue(item.ID, out var service))
        {
            ret = false;
        }
        return ret;
    }

    private bool GetStopState(Fzzl1v1Entity item)
    {
        //_connected = true;
        //return !_cache.Contains(item.ID!);
        var ret = true;
        if (SerialPortFactory.GetServices().Any(i => i.IsOpen) && _cache.TryGetValue(item.ID, out var service))
        {
            ret = false;
        }
        return ret;
    }

    private Task OnClickAbortAsync(Fzzl1v1Entity item)
    {
        //_cache.Remove(item.ID!);

        //if (_cache != null)
        //{
        //    _connected = false;
        //}
        //else
        //{
        //    _connected = true;
        //}
        //if (_sendCancellationToekSource != null)
        //{
        //    _sendCancellationToekSource.Cancel();
        //}
        return Task.CompletedTask;
    }

    private async Task ExportCsvAsync()
    {
        if (Data != null)
        {
            using var stream = new MemoryStream();
            //await stream.WriteAsync(Encoding.GetEncoding("GB2312").GetBytes("序号 ,HZX工单号,真芯工单号,真芯单别,金蝶工单状态,真芯产品编码,真芯产品名称,HZX过站名称,HZX过站顺序,真芯采购单号,真芯工单数量,真芯采购数量,金蝶良品数,金蝶不良品数,金蝶良品率,金蝶不良品率,HZX实际投产数,HZX实际工单良品数,HZX实际工单良品率,HZX实际投产数ID,HZX实际投良品ID"));
            foreach (var item in Data)
            {
                //await stream.WriteAsync(Encoding.GetEncoding("GB2312").GetBytes($" {item.ID},{item.HZXOrderNO},{item.SUB11},{item.SUB3},{item.FSTATUS},{item.ItemCode},{item.ItemName},{item.Station},{item.SXH},{item.CGDH1},{item.JHGDSL},{item.CGSL},{item.JDHGS},{item.JDBHGS},{item.JDHGRKLPL},{item.JDBHGRKLPL},{item.TCS},{item.GDLPS},{item.HZXHGL},{item.YGDIDTCS},{item.YGDIDLPS}"));
            }
            stream.Position = 0;
            await DownloadService.DownloadFromStreamAsync($"ZL_Script-{DateTime.Now:yyyyMMddHHmmss}.csv", stream);
            await ToastService.Information("文件下载", "下载成功");
            stream.Close();
        }
        else
        {
            await ToastService.Information("文件下载", "请先查询数据");
        }
    }

    private string FileName => $"ZL_Script-{DateTime.Now:yyyyMMddHHmmss}.xlsx";

    //private async Task OnLog( )
    //{
    //    var option = new DialogOption()
    //    {
    //        Class = "modal-dialog-task",
    //        Title = $"  - 日志窗口(最新 20 条)",

    //    };
    //    await Cxapidqlog1v1Service.Show(option);
    //}

    //private static bool OnCheckTaskStatus(TasksModel model) => model.Status != SchedulerStatus.Disabled;

    class DefaultTaskExecutor : Fzzl1v1
    {
        /// <summary>
        /// 任务执行方法
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public Task Execute(CancellationToken cancellationToken) => Task.Delay(1000, cancellationToken);
    }

}






