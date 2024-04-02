// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

namespace BootstrapClient.Web.Shared.Services;

/// <summary>
/// 
/// </summary>
public interface IPIDAlgorithmService
{
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    double Calculate(float setSpeed, float actualSpeed, float kp, float ki, float kd,int StaTime);
    
}
