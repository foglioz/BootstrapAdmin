// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Core;
using BootstrapClient.Web.Shared.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PetaPoco;
using RJCP.IO.Ports;
using System.Collections.Concurrent;
using BootstrapClient.Web.Shared.Services;
using BootstrapClient.Web.Shared.Utils;


namespace BootstrapClient.Web.Shared.Messages;



static class Task1ACF0520
{
     


    public static async Task Run(Fzzl1v1Entity entity, IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        //获取数据库中需要发送的命令次数 默认1
        int count = entity.Count;
        //获取数据库中每次发送的命令间隔ms 默认1000ms
        int interval = entity.Interval;
        //获取命令长度
        var messageLength = entity.MessageLength;
        // 获取服务
        var serialPortFactory = serviceProvider.GetRequiredService<ISerialPortFactory>();
        // 获取日志服务
        var logService = serviceProvider.GetRequiredService<IZllog1>();
        while (count > 0 || count == -1)
        {
            if (count == 0)
            {
                break;
            }
            try
            {
                var total1 = entity.ZLC;
                var total = entity.ZLC.Split(' ').Skip(2).Sum(i => Convert.ToInt32(i, 16));

                //取反
                int result = ~total;
                //4位

                string crc = result.ToString("X2").PadLeft(4, '0');
                string k = crc.Substring(crc.Length - 4, 4);

                var dataString = $"{entity.ZLC} {k[..2]} {k[2..]}";

                if (!string.IsNullOrWhiteSpace(dataString))
                {
                    //格式化数据
                    var data = dataString.Split(' ').Select(i => Convert.ToByte(i, 16));

                    // 所有串口都发送
                    foreach (var service in serialPortFactory.GetServices())
                    {
                        if (service.IsOpen)
                        {
                            var payload = Send(service, [.. data], messageLength, cancellationToken);
                            var msg = ParseMessage(payload, entity);
                            logService.Save(new Zllog1Entity()
                            {
                                PARSE = MessageHelper.ConvertToHexString(payload),
                                SEND = dataString,
                                SNAME = entity.SNAME,
                                SIDN = entity.SIDN,
                                YID = entity.ID
                            });
                        }
                    }
                }
                //间隔时间
                
                await Task.Delay(interval, cancellationToken);
                if (count != -1)
                {
                    count--;
                }

               

            }
            catch (TaskCanceledException)
            {
                break;
            }
            catch (Exception) { }
        }

        Message1ACF0520 ParseMessage(byte[] playload, Fzzl1v1Entity entity)
        {
            var verifyCode = Convert.ToInt32(string.Join("", playload.TakeLast(2).Select(i => i.ToString("X"))), 16);
            //获取命令长度
            var messageLength = entity.MessageLength;
            //获取命令扣减补偿值
            var messageLengthkjz = entity.MessageLengthkjz;
            //获取配置 校验开始的 数字
            int jyksw = entity.JYKSW;
            //原始数据长度
            int yscd = playload.Length +1;
            //数据包返回值
            var fhz = Convert.ToString(string.Join("", playload.Select(i => i.ToString("X"))));
            var msg = new Message1ACF0520(playload , messageLength - messageLengthkjz - entity.JYKSW);
            if (msg.Valid())
            {
                var items = msg.Parse();
                //var cxapidqlog3v1Service = serviceProvider.GetRequiredService<ICxapidqlog3v1>();
                //cxapidqlog3v1Service.SaveAsync1(items);

                //return serviceProvider.GetRequiredService<ILogger<Cxapidqlog1v1Service>>();

                //item.TMT037 = dataString;
                //Cxapidqlog1v1Service.SaveAsync1(items);
                var log = msg.ParseLog();
                //var cxapidqlog3Service = serviceProvider.GetRequiredService<ICxapidqlog3>();
                //cxapidqlog3Service.SaveAsync(log);

            }
            else
            {
                // 数据包不合规

                //_connected = true;
            }
            return msg;
        }

    }

    private static byte[] Send(ISerialPortService service, byte[] data, int messageLength, CancellationToken cancellationToken)
    {
        service.Send([.. data]);

        var receiveData = new List<byte>();
        while (!cancellationToken.IsCancellationRequested)
        {
            // 准备数据缓存区读取反馈数据
            var receiveBuffer = new byte[1024];
            var len = service.Read(receiveBuffer);
            if (len == 0)
            {
                // 对方关闭或超时
                break;
            }
            // 读取数据
            receiveData.AddRange(receiveBuffer.Take(len));

            //判断预计长度
            if (receiveData.Count >= messageLength)
            {
                receiveData = receiveData.Take(messageLength).ToList();
                break;
            }
        }
        return [.. receiveData];
    }


}
