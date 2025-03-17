// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the LGPL License, Version 3.0. See License.txt in the project root for license information.
// Website: https://admin.blazor.zone

using System.Security.Cryptography;

namespace BootstrapClient.Web.Shared.Services;

class DefaultPIDAlgorithm2 : IPIDAlgorithmService
{
    private double integral = 0;
    private double integralMax = 100; // 积分项最大值，用于防止积分饱和 
    private double integralMin = -100; // 积分项最小值，用于防止积分饱和
    private double previousError = 0;
    private double outputMin = 0; // 输出电流最小值 (mA)
    private double outputMax = 100; // 输出电流最大值 (mA)

    public double Calculate(float setSpeed, float actualSpeed, float kp, float ki, float kd, int StaTime)
    {
        double error = setSpeed - actualSpeed;

        // 计算积分项，并防止积分饱和
        integral += error * ki;
        if (integral > integralMax)
            integral = integralMax;
        else if (integral < integralMin)
            integral = integralMin;

        // 计算微分项
        double derivative = (error - previousError) * kd;

        // 计算输出
        double output = kp * error + integral + derivative;

        // 饱和处理
        if (output > outputMax)
            output = outputMax;
        else if (output < outputMin)
            output = outputMin;

        // 更新上一次误差
        previousError = error;

        return output;
    }
}
