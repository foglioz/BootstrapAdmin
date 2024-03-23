// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;
using BootstrapClient.Web.Shared.Extensions;
using System.Security.Cryptography;
using System;

namespace BootstrapClient.Web.Shared.Messages;

/// <summary>
/// 
/// </summary>
public class Llbdsave
{




    ///// <summary>
    ///// 
    ///// </summary>
    ///// <returns></returns>
    //public Bdda1Entity llbdsaveLog()
    //{
        //var ret = new Cxapidqlog1Entity();
        //// 标识符 16 bit
        ////ret.YID = Header.Take(2).ToBinString();

        ////// 版本号 3 bit
        ////ret.T002 = ;
        ////// 类型 1bit
        ////ret.T003 = ;
        //////副导头标识 1bit
        ////ret.T004 = dataString.Substring(4, 1);
        //////应用过程标识（APID） 11bit 高7位
        ////ret.T005 = dataString.Substring(5, 7);
        //////应用过程标识（APID） 11bit 第4位
        ////ret.T006 = dataString.Substring(11, 4);
        ////var dataString1 = Header.Skip(4).Take(2).ToBinString();
        ////// 分组标志 2 bit
        ////ret.T007 = dataString1.Substring(0, 2);
        ////// 原包序列计数 14bit
        ////ret.T008 = dataString1.Substring(2, 14);
        ////// 数据域长度 16 bit
        ////ret.T009 = Header.Skip(6).Take(2).ToBinString();
        //////遥测请求指令计数
        ////ret.TMT001 = Body.Take(1).ToBinString(8);
        //////RS422总线正确接收指令计数
        ////ret.TMT002 = Body.Skip(1).Take(1).ToBinString(8);
        ////// RS422总线错误帧计数
        ////ret.TMT003 = Body.Skip(2).Take(1).ToBinString(8);
        //////TMT004 最近执行指令码
        ////ret.TMT004 = Body.Skip(3).Take(2).ToBinString();
        ////// TMT005 贮供高压传感器（HP）遥测
        ////ret.TMT005 = Body.Skip(5).Take(2).ToBinString();
        //////TMT006 贮供低压传感器2（LP2）遥测
        ////ret.TMT006 = Body.Skip(7).Take(2).ToBinString();
        ////var dataString2 = Body.Skip(9).Take(1).ToBinString(8);
        ////// TMT007 电磁阀SV1状态遥测

        ////获取时间作为单据单号
        //var sj = $"{DateTime.Now:yyyyMMddHHmmss}";
        //ret.CJTIME = sj;
        ////return ret;
    }
