// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using BootstrapClient.DataAccess.Models;

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// ITcpClientService
/// </summary>
public interface ISampleTcpClientService
{
    /// <summary>
    /// 是否正在采集
    /// </summary>
    bool IsRunning { get; }

    /// <summary>
    /// 开始采集
    /// </summary>
    /// <param name="entities"></param>
    /// <returns></returns>
    void Start(List<Bdtxszlan1Entity> entities);

    /// <summary>
    /// 停止采集
    /// </summary>
    void Stop();

    /// <summary>
    /// 获得当前采样值
    /// </summary>
    /// <returns></returns>
    SampleItem GetValue();

    /// <summary>
    /// 设置压力值方法
    /// </summary>
    /// <param name="pressureValue"></param>
    /// <returns></returns>
    void SetPressure(string pressureValue);
}

/// <summary>
/// 采样项目实体类
/// </summary>
public class SampleItem
{
    /// <summary>
    /// 压力值
    /// </summary>
    public string Pressure { get; set; } = "0";

    /// <summary>
    /// 压力值设定参数
    /// </summary>
    public string SettingPressure { get; set; } = "0";

    /// <summary>
    /// 流量值1
    /// </summary>
    public string Flow1 { get; set; } = "0";

    /// <summary>
    /// 流量值2
    /// </summary>
    public string Flow2 { get; set; } = "0";

    /// <summary>
    /// 真空泵值
    /// </summary>
    public string Pump { get; set; } = "0";

    /// <summary>
    /// 高压压力值
    /// </summary>
    public string HighPressure1 { get; set; } = "0";

    /// <summary>
    /// 高压电压值
    /// </summary>
    public string HighPressureVoltage1 { get; set; } = "0";

    /// <summary>
    /// 低压压力值1
    /// </summary>
    public string LowPressure1 { get; set; } = "0";

    /// <summary>
    /// 低压压力值2
    /// </summary>
    public string LowPressure2 { get; set; } = "0";

    /// <summary>
    /// 低压电压值1
    /// </summary>
    public string LowPressureVoltage1 { get; set; } = "0";

    /// <summary>
    /// 低压电压值2
    /// </summary>
    public string LowPressureVoltage2 { get; set; } = "0";


    /// <summary>
    /// 比例阀1电压
    /// </summary>
    public string ProportionalVoltage { get; set; } = "0";
    /// <summary>
    /// 比例阀1电流
    /// </summary>
    public string ProportionalCurrent { get; set; } = "0";

    /// <summary>
    /// 设置比例阀1电压
    /// </summary>
    public string SettingProportionalVoltage { get; set; } = "0";
    /// <summary>
    /// 设置比例阀1电流
    /// </summary>
    public string SettingProportionalCurrent { get; set; } = "0";
    /// <summary>
    /// 设置比例阀1控制时间设置ms
    /// </summary>
    public string ProportionalControlCycle { get; set; } = "200";


}
